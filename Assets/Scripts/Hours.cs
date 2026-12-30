using UnityEngine;
using System.Collections.Generic;

public partial class Pier{
    int hour;
    bool torch;
    class Fixture {
        public Volume owner;
        public Vector3Int anchor;
        public Vector3 source;
        public Color tint;
        public float range;
        public Fixture(Volume vol,Vector3Int at,Color color,float range){
            owner=vol;anchor=at;source=vol.World(at)+Vector3.down*.3f;
            tint=color;this.range=range;
        }
        public bool live=>(owner.Get(anchor)>>24)==5;
    }
    readonly List<Fixture> lamps=new List<Fixture>();
    readonly Vector4[] lampP=new Vector4[22],lampC=new Vector4[22];
    Volume tower;
    float glint;
    void SetHour(int n){
        hour=n;
        var light=n==0?new Vector3(.38f,-.51f,1):n==1?new Vector3(-.43f,-.245f,1):new Vector3(.66f,-.65f,-1);
        sun.transform.rotation=Quaternion.LookRotation(light);
        sunDir=-sun.transform.forward;Shader.SetGlobalVector("_SunDir",sunDir);
        sun.color=n==0?new Color(1,.86f,.63f):n==1?new Color(1,.57f,.30f):new Color(.48f,.65f,1);
        sun.intensity=n==0?.94f:n==1?1.17f:.29f;
        Shader.SetGlobalFloat("_Gilt",n==1?1:0);
        Shader.SetGlobalFloat("_Dusk",n==2?1:0);
        updateLight=-1;
        if(scatter)scatter.SetVector("_Day",sunDir);
        if(lens)lens.exposure=n==2?1.08f:1;
        if(cam)Note(n==0?"ПОЛДЕНЬ":n==1?"НИЗКОЕ СОЛНЦЕ":"СИНИЙ ЧАС  /  F   фонарь",1.65f);
    }
    void ObserveFixtures(Volume item){
        void AddLamp(int x,int y,int z,Color col,float range){
            if(lamps.Count<lampP.Length)lamps.Add(new Fixture(item,new Vector3Int(x,y,z),col,range));
        }
        Color flame=new Color(1,.65f,.28f),ice=new Color(.70f,.87f,1);
        switch(item.name){
            case "Atlas":
                AddLamp(17,20,2,flame*1.75f,4.2f);
                AddLamp(64,20,2,flame*1.6f,4.2f);
                AddLamp(89,20,2,flame*2.5f,5.5f);
                AddLamp(36,45,30,flame*2.6f,7.2f);
                AddLamp(79,45,30,ice*2.7f,6.7f);
                break;
            case "Relay":AddLamp(24,24,20,flame*3.2f,6);AddLamp(58,24,20,flame*2.4f,6);break;
            case "Viaduct":
                AddLamp(2,48,2,flame*2,4.5f);AddLamp(44,48,39,ice*1.7f,4);
                AddLamp(2,48,77,flame*2,4);AddLamp(44,48,113,ice*1.7f,4);
                break;
            case "Fuel":AddLamp(14,32,8,ice*5.5f,8);AddLamp(46,32,26,flame*4.9f,9);AddLamp(79,32,8,ice*5.5f,8);break;
            case "Mast":AddLamp(3,49,3,flame*9,11);break;
            case "Pharos":tower=item;AddLamp(25,16,6,ice*2.4f,5);break;
            case "Prices":AddLamp(15,59,3,flame*3,7);break;
        }
    }
    void Lights(){
        if(!audit){
            if(Input.GetKeyDown(KeyCode.L))SetHour((hour+1)%3);
            if(Input.GetKeyDown(KeyCode.F)){torch=!torch;Play(5,cam.transform.position,.23f);}
        }
        bool emit=Time.time>glint;
        if(emit)glint=Time.time+.08f;
        for(int k=0;k<lampP.Length;k++){
            if(k>=lamps.Count||!lamps[k].live){lampC[k]=Vector4.zero;continue;}
            var o=lamps[k];
            lampP[k]=new Vector4(o.source.x,o.source.y,o.source.z,1/(o.range*o.range));
            lampC[k]=o.tint*(hour==0?.14f:hour==1?.62f:1.12f);
            if(hour!=0&&emit){
                Color c=o.tint/Mathf.Max(o.tint.maxColorComponent,.01f);c.a=hour==2?.14f:.064f;
                Add(o.source+Vector3.up*.17f,Vector3.zero,o.range*.18f,.135f,c,4);
            }
        }
        Shader.SetGlobalVectorArray("_Bulbs",lampP);Shader.SetGlobalVectorArray("_Lumens",lampC);
        Vector3 eye=cam.transform.position;
        Shader.SetGlobalVector("_BeamStart",new Vector4(eye.x,eye.y,eye.z,torch?1:0));
        Shader.SetGlobalVector("_BeamDir",cam.transform.forward);
        float a=Time.time*.78f;
        Shader.SetGlobalVector("_Beacon",new Vector4(Mathf.Sin(a),-.135f,Mathf.Cos(a),tower&&tower.Get(24,99,24)!=0?(powered?1:hour==2?.23f:0):0));
    }
}
