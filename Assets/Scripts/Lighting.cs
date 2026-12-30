using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
public partial class Pier{
    RenderTexture skyMap;
    Camera mirror;
    Material ocean;
    const float waterLevel=-1.98f;
    ComputeShader scatter;
    ComputeBuffer blocks;
    RenderTexture a,b;
    int[] dims;
    int updateLight=-1;
    Vector3 sunDir;
    Lens lens;
    public static RenderTexture LightGrid(Volume o){
        var rt=new RenderTexture(o.nx,o.ny,0,RenderTextureFormat.ARGBHalf,RenderTextureReadWrite.Linear);
        rt.dimension=TextureDimension.Tex3D;rt.volumeDepth=o.nz;rt.enableRandomWrite=true;rt.filterMode=FilterMode.Bilinear;
        rt.wrapMode=TextureWrapMode.Clamp;rt.Create();return rt;
    }
    void InitSea(){
        sunDir=-sun.transform.forward;
        Shader.SetGlobalVector("_SunDir",sunDir);
        RenderSettings.skybox=new Material(Resources.Load<Shader>("SeaSky"));
        skyMap=new RenderTexture(720,400,24,RenderTextureFormat.ARGBHalf);
        skyMap.wrapMode=TextureWrapMode.Clamp;
        mirror=Child("Calanque").gameObject.AddComponent<Camera>();mirror.enabled=false;
        mirror.clearFlags=CameraClearFlags.Skybox;mirror.cullingMask=1|(1<<15);mirror.allowMSAA=false;
        mirror.allowHDR=true;mirror.targetTexture=skyMap;
        ocean=new Material(Resources.Load<Shader>("Lagoon"));ocean.SetTexture("_Reflection",skyMap);
        var plane=GameObject.CreatePrimitive(PrimitiveType.Quad);
        plane.name="Tide";plane.layer=11;
        plane.transform.SetPositionAndRotation(new Vector3(0,waterLevel,0),Quaternion.Euler(90,0,0));
        plane.transform.localScale=new Vector3(465,465,1);
        plane.GetComponent<Collider>().enabled=false;
        var renderer=plane.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=ocean;renderer.shadowCastingMode=ShadowCastingMode.Off;
        scatter=Instantiate(Resources.Load<ComputeShader>("Transport"));
        lens=cam.gameObject.AddComponent<Lens>();
    }
    void Illuminate(){
        if(a==null){
            dims=new int[]{atlas.nx,atlas.ny,atlas.nz};
            a=LightGrid(atlas);b=LightGrid(atlas);
            blocks=new ComputeBuffer(atlas.data.Length,4);
            scatter.SetInts("_Dim",dims);scatter.SetVector("_Day",sunDir);
            Shader.SetGlobalVector("_House",atlas.transform.position);
            Shader.SetGlobalVector("_InvHouse",new Vector4(1f/atlas.nx/atlas.s,1f/atlas.ny/atlas.s,1f/atlas.nz/atlas.s,0));
        }
        blocks.SetData(atlas.data);
        int seed=scatter.FindKernel("Seed"),bounce=scatter.FindKernel("Bounce");
        int x=(dims[0]+3)/4,y=(dims[1]+3)/4,z=(dims[2]+3)/4;
        scatter.SetBuffer(seed,"_Cells",blocks);scatter.SetTexture(seed,"_Write",a);scatter.Dispatch(seed,x,y,z);
        for(int pass=0;pass<16;pass++){
            scatter.SetTexture(bounce,"_Read",a);scatter.SetTexture(bounce,"_Write",b);scatter.Dispatch(bounce,x,y,z);
            var t=a;a=b;b=t;
        }
        Shader.SetGlobalTexture("_Irradiance",a);
        updateLight=atlas.revision;
    }
    void LateUpdate(){
        if(!atlas||paused)return;
        if(updateLight!=atlas.revision)Illuminate();
        var p=cam.transform.position;
        if(p.y<waterLevel+.05f)return;
        if(Mathf.Abs(p.x)<17&&p.z<9&&p.z> -14&&Time.frameCount%4!=0)return;
        Matrix4x4 refl=Matrix4x4.identity;
        refl.m11=-1;refl.m13=2*waterLevel;
        var world=cam.worldToCameraMatrix*refl;
        mirror.transform.position=refl.MultiplyPoint(p);
        mirror.worldToCameraMatrix=world;
        Vector3 wp=world.MultiplyPoint(new Vector3(0,waterLevel+.025f,0)),wn=world.MultiplyVector(Vector3.up);
        mirror.projectionMatrix=cam.CalculateObliqueMatrix(new Vector4(wn.x,wn.y,wn.z,-Vector3.Dot(wp,wn)));
        ocean.SetMatrix("_Mirror",GL.GetGPUProjectionMatrix(mirror.projectionMatrix,false)*world);
        GL.invertCulling=true;
        try{mirror.Render();}finally{GL.invertCulling=false;}
    }
    void OnDestroy(){
        blocks?.Dispose();if(a)a.Release();if(b)b.Release();if(skyMap)skyMap.Release();
    }
    partial void Setup(){
        InitSea();InitEffects();InitHud();
    }
    partial void ResetExtra(){
        updateLight=-1;ResetEffects();ResetGoal();
    }
    partial void TickExtra(){
        UpdateEffects();TickGoal();
    }
    partial void InitEffects();
    partial void InitHud();
    partial void ResetEffects();
    partial void ResetGoal();
    partial void UpdateEffects();
    partial void TickGoal();
}
