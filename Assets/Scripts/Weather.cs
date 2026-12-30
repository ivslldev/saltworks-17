using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using Random=UnityEngine.Random;

public partial class Pier {
    const int Limit=1250;
    struct Puff{
        public Vector3 p,vel;
        public float life,age,scale,seed,turn;
        public int kind;
        public Color tint;
    }
    class Fire{public Vector3 p;public float left,next,strength;}
    List<Fire> fires=new List<Fire>();
    Puff[] motes=new Puff[Limit];
    int active;
    List<Vector3> vert=new List<Vector3>(Limit*4);
    List<Color> tint=new List<Color>(Limit*4);
    List<Vector2> tex=new List<Vector2>(Limit*4);
    List<Vector4> datum=new List<Vector4>(Limit*4);
    List<int> winding=new List<int>(Limit*6);
    Mesh mist;
    Material soft;
    AudioSource[] players=new AudioSource[24];
    AudioSource seaLoop,fireLoop;
    AudioClip[] films;
    int voice;
    float nextStep,nextSplash,crumble;
    bool underwater;
    float footDistance;
    bool mute;
    float rangeLevel=.68f;
    partial void InitEffects(){
        string[] labels={"swing","brick","glass","boom","fall","arm","timber","iron","launch","signal","step0","step1","step2","splash","coast","burn","strain"};
        films=new AudioClip[labels.Length];
        for(int i=0;i<labels.Length;i++)films[i]=Resources.Load<AudioClip>("FX/"+labels[i]);
        for(int i=0;i<players.Length;i++){
            var player=players[i]=Child("Transient",transform).gameObject.AddComponent<AudioSource>();
            player.playOnAwake=false;player.spatialBlend=.77f;player.minDistance=5;player.maxDistance=65;
            player.dopplerLevel=0;player.rolloffMode=AudioRolloffMode.Logarithmic;
        }
        seaLoop=gameObject.AddComponent<AudioSource>();seaLoop.clip=films[14];seaLoop.loop=true;seaLoop.volume=.17f;seaLoop.Play();
        fireLoop=gameObject.AddComponent<AudioSource>();fireLoop.clip=films[15];fireLoop.loop=true;fireLoop.volume=0;fireLoop.Play();
        AudioListener.volume=rangeLevel;
        var obj=Child("Spindrift",transform);
        mist=obj.gameObject.AddComponent<MeshFilter>().mesh=new Mesh{name="Ash"};
        mist.MarkDynamic();var mr=obj.gameObject.AddComponent<MeshRenderer>();
        soft=new Material(Resources.Load<Shader>("Cinder"));mr.sharedMaterial=soft;
        mr.shadowCastingMode=ShadowCastingMode.Off;mr.receiveShadows=false;
        obj.gameObject.layer=12;
    }
    partial void ResetEffects(){
        active=0;mist.Clear();fires.Clear();foreach(var player in players)player.Stop();
        underwater=false;footDistance=0;
    }
    void Play(int i,Vector3 p,float volume=1,float speed=1){
        if(mute)return;
        var player=players[voice++%players.Length];player.transform.position=p;
        player.clip=films[i];player.volume=volume;
        player.pitch=Random.Range(.89f,1.09f)*speed;
        player.spatialBlend=(i==0||i==8||i==9||i>=10)?.05f:.81f;player.Play();
    }
    partial void Cue(int type,Vector3 p){Play(type,p,type==0?.55f:type==3?.88f:.82f);}
    void Add(Vector3 p,Vector3 velocity,float r,float life,Color rgb,int kind){
        if(active>=Limit)return;
        motes[active++]=new Puff{p=p,vel=velocity,life=life,scale=r,seed=Random.Range(0f,54),turn=Random.Range(-1f,1f),kind=kind,tint=rgb};
    }
    void Spark(Vector3 p,Vector3 velocity){
        Add(p,velocity,Random.Range(.016f,.033f),Random.Range(.23f,.72f),new Color(1,.60f,.13f,1),2);
    }
    void Flame(Vector3 p,float strength){
        Vector3 v=Random.insideUnitSphere*strength;v.y=Mathf.Abs(v.y)*1.6f+1.7f;
        Add(p,v,Random.Range(.44f,.96f)*strength,Random.Range(.38f,.86f),new Color(1,.5f,.2f,.96f),1);
    }
    void Cloud(Vector3 p,float r,bool black){
        for(int i=0;i<(black?18:12);i++){
            Vector3 outDir=Random.insideUnitSphere;outDir.y=Mathf.Abs(outDir.y);
            Vector3 dir=outDir*r*3.5f;
            Color color=black?new Color(.21f,.182f,.156f,.73f):new Color(.71f,.61f,.49f,.42f);
            Add(p+outDir*r*.43f,dir,Random.Range(.45f,1.12f)*r,Random.Range(1,2.3f)*(black?1.6f:1),color,0);
        }
    }
    public void Debris(Vector3 p,float strength,float mass){
        if(strength<3.2f||mass<4||Time.time<crumble)return;
        crumble=Time.time+.097f;float size=Mathf.Clamp(Mathf.Sqrt(mass)/17,.25f,1.75f);
        Cloud(p,size,false);Play(mass<100?1:4,p,.4f+size*.16f,Random.Range(.61f,.92f));
        if(mass>300)shake=Mathf.Max(shake,Mathf.Min(.105f,.48f/(Vector3.Distance(p,cam.transform.position)+1)));
    }
    partial void Burst(Vector3 p,int type,float r){
        if(r>1){
            bool petrol=type==9&&r>3.5f;
            Cloud(p,1.35f*r,petrol);
            for(int i=0;i<62;i++){
                var dir=Random.onUnitSphere;
                Spark(p+dir*r*.27f,dir*Random.Range(4,17)+Vector3.up*3);
                if(i%3==0)Flame(p+dir*r*.55f,r*.63f);
            }
            Add(p,Vector3.zero,r*2.9f,.35f,new Color(1,.51f,.16f,1),4);
            if(petrol){
                foreach(var site in fires)if((site.p-p).sqrMagnitude<3.5f){site.left=20;return;}
                var seat=p;
                if(Physics.Raycast(p+Vector3.up*.3f,Vector3.down,out var bed,6f,1,QueryTriggerInteraction.Ignore))
                    seat=bed.point+Vector3.up*.17f;
                fires.Add(new Fire{p=seat,left=Random.Range(17,27),strength=Random.Range(.74f,1.42f)});
            }
            return;
        }
        if(type==3||type==6||type==7){
            for(int j=0;j<22;j++)Spark(p,Random.insideUnitSphere*7-cam.transform.forward);
        }
        if(type!=4)Cloud(p-cam.transform.forward*.15f,r*.89f,false);
        else for(int i=0;i<23;i++)Add(p,Random.insideUnitSphere*4,.026f,.46f,new Color(.5f,.88f,1,.8f),2);
    }
    void StepFire(){
        float dist=99;
        int light=5;
        for(int j=fires.Count-1;j>=0;j--){
            var fire=fires[j];fire.left-=Time.deltaTime;
            if(fire.left<=0){fires.RemoveAt(j);continue;}
            float strength=Mathf.Min(1,fire.left*.29f)*fire.strength;
            Vector3 p=fire.p;
            dist=Mathf.Min(dist,Vector3.Distance(cam.transform.position,p));
            if(light<10)Point(light++,p+Vector3.up*.65f,6*strength,new Color(1,.42f,.12f)*strength*Random.Range(1.89f,2.44f));
            if(Time.time<fire.next)continue;
            fire.next=Time.time+.057f;
            Vector3 rand=Random.insideUnitSphere;
            rand.y*=.18f;
            Flame(p+rand*.76f,strength);Flame(p-rand*.71f,strength);
            if(Random.value<.55f)Flame(p+rand*1.29f,strength*.45f);
            if(Random.value<.43f)Spark(p+rand*.35f,rand*3+Vector3.up*5);
            if(Random.value<.58f)Add(p+Vector3.up*1.6f,new Vector3(.63f,Random.Range(1.8f,2.8f),.18f)+rand*.54f,1.58f*strength,4.3f,new Color(.188f,.19f,.20f,.75f),3);
        }
        for(int i=light;i<10;i++)Point(i,Vector3.zero,1,Color.black);
        fireLoop.volume=Mathf.Clamp01(6/dist)*.52f*(fires.Count>0?1:0);
    }
    partial void UpdateEffects(){
        float delta=Time.deltaTime;
        StepFire();
        if(!audit&&Input.GetKeyDown(KeyCode.M)){mute=!mute;AudioListener.volume=mute?0:rangeLevel;}
        bool wet=pawn.position.y< -1.66f;
        if(wet&&!underwater&&Time.time>nextSplash){
            Play(13,pawn.position,.55f);
            for(int j=0;j<40;j++)Add(pawn.position+Vector3.up*.17f,Vector3.up*4+Random.insideUnitSphere*4,.053f,.52f,new Color(.48f,.73f,.82f,.55f),2);
            nextSplash=Time.time+1.1f;
        }
        underwater=wet;
        if(cc.isGrounded&&cc.velocity.sqrMagnitude>1){
            footDistance+=new Vector2(cc.velocity.x,cc.velocity.z).magnitude*delta;
            if(footDistance>1.84f&&Time.time>nextStep){
                nextStep=Time.time+.19f;footDistance=0;
                Play(Random.Range(10,13),pawn.position,.24f);
            }
        }
        seaLoop.volume=Mathf.Lerp(seaLoop.volume,Mathf.Abs(pawn.position.x)<6&&pawn.position.z>0&&pawn.position.z<8?.067f:.18f,delta*3);
        DrawPuffs(delta);
    }
    void DrawPuffs(float dt){
        vert.Clear();tint.Clear();tex.Clear();datum.Clear();winding.Clear();
        var eye=cam.transform;
        Vector3 right=eye.right,up=eye.up;
        for(int j=0;j<active;j++){
            ref var puff=ref motes[j];
            puff.age+=dt;
            if(puff.age>puff.life){puff=motes[--active];j--;continue;}
            float u=puff.age/puff.life;
            if(puff.kind==2){puff.vel.y-=11*dt;puff.vel*=Mathf.Exp(-dt*1.35f);}
            else if(puff.kind==3){puff.vel.x+=dt*.38f;}
            else {
                puff.vel*=Mathf.Exp(-(puff.kind==1?1.12f:3.63f)*dt);
                puff.vel.y+=(puff.kind==1?1.7f:.86f)*dt;puff.vel.x+=dt*.6f;
            }
            puff.p+=puff.vel*dt;
            if(puff.kind==2&&puff.p.y<0&&puff.p.y>-.3f)puff.vel.y=Mathf.Abs(puff.vel.y)*.25f;
            if(Vector3.Dot(eye.forward,puff.p-eye.position)<-.1f)continue;
            float size=puff.scale*(puff.kind==2?1:puff.kind==1?1.18f-u*.8f:.42f+u*1.1f);
            float theta=puff.kind==1?puff.turn*.19f:puff.seed+u*puff.turn*.7f;
            Vector3 x=right*(size*Mathf.Cos(theta))+up*(size*Mathf.Sin(theta));
            Vector3 y=up*(size*Mathf.Cos(theta))-right*(size*Mathf.Sin(theta));
            if(puff.kind==2)y=puff.vel*.018f+y;
            if(puff.kind==1)y*=1.47f;
            int first=vert.Count;
            vert.Add(puff.p-x-y);vert.Add(puff.p+x-y);vert.Add(puff.p+x+y);vert.Add(puff.p-x+y);
            tex.Add(new Vector2(-1,-1));tex.Add(new Vector2(1,-1));tex.Add(new Vector2(1,1));tex.Add(new Vector2(-1,1));
            Color c=puff.tint;c.a*=1-u*u;
            if(puff.kind==0)c.a*=(1-u);
            for(int k=0;k<4;k++){tint.Add(c);datum.Add(new Vector4(u,puff.kind,puff.seed,puff.scale));}
            winding.Add(first);winding.Add(first+1);winding.Add(first+2);winding.Add(first);winding.Add(first+2);winding.Add(first+3);
        }
        if((eye.position-new Vector3(0,3.3f,4)).sqrMagnitude<230){
            // Fine salt carried in the shafts. The lighting volume hides dust behind intact walls.
            for(int k=1;k<=740;k++){
                float drift=Time.time*.34f+k*8.32f;
                Vector3 center=new Vector3(
                    ((k*641)%911)*.0126f-5.67f+Mathf.Sin(drift)*.13f,
                    ((k*383)%673)*.00942f+.18f+Mathf.Cos(drift*.85f)*.12f,
                    ((k*727)%919)*.00791f+.39f+Mathf.Sin(drift*1.35f)*.093f);
                Vector3 offset=center-eye.position;
                if(Vector3.Dot(eye.forward,offset)<.5f||offset.sqrMagnitude>124)continue;
                float radius=.00285f+.00114f*(k%4);
                Vector3 a=right*radius,b=up*radius;
                int start=vert.Count;
                vert.Add(center-a-b);vert.Add(center+a-b);vert.Add(center+a+b);vert.Add(center-a+b);
                tex.Add(new Vector2(-1,-1));tex.Add(new Vector2(1,-1));tex.Add(new Vector2(1,1));tex.Add(new Vector2(-1,1));
                for(int l=0;l<4;l++){tint.Add(new Color(1.75f,1.39f,.91f,.44f));datum.Add(new Vector4(0,5,0,0));}
                winding.Add(start);winding.Add(start+1);winding.Add(start+2);winding.Add(start);winding.Add(start+2);winding.Add(start+3);
            }
        }
        mist.Clear();mist.SetVertices(vert);mist.SetColors(tint);mist.SetUVs(0,tex);mist.SetUVs(1,datum);mist.SetTriangles(winding,0);
    }
}
