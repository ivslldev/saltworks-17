using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using Random=UnityEngine.Random;

public sealed class Volume:MonoBehaviour
{
    public int nx,ny,nz,slab,cut,revision,ageOfCrack;
    public int[] data;
    public float s;
    public Rigidbody body;
    public bool prop,held,core,bolted,garden;
    const int Tile=20;
    int tx,ty,tz;
    Part[] parts;
    struct Part {public int count;public Mesh mesh;public MeshCollider collider;public GameObject game;}
    static readonly Vector3Int[] norms={Vector3Int.right,Vector3Int.left,Vector3Int.up,Vector3Int.down,Vector3Int.forward,Vector3Int.back};
    static readonly Vector3Int[] axis={Vector3Int.right,Vector3Int.up,Vector3Int.forward};
    // Reuse storage. Worker threads only read the voxel field and fill managed vertex arrays.
    // Mesh upload, collider cooking and scene operations stay on the Unity thread.
    sealed class Batch {
        public readonly List<Vector3> v=new List<Vector3>(4096),n=new List<Vector3>(4096);
        public readonly List<Color32> col=new List<Color32>(4096);
        public readonly List<Vector2> uv=new List<Vector2>(4096);
        public readonly List<int> idx=new List<int>(6144),glass=new List<int>();
        public int x,y,z,slot;
    }
    static readonly Batch[] pool=Pool();
    static Batch[] Pool(){
        var p=new Batch[32];for(int i=0;i<p.Length;i++)p[i]=new Batch();
        return p;
    }
    static readonly System.Threading.Tasks.ParallelOptions parallel=new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=7};
    public int At(int x,int y,int z)=>x+y*nx+z*slab;
    public int Get(int x,int y,int z)=> (uint)x<(uint)nx&&(uint)y<(uint)ny&&(uint)z<(uint)nz?data[At(x,y,z)]:0;
    public int Get(Vector3Int p)=>Get(p.x,p.y,p.z);
    public Vector3Int Coord(int i)=>new Vector3Int(i%nx,i%slab/nx,i/slab);
    public Vector3 World(Vector3 p)=>transform.TransformPoint((p+Vector3.one*.5f)*s);
    public Vector3 Local(Vector3 p)=>transform.InverseTransformPoint(p)/s-Vector3.one*.5f;
    public static Color32 Tint(int val,float k=1){
        return new Color32((byte)Mathf.Min(255,(val>>16&255)*k),(byte)Mathf.Min(255,(val>>8&255)*k),(byte)Mathf.Min(255,(val&255)*k),(byte)(val>>24));
    }
    public static Volume Read(BinaryReader r,Transform root){
        string label=System.Text.Encoding.ASCII.GetString(r.ReadBytes(r.ReadByte()));
        Vector3 p=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        float cell=r.ReadSingle();int cut=r.ReadInt32(),x=r.ReadInt32(),y=r.ReadInt32(),z=r.ReadInt32();
        var d=new int[x*y*z];Buffer.BlockCopy(r.ReadBytes(d.Length*4),0,d,0,d.Length*4);
        var item=Make(label,p,Quaternion.identity,root,cell,x,y,z,d,cut);
        return item;
    }
    public static Volume Make(string label, Vector3 pos,Quaternion rot,Transform root,float cell,int x,int y,int z,int[] d,int level,bool mobile=false){
        var go=new GameObject(label);
        var o=go.AddComponent<Volume>();
        go.transform.SetParent(root,false);go.transform.SetLocalPositionAndRotation(pos,rot);
        o.s=cell;o.nx=x;o.ny=y;o.nz=z;o.slab=x*y;o.cut=level;o.data=d;
        o.garden=label=="Dune"||label=="Salvia";o.held=label.StartsWith("@");o.prop=mobile;o.core=label.StartsWith("Log");
        o.tx=(x+Tile-1)/Tile;o.ty=(y+Tile-1)/Tile;o.tz=(z+Tile-1)/Tile;
        o.parts=new Part[o.tx*o.ty*o.tz];
        o.Redraw(Vector3Int.zero,new Vector3Int(x,y,z));
        if(mobile)o.AddBody();
        return o;
    }
    void OnCollisionEnter(Collision c){
        if(!body||c.contactCount==0||!Pier.game)return;
        float strike=c.relativeVelocity.magnitude;
        Pier.game.Debris(c.GetContact(0).point,strike,body.mass);
        if(strike>6.2f&&body.mass>15)Pier.game.Impact(this,c,bolted);
        if(strike>6.6f&&body.mass>490&&ageOfCrack<2)Pier.game.ShearingImpact(this,c.GetContact(0).point);
        bolted=false;
    }
    void OnDestroy(){if(parts!=null)foreach(var p in parts)if(p.mesh) Destroy(p.mesh);}
    static bool Solid(int t)=>t!=0 && (t>>24)!=4;
    float Ambient(Vector3Int origin,Vector3Int u,Vector3Int w){
        bool a=Solid(Get(origin+u)),b=Solid(Get(origin+w));
        if(a&&b)return .57f;
        return 1-(a?.15f:0)-(b?.15f:0)-(Solid(Get(origin+u+w))?.105f:0);
    }
    public void Redraw(Vector3Int lo, Vector3Int hi){
        int count=0;
        for(int z=Math.Max(0,(lo.z-1)/Tile);z<tz&&z*Tile<=hi.z+1;z++)
        for(int y=Math.Max(0,(lo.y-1)/Tile);y<ty&&y*Tile<=hi.y+1;y++)
        for(int x=Math.Max(0,(lo.x-1)/Tile);x<tx&&x*Tile<=hi.x+1;x++){
            int slot=x+y*tx+z*tx*ty;
            int x0=x*Tile,y0=y*Tile,z0=z*Tile;
            // Counts suffice for cache invalidation because cells are only ever removed.
            int live=0;
            int xe=Math.Min(x0+Tile+1,nx),ye=Math.Min(y0+Tile+1,ny),ze=Math.Min(z0+Tile+1,nz);
            for(int zz=Math.Max(0,z0-1);zz<ze;zz++)for(int yy=Math.Max(0,y0-1);yy<ye;yy++){
                int i=At(Math.Max(0,x0-1),yy,zz),last=At(xe,yy,zz);
                while(i<last)live+=data[i++]!=0?1:0;
            }
            if(live==parts[slot].count)continue;
            parts[slot].count=live;
            var q=pool[count++];q.x=x0;q.y=y0;q.z=z0;q.slot=slot;
            if(count==pool.Length){Flush(count);count=0;}
        }
        if(count>0)Flush(count);
    }
    void Flush(int count){
        if(count>=4)System.Threading.Tasks.Parallel.For(0,count,parallel,Generate);
        else for(int i=0;i<count;i++)Generate(i);
        for(int i=0;i<count;i++)Upload(ref parts[pool[i].slot],pool[i]);
    }
    void Generate(int number){
        var batch=pool[number];
        int x0=batch.x,y0=batch.y,z0=batch.z;
        var v=batch.v;var n=batch.n;var idx=batch.idx;var col=batch.col;var uv=batch.uv;var glass=batch.glass;
        v.Clear();n.Clear();col.Clear();idx.Clear();glass.Clear();uv.Clear();
        int xe=Math.Min(nx,x0+Tile),ye=Math.Min(ny,y0+Tile),ze=Math.Min(nz,z0+Tile);
        for(int z=z0;z<ze;z++)for(int y=y0;y<ye;y++)for(int x=x0;x<xe;x++){
            int value=data[At(x,y,z)];if(value==0)continue;
            var p=new Vector3Int(x,y,z);
            int material=value>>24;
            uint hash=(uint)(x*94677771 ^ y*3911 ^ z*1553);hash=(hash^(hash>>10))*1597334677u;
            float variation=material==5?1:1+(((hash>>9)&255)/255f-.5f)*(material==8?.34f:material==3?.075f:.145f);
            var color=Tint(value,variation);
            for(int face=0;face<6;face++){
                Vector3Int normal=norms[face],outward=p+normal;
                int other=Get(outward);
                if(other!=0&&((other>>24)!=4||material==4))continue;
                var u=axis[(face/2+1)%3];var w=axis[(face/2+2)%3];
                if((face&1)==1){var t=u;u=w;w=t;}
                Vector3Int corner=p+((face&1)==0?normal:Vector3Int.zero);
                int start=v.Count;
                float a0=Ambient(outward,-u,-w),a1=Ambient(outward,u,-w),a2=Ambient(outward,u,w),a3=Ambient(outward,-u,w);
                v.Add((Vector3)corner*s);v.Add((Vector3)(corner+u)*s);v.Add((Vector3)(corner+u+w)*s);v.Add((Vector3)(corner+w)*s);
                for(int i=0;i<4;i++){n.Add(normal);col.Add(color);}
                uv.Add(new Vector2(a0,s));uv.Add(new Vector2(a1,s));uv.Add(new Vector2(a2,s));uv.Add(new Vector2(a3,s));
                var list=material==4?glass:idx;
                if(a0+a2>a1+a3){
                    list.Add(start);list.Add(start+1);list.Add(start+3);list.Add(start+1);list.Add(start+2);list.Add(start+3);
                }else{
                    list.Add(start);list.Add(start+1);list.Add(start+2);list.Add(start);list.Add(start+2);list.Add(start+3);
                }
            }
        }
    }
    void Upload(ref Part m,Batch batch){
        var v=batch.v;var n=batch.n;var idx=batch.idx;var col=batch.col;var uv=batch.uv;var glass=batch.glass;
        if(v.Count==0){if(m.game)m.game.SetActive(false);return;}
        if(!m.game){
            m.game=new GameObject("Cell");m.game.transform.SetParent(transform,false);
            m.game.layer=held?8:garden?15:0;
            m.mesh=new Mesh{name="Shell"};m.mesh.MarkDynamic();
            var holder=m.game.AddComponent<MeshFilter>();
            var renderer=m.game.AddComponent<MeshRenderer>();
            renderer.sharedMaterials=new[]{Pier.wall,Pier.pane};
            if(held)renderer.shadowCastingMode=ShadowCastingMode.Off;
            if(!held&&!prop&&!core){
                m.collider=m.game.AddComponent<MeshCollider>();
                m.collider.cookingOptions=MeshColliderCookingOptions.UseFastMidphase;
            }
            holder.sharedMesh=m.mesh;
        }
        m.game.SetActive(true);
        Mesh mesh=m.mesh;
        if(m.collider)m.collider.sharedMesh=null;
        mesh.Clear();if(v.Count>65535)mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetColors(col);mesh.SetUVs(0,uv);
        mesh.subMeshCount=2;mesh.SetTriangles(idx,0,false);mesh.SetTriangles(glass,1,false);
        mesh.RecalculateBounds();
        if(m.collider)m.collider.sharedMesh=mesh;
    }
    // Compound shapes preserve the union of solid voxels on moving pieces.
    void AddBody(){
        var occupied=new bool[data.Length];
        int total=0;
        for(int i=0;i<data.Length;i++)if(data[i]!=0){occupied[i]=true;total++;}
        int boxes=0;
        for(int i=0;i<data.Length;i++)if(occupied[i]){
            var p=Coord(i);
            int w=1,h=1,d=1;
            while(p.x+w<nx&&occupied[i+w])w++;
            bool ok=true;
            while(p.y+h<ny){
                for(int j=0;j<w;j++)if(!occupied[i+h*nx+j]){ok=false;break;}
                if(!ok)break;h++;
            }
            while(p.z+d<nz){
                ok=true;
                for(int k=0;k<h&&ok;k++)for(int j=0;j<w;j++)if(!occupied[i+d*slab+k*nx+j]){ok=false;break;}
                if(!ok)break;d++;
            }
            for(int l=0;l<d;l++)for(int k=0;k<h;k++)for(int j=0;j<w;j++)occupied[i+l*slab+k*nx+j]=false;
            if(boxes>=180&&w*h*d<12)continue;
            var box=gameObject.AddComponent<BoxCollider>();box.size=new Vector3(w,h,d)*s-Vector3.one*Mathf.Min(.022f,s*.14f);
            box.sharedMaterial=Pier.slip;
            box.contactOffset=.003f;
            box.center=((Vector3)p+new Vector3(w,h,d)*.5f)*s;boxes++;
        }
        body=gameObject.AddComponent<Rigidbody>();
        body.mass=Mathf.Clamp(total*s*s*s*130,1,12000);body.maxDepenetrationVelocity=3;body.interpolation=RigidbodyInterpolation.Interpolate;
        body.angularDamping=.18f;
    }
    static readonly float[] toughness={0,1,.77f,1.55f,.53f,.70f,1.28f,1.64f,.7f,.75f,1.5f,1,.8f,1,.95f,1.65f,.92f,1.64f,1.64f,1.5f};
    public int MaterialAt(Vector3 world){return Get(Vector3Int.RoundToInt(Local(world)))>>24;}
    public int Dig(Vector3 world,float radius,Vector3 kick,bool blast){
        Vector3 p=Local(world);
        bool soil=name=="Quay"||name=="Reef";
        float r=(soil?radius*(blast?.73f:.75f):radius)/s;
        var low=Vector3Int.Max(Vector3Int.zero,Vector3Int.FloorToInt(p-Vector3.one*(r*1.6f)));
        var high=Vector3Int.Min(new Vector3Int(nx-1,ny-1,nz-1),Vector3Int.CeilToInt(p+Vector3.one*(r*1.6f)));
        int count=0;int material=0;bool fuel=false;
        int nib=0;
        var min=high;var max=low;
        for(int z=low.z;z<=high.z;z++)for(int y=low.y;y<=high.y;y++)for(int x=low.x;x<=high.x;x++){
            int i=At(x,y,z),val=data[i];if(val==0)continue;
            int type=val>>24;
            var at=new Vector3Int(x,y,z);
            float dst=((Vector3)at-p).sqrMagnitude;
            float mod=blast?Mathf.Lerp(toughness[type],1,.53f):toughness[type];
            float reach=r*(.87f+Random.value*.25f)/mod;
            if(dst>reach*reach){
                // Scorch close surfaces but retain the physical material ID.
                if(blast&&type!=4&&type!=5&&dst<r*r*1.53f){
                    float f=Mathf.Clamp(.36f+(.54f*dst/(r*r))+.11f*Random.value,.33f,.98f);
                    var worn=Tint(val,f);
                    data[i]=(type<<24)|(worn.r<<16)|(worn.g<<8)|worn.b;
                    min=Vector3Int.Min(at,min);max=Vector3Int.Max(at,max);
                }
                continue;
            }
            if(type==9&&!fuel){Pier.game.Ignite(World(at));fuel=true;}
            if(count==0||dst<2)material=type;
            int sample=count<samples.Length?count:Random.Range(0,count+1);
            if(sample<samples.Length){samples[sample]=i;sampleMats[sample]=val;nib=Math.Max(nib,sample+1);}
            data[i]=0;count++; min=Vector3Int.Min(at,min);max=Vector3Int.Max(at,max);
        }
        if(count==0)return 0;
        int emit=blast?nib:Math.Min(nib,Mathf.CeilToInt(5+count*.145f));
        for(int j=0;j<emit;j++)Pier.game.Chip(World(Coord(samples[j])),sampleMats[j],s,kick,world,blast);
        revision++;Pier.game.damage+=count;
        if(prop){SplitMoving(world,kick,blast);return material;}
        Structural(world,kick,blast,ref min,ref max);
        Redraw(min,max);
        return material;
    }
    static readonly int[] samples=new int[32],sampleMats=new int[32];
    static int[] work=Array.Empty<int>(),mark=Array.Empty<int>();
    static int epoch;
    void Scratch(){
        if(work.Length<data.Length){work=new int[data.Length];mark=new int[data.Length];}epoch++;
    }
    void Visit(int i,ref int last){
        if(data[i]!=0&&mark[i]!=epoch){mark[i]=epoch;work[last++]=i;}
    }
    int Flood(int last){
        for(int k=0;k<last;k++){
            int i=work[k];int x=i%nx,y=i%slab/nx;
            if(x>0)Visit(i-1,ref last);if(x+1<nx)Visit(i+1,ref last);
            if(y>0)Visit(i-nx,ref last);if(y+1<ny)Visit(i+nx,ref last);
            if(i>=slab)Visit(i-slab,ref last);if(i+slab<data.Length)Visit(i+slab,ref last);
        }
        return last;
    }
    public int originalLegs;
    float designLoad;
    int[] loading;
    List<Vector2> feet=new List<Vector2>();
    // The continuous cross section at every footing determines the available axial load.
    public int LegStrength(out Vector3 pivot){
        feet.Clear(); pivot=Vector3.zero;
        if(cut==0)return 0;
        for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){
            if(Get(x,cut,z)==0)continue;
            bool leg=false,alive=true;
            for(int y=0;y<cut;y++){
                int t=Get(x,y,z)>>24;
                if(t==6)leg=true;
                if(t!=6&&t!=7){alive=false;break;}
            }
            if(alive&&leg){feet.Add(new Vector2(x,z));pivot+=new Vector3(x,0,z);}
        }
        if(feet.Count>0)pivot/=feet.Count;
        return feet.Count;
    }
    public void Engineer(){
        originalLegs=LegStrength(out _);
        loading=new int[nx*nz];designLoad=Weigh(out _);
    }
    float Weigh(out Vector2 com){
        float sum=0;com=Vector2.zero;
        for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){
            int load=0;
            for(int y=cut;y<ny;y++){
                int t=data[At(x,y,z)]>>24;
                if(t!=0)load+=t==4?1:t==2?2:t==7?6:4;
            }
            loading[z*nx+x]=load;
            com+=new Vector2(x,z)*load;sum+=load;
        }
        if(sum>0)com/=sum;
        return sum;
    }
    public float reserve=1;
    // Test the bending span along a sampled support polygon. An overhang can fail locally
    // even with enough total cross-section. Crack fronts follow this direction and the hit.
    void Stress(Vector3 world,Vector3 kick,ref Vector3Int min,ref Vector3Int max){
        int intact=LegStrength(out var support);
        float load=Weigh(out var com);
        if(load<=0){cut=0;return;}
        float fraction=load/designLoad;
        float prev=reserve;
        reserve=(float)intact/originalLegs/Mathf.Max(.03f,fraction);
        if(reserve<prev-.036f)Pier.game.Strain(world,transform.position.y+cut*s,reserve);
        if(intact==originalLegs)return;
        bool bridge=name.StartsWith("Viaduct");
        Vector3 local=Local(world);
        Vector2 dir=new Vector2(local.x-com.x,local.z-com.y).normalized;
        float maxSpan=0,edge=0;
        float maxTorque=-100000;
        if(intact>0){
            for(int step=0;step<24;step++){
                float angle=step*Mathf.PI/12;
                Vector2 d=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float outer=-10000;
                foreach(var p in feet)outer=Mathf.Max(outer,Vector2.Dot(p,d));
                float bound=-10000;
                for(int z=0;z<nz;z++)for(int x=0;x<nx;x++)if(loading[z*nx+x]>0)
                    bound=Mathf.Max(bound,d.x*x+d.y*z);
                float balance=Vector2.Dot(com,d)-outer;
                maxTorque=Mathf.Max(maxTorque,balance);
                if(bound-outer>maxSpan){maxSpan=bound-outer;edge=outer;dir=d;}
            }
        }
        // For the viaduct a broken pier can strand a long mid-span even if the outer abutments survive.
        float mid=0,gap=0;
        if(bridge&&intact>0){
            for(int z=0;z<nz;z++){
                int live=0;for(int x=0;x<nx;x++)live+=loading[z*nx+x];
                if(live==0)continue;
                float nearest=nz;
                foreach(var p in feet)nearest=Mathf.Min(nearest,Mathf.Abs(p.y-z));
                if(nearest>gap){gap=nearest;mid=z;}
            }
        }
        bool midDrop=gap*s>3.26f&&gap>maxSpan;
        if(midDrop){maxSpan=gap;dir=new Vector2(.95f,-.3f);}
        float spanLimit=bridge?3.2f:name=="Atlas"?5.16f:3.75f;
        bool overload=reserve<.49f||maxTorque*s>1.12f;
        bool tall=name=="Derrick"||name=="Pharos";
        if(tall){
            if(reserve>.63f&&maxTorque*s<1.26f)return;
            dir=new Vector2(com.x-support.x,com.y-support.z).normalized;
        }else if(!overload&&maxSpan*s<spanLimit)return;
        if(dir.sqrMagnitude<.1f)dir=Vector2.right;
        float crack=edge+Mathf.Min(maxSpan*.35f,2.25f/s);
        bool split=!tall&&(midDrop||intact>0&&maxSpan*s>3.3f&&reserve>.29f);
        Vector3 tilt=new Vector3(dir.x,0,dir.y);
        int[] pattern=new int[nx*nz];
        int removed=0;
        for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){
            float delta=x*dir.x+z*dir.y-crack;
            float wobble=Mathf.Sin((x+z)*.75f+local.x)*1.3f+Mathf.Sin(x*.17f-z*.21f+local.z)*1.9f;
            float band=midDrop?gap*.85f-Mathf.Abs(z-mid):delta;
            if(!split||band>wobble){
                pattern[z*nx+x]=split&&band<wobble+1.8f?2:1;
                removed+=loading[z*nx+x];
            }
        }
        if(removed<load*.025f)return;
        // Debond the bearing course. Upper sections keep their real material, holes and contents.
        var debris=new Dictionary<int,List<int>>();
        int seed=Mathf.FloorToInt(local.x+local.z);
        int width=tall?8192:Mathf.Max(10,Mathf.RoundToInt((bridge?4.1f:4.85f)/s));
        for(int i=0;i<data.Length;i++){
            if(data[i]==0)continue;
            int x=i%nx,z=i/slab,y=i%slab/nx;
            if(pattern[z*nx+x]==0)continue;
            int key;
            if(y>=cut){
                if(pattern[z*nx+x]==2){
                    if(Random.value<.03f)Pier.game.Chip(World(Coord(i)),data[i],s,kick,world,false);
                    data[i]=0;continue;
                }
                int lateral=(int)(1200+(z*dir.x-x*dir.y)+Mathf.Sin((x+z+seed)*.29f)*.8f+seed%9);
                key=lateral/width;
            }else{
                int material=data[i]>>24;
                int stub=(int)(cut*(.11f+.10f*Mathf.Sin(x*.18f+z*.28f+seed)));
                if(y<=stub)continue;
                if((material==6||material==7)&&intact>0&&Get(x,0,z)!=0){
                    bool bearing=true;
                    for(int j=0;j<cut;j++)if(Get(x,j,z)==0){bearing=false;break;}
                    if(bearing&&y<cut-1)continue;
                }
                // Leave clearance along the crush zone so parts can rotate without jamming.
                if(y>=cut-2||y==stub+1){
                    if(Random.value<.035f)Pier.game.Chip(World(Coord(i)),data[i],s,tilt*3,world,false);
                    data[i]=0;continue;
                }
                key=10000+(x+seed%5)/17+((z+seed%7)/17)*128;
            }
            if(!debris.TryGetValue(key,out var list)){list=new List<int>();debris.Add(key,list);}
            list.Add(i);
        }
        Scratch();
        foreach(var kv in debris){
            var cells=kv.Value;
            var middle=Coord(cells[cells.Count/2]);
            Vector3 eject=new Vector3(middle.x-com.x,0,middle.z-com.y).normalized;
            Vector3 velocity=kv.Key>=10000?eject*4.9f+Vector3.up*.55f+tilt*.64f:tilt*4.35f+kick*.08f+eject*1.65f+Vector3.down*2.7f;
            cells.CopyTo(work);
            Detach(cells.Count,world,velocity,true,ref min,ref max);
        }
        min=Vector3Int.zero;max=new Vector3Int(nx,ny,nz);
        Pier.game.Collapse(World(new Vector3(com.x,cut,com.y)),name);
        Debug.Log($"YIELD {name} span {maxSpan*s:F2} m, remaining {intact}/{originalLegs}, capacity {reserve:F2}, broken {removed/load:P0}, direction {dir}");
        if(!split)cut=0;
    }
    void Structural(Vector3 world,Vector3 kick,bool blast,ref Vector3Int min,ref Vector3Int max){
        if(cut>0&&originalLegs>0)Stress(world,kick,ref min,ref max);
        Scratch();int seeds=0;
        for(int z=0;z<nz;z++)for(int x=0;x<nx;x++)Visit(At(x,0,z),ref seeds);
        Flood(seeds);
        for(int i=0;i<data.Length;i++)if(data[i]!=0&&mark[i]!=epoch){
            int last=0;Visit(i,ref last);last=Flood(last);
            Detach(last,world,kick,blast,ref min,ref max);
        }
    }
    void SplitMoving(Vector3 world,Vector3 kick,bool blast){
        Scratch();var min=new Vector3Int(nx,ny,nz);var max=Vector3Int.zero;
        for(int i=0;i<data.Length;i++)if(data[i]!=0&&mark[i]!=epoch){
            int last=0;Visit(i,ref last);last=Flood(last);
            Detach(last,world,kick,blast,ref min,ref max);
        }
        gameObject.SetActive(false);Destroy(gameObject);
    }
    Volume Detach(int count,Vector3 impact,Vector3 kick,bool blast,ref Vector3Int min,ref Vector3Int max){
        Vector3Int lo=new Vector3Int(nx,ny,nz),hi=Vector3Int.zero;
        for(int j=0;j<count;j++){var p=Coord(work[j]);lo=Vector3Int.Min(p,lo);hi=Vector3Int.Max(p,hi);}
        min=Vector3Int.Min(min,lo);max=Vector3Int.Max(max,hi);
        if(count<9||Pier.game.Busy(count)){
            for(int j=0;j<count;j++){int i=work[j];if(j<6)Pier.game.Chip(World(Coord(i)),data[i],s,kick,impact,blast);data[i]=0;}
            return null;
        }
        var dims=hi-lo+Vector3Int.one;int[] chunk=new int[dims.x*dims.y*dims.z];
        for(int j=0;j<count;j++){int i=work[j];var p=Coord(i)-lo;chunk[p.x+dims.x*(p.y+dims.y*p.z)]=data[i];data[i]=0;}
        var part=Make("Fracture",transform.TransformPoint((Vector3)lo*s),transform.rotation,Pier.game.map,s,dims.x,dims.y,dims.z,chunk,0,true);
        var rb=part.body;
        float power=Mathf.Clamp(40/Mathf.Sqrt(count),.22f,1);
        rb.linearVelocity=Vector3.ClampMagnitude((body?body.GetPointVelocity(rb.worldCenterOfMass):Vector3.zero)+kick*power,Mathf.Lerp(4.8f,12,Mathf.Clamp01(1-rb.mass/600)));
        rb.angularVelocity=body?body.angularVelocity:Vector3.Cross(Vector3.up,kick.normalized)*(.35f+power*.55f);
        part.ageOfCrack=ageOfCrack;
        Pier.game.Register(part);
        return part;
    }
    // Break over-size rigid slabs at the contact plane after a hard landing.
    public void Crack(Vector3 at){
        if(!body||ageOfCrack>=2||!gameObject.activeInHierarchy)return;
        ageOfCrack++;
        var p=Local(at);
        int k=ny>=nx&&ny>=nz?1:nx>=nz?0:2;
        int width=k==1?ny:k==0?nx:nz;
        if(width*s<3.7f)return;
        int mid=Mathf.RoundToInt(Mathf.Clamp(p[k],width*.31f,width*.69f));
        var lo=new Vector3Int(nx,ny,nz);var hi=Vector3Int.zero;
        Scratch();
        for(int i=0;i<data.Length;i++){
            if(data[i]==0)continue;
            var q=Coord(i);
            if(q[k]==mid+(int)(Mathf.Sin(q[(k+1)%3]*.36f)*1.43f)||q[k]==mid){
                if(Random.value<.05f)Pier.game.Chip(World(q),data[i],s,Vector3.up*2,at,false);
                data[i]=0;
            }
        }
        SplitMoving(at,Vector3.up*.3f,false);
    }
    public Volume Extract(Vector3 at,Vector3 forward){
        if(prop)return this;
        Vector3 center=Local(at+forward*.24f);
        float width=.78f/s;
        Scratch();int last=0;
        int extent=Mathf.CeilToInt(width)+1;
        var lo=Vector3Int.Max(Vector3Int.zero,Vector3Int.FloorToInt(center)-Vector3Int.one*extent);
        var hi=Vector3Int.Min(new Vector3Int(nx,ny,nz),Vector3Int.CeilToInt(center)+Vector3Int.one*extent);
        for(int z=lo.z;z<hi.z;z++)for(int y=lo.y;y<hi.y;y++)for(int x=lo.x;x<hi.x;x++){
            int i=At(x,y,z);if(data[i]==0)continue;
            Vector3 d=(new Vector3(x,y,z)-center)/width;
            if(d.sqrMagnitude<1.16f&&Mathf.Max(Mathf.Abs(d.x),Mathf.Abs(d.y),Mathf.Abs(d.z))<.87f)work[last++]=i;
        }
        if(last<9)return null;
        Volume chunk=Detach(last,at,-forward*3,false,ref lo,ref hi);
        revision++;Pier.game.damage+=last;
        Structural(at,-forward*2.4f,false,ref lo,ref hi);
        Redraw(lo,hi);
        return chunk;
    }
}
