using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Random=UnityEngine.Random;

public partial class Pier:MonoBehaviour {
    public static Pier game;
    public static Material wall,pane;
    public static PhysicsMaterial slip;
    public Transform map;
    public int damage;
    Camera cam,handCamera;
    Transform pawn,grip;
    CharacterController cc;
    Vector3 spawn=new Vector3(-5.45f,.1f,-9.7f);
    Vector2 inertia;
    float roll,knock;
    float sensitivity=1.82f;
    float yaw,pitch,vy,travel,bob,swing=-10,shake,delay;
    bool strike,hidden,paused,audit;
    int tool;
    List<Volume> held=new List<Volume>();
    List<Volume> pieces=new List<Volume>();
    List<Transform> charges=new List<Transform>();
    Queue<Vector3> pending=new Queue<Vector3>();
    float fuse;
    Volume atlas;
    Light sun;
    Vector4[] points=new Vector4[12],hues=new Vector4[12];
    Vector3 flash;
    float brightness;
    int chips;
    Material floorMat;
    Dictionary<int,Material> mats=new Dictionary<int,Material>();
    public static Transform Child(string name,Transform root=null){
        var t=new GameObject(name).transform;t.SetParent(root,false);return t;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){if(game==null)new GameObject("Saltworks").AddComponent<Pier>();}
    void Start(){
        game=this;
        audit=Array.IndexOf(Environment.GetCommandLineArgs(),"-audit")>=0;
#if SALT_FULLSCREEN && !UNITY_EDITOR
        // Restore native fullscreen even after an earlier Alt+Enter or window resize.
        var output=Display.main;
        Screen.SetResolution(output.systemWidth,output.systemHeight,FullScreenMode.FullScreenWindow);
#endif
        Application.targetFrameRate=120;Application.runInBackground=true;
        QualitySettings.vSyncCount=0; QualitySettings.antiAliasing=2;
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        QualitySettings.shadowDistance=67;QualitySettings.shadowCascades=4;QualitySettings.shadowProjection=ShadowProjection.StableFit;
        QualitySettings.shadowCascade4Split=new Vector3(.1f,.27f,.52f);
        Physics.IgnoreLayerCollision(15,10);Physics.IgnoreLayerCollision(9,10);Physics.IgnoreLayerCollision(9,9);
        slip=new PhysicsMaterial("Shear"){dynamicFriction=.31f,staticFriction=.32f,bounciness=.012f,frictionCombine=PhysicsMaterialCombine.Minimum};
        wall=new Material(Resources.Load<Shader>("Stone"));
        pane=new Material(Resources.Load<Shader>("Pane"));
        floorMat=Paint(0x0a9a917e);
        sun=Child("Last light").gameObject.AddComponent<Light>();sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.LookRotation(new Vector3(.38f,-.51f,1));
        sun.color=new Color(1,.86f,.63f);sun.intensity=.94f;
        sun.shadows=LightShadows.Soft;sun.shadowStrength=.98f;sun.shadowBias=.033f;sun.shadowNormalBias=.22f;
        sun.shadowCustomResolution=4096;RenderSettings.sun=sun;
        pawn=Child("Diver");pawn.gameObject.layer=10;
        cc=pawn.gameObject.AddComponent<CharacterController>();cc.height=1.76f;cc.radius=.285f;cc.center=Vector3.up*.89f;cc.skinWidth=.021f;cc.stepOffset=.38f;cc.minMoveDistance=0;
        cam=Child("View",pawn).gameObject.AddComponent<Camera>();
        cam.gameObject.AddComponent<AudioListener>();cam.tag="MainCamera";cam.nearClipPlane=.04f;cam.farClipPlane=280;cam.fieldOfView=64;
        cam.cullingMask=~(1<<8);cam.allowHDR=true;cam.backgroundColor=new Color(.54f,.76f,.9f);
        handCamera=Child("Gloves",cam.transform).gameObject.AddComponent<Camera>();handCamera.nearClipPlane=.02f;handCamera.farClipPlane=3;handCamera.fieldOfView=59;
        handCamera.depth=2;handCamera.cullingMask=1<<8;handCamera.clearFlags=CameraClearFlags.Depth;
        grip=Child("Tools",cam.transform);
        Setup();
        ResetMap();Lock(true);
        if(audit)StartCoroutine(Drive());
    }
    void Lock(bool on){
        Cursor.lockState=on&&!audit?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!on||audit;
    }
    public Material Paint(int packed){
        if(mats.TryGetValue(packed,out var mat))return mat;
        mat=new Material(wall);mat.SetColor("_Base",Volume.Tint(packed));mat.SetFloat("_Override",1);
        mats.Add(packed,mat);return mat;
    }
    public GameObject Box(Vector3 center,Vector3 size,int color,Transform root,bool collider=true){
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(root,false);go.transform.localPosition=center;go.transform.localScale=size;
        go.GetComponent<Renderer>().sharedMaterial=Paint(color);
        if(!collider)go.GetComponent<Collider>().enabled=false;return go;
    }
    void ResetMap(){
        if(map){map.gameObject.SetActive(false);Destroy(map.gameObject);}
        foreach(var o in held)if(o)Destroy(o.gameObject);
        ResetTools();lastStrain=-10;fuse=0;damage=0;held.Clear();pieces.Clear();charges.Clear();pending.Clear();burned.Clear();shake=0;brightness=0;strike=false;delay=0;swing=-10;tool=0;
        lamps.Clear();map=Child("Quay");
        var timer=System.Diagnostics.Stopwatch.StartNew();
        using(var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Pier").bytes))){
            int count=r.ReadInt32();
            for(int i=0;i<count;i++){
                Volume o=Volume.Read(r,map);
                if(o.held){o.transform.SetParent(grip,false);held.Add(o);}
                if(o.cut>0)o.Engineer();
                if(o.name=="Atlas")atlas=o;
                ObserveFixtures(o);
                if(o.core)PutRecorder(o,o.name=="LogA"?0:1);
            }
        }
        Box(new Vector3(0,-3,-3.5f),new Vector3(52,3,41),0x0a635951,map);
        Box(new Vector3(0,-3,44),new Vector3(30,3,24),0x0a635951,map);
        Box(new Vector3(0,-4.95f,10),new Vector3(180,1,210),0x0a625949,map);
        ResetExtra();
        Physics.SyncTransforms();
        Place(spawn,23,-8);
        Debug.Log("Ready "+timer.ElapsedMilliseconds+" ms; columns "+atlas.originalLegs);
    }
    void Place(Vector3 position,float angle,float angleY){
        cc.enabled=false;pawn.position=position;yaw=angle;pitch=angleY;vy=travel=bob=roll=knock=0;inertia=Vector2.zero;cc.enabled=true;Pose();
    }
    public void Register(Volume piece){pieces.Add(piece);}
    public bool Busy(int count){
        if(pieces.Count>60)pieces.RemoveAll(o=>!o);
        return pieces.Count>75&&count<180;
    }
    public void Chip(Vector3 p,int value,float size,Vector3 kick,Vector3 impact,bool blast){
        if(chips++>35)return;
        var o=Box(p,Vector3.one*(size*Random.Range(.42f,1.08f)),value,map);
        o.layer=9;
        var rb=o.AddComponent<Rigidbody>();rb.mass=.3f;rb.maxDepenetrationVelocity=2;
        rb.linearVelocity=(blast?(p-impact).normalized*Random.Range(2f,12f):kick*Random.Range(-.8f,.8f))+Vector3.up*Random.Range(.6f,3f)+Random.insideUnitSphere*2.3f;
        rb.angularVelocity=Random.insideUnitSphere*18;
        Destroy(o,Random.Range(8,20));
    }
    float lastStrain=-10;
    public void Strain(Vector3 contact,float bearing,float reserve){
        if(Time.time-lastStrain<.78f||pending.Count>0)return;
        lastStrain=Time.time;
        var at=new Vector3(contact.x,bearing-.074f,contact.z);
        Play(16,at,.69f,Mathf.Lerp(.69f,1.02f,reserve));
        for(int j=0;j<18;j++){
            Vector3 fleck=Random.insideUnitSphere;
            Add(at+fleck*.32f,fleck*.59f+Vector3.down,.021f,Random.Range(.34f,.88f),new Color(.19f,.133f,.084f,.85f),2);
        }
    }
    public void Collapse(Vector3 p,string structure){if(structure=="Atlas")roofLost=true;if(structure=="Viaduct")viaductLost=true;shake=.11f;Debug.Log("Yield "+p);Cue(4,p);Cloud(p,2.4f,false);}
    public void Ignite(Vector3 p){
        foreach(var q in burned)if(Vector3.Distance(p,q)<2.55f)return;
        fuelLost=true;burned.Add(p);pending.Enqueue(p);
    }
    List<Vector3> burned=new List<Vector3>();
    public void Blast(Vector3 p,float radius){
        flash=p;brightness=17;knock=.48f;shake=Mathf.Min(.26f,2.6f/(3+Vector3.Distance(p,pawn.position)));
        var victims=new HashSet<Volume>();
        foreach(var c in Physics.OverlapSphere(p,radius*1.45f,1|(1<<15),QueryTriggerInteraction.Ignore)){
            Volume o=c.GetComponentInParent<Volume>();if(o&&!o.core)victims.Add(o);
        }
        foreach(var o in victims)if(o&&o.gameObject.activeInHierarchy){
            Vector3 away=(o.transform.position+new Vector3(o.nx,o.ny,o.nz)*(.5f*o.s)-p).normalized;
            o.Dig(p,radius,(away+Vector3.up*.55f)*7,true);
        }
        bool petrol=false;
        foreach(var q in burned)if((p-q).sqrMagnitude<.6f){petrol=true;break;}
        Burst(p,petrol?9:10,radius);Cue(3,p);
    }
    bool Aim(float reach,out RaycastHit hit){
        return Physics.Raycast(cam.transform.position,cam.transform.forward,out hit,reach,1|(1<<15),QueryTriggerInteraction.Ignore);
    }
    void Use(){
        if(tool==3){if(!claw&&Time.time>delay)Grab();return;}
        if(tool==0){if(Time.time<swing+.51f)return;swing=Time.time;strike=true;Cue(0,cam.transform.position);return;}
        if(Time.time<delay)return;
        if(Aim(80,out var hit)){
            var p=hit.point;
            if(tool==1){Play(8,cam.transform.position,.67f);Blast(p,2.45f);delay=Time.time+.58f;}
            if(tool==4){Salvo(hit);return;}
            if(tool==2){Stick(hit);delay=Time.time+.34f;Cue(5,p);}
        }
    }
    void Detonate(){
        if(tool==3&&claw){Throw();return;}
        foreach(var p in charges)if(p){pending.Enqueue(p.position);Destroy(p.gameObject);}charges.Clear();
    }
    void Hit(){
        if(Aim(2.9f,out var hit)){
            var origin=hit.point+cam.transform.forward*.064f;
            var o=hit.collider.GetComponentInParent<Volume>();
            int t=o?o.Dig(origin,.635f,cam.transform.forward*3.4f,false):10;
            knock=.92f;shake=.034f;Burst(hit.point,t,.52f);Cue(t==4?2:t==2?6:t==6||t==7||t==3?7:1,hit.point);
            if(audit)Debug.Log($"HAMMER {hit.point} material {t} total {damage}");
        }
    }
    void Walk(Vector2 input,bool jump,bool run,bool low){
        float dt=Time.deltaTime;
        pawn.rotation=Quaternion.Euler(0,yaw,0);
        bool grounded=cc.isGrounded;
        if(!low&&cc.height<1.7f)low=Physics.CheckSphere(pawn.position+Vector3.up*1.48f,.28f,1);
        cc.height=low?1.1f:1.76f;cc.center=Vector3.up*(cc.height*.5f+.01f);
        if(grounded&&vy<=0)vy=-2;
        if(jump&&grounded)vy=6.6f;
        if(pawn.position.y< -2.92f)vy=Mathf.Clamp((-2.92f-pawn.position.y)*9,1,4);
        if(pawn.position.y< -1.45f&&(jump||Input.GetKey(KeyCode.Space)))vy=12.1f;
        vy-=17.5f*dt;
        var step=pawn.TransformDirection(Vector3.ClampMagnitude(new Vector3(input.x,0,input.y),1))*(low?2.45f:run?7.3f:4.5f);
        var flags=cc.Move((step+Vector3.up*vy)*dt);
        if((flags&CollisionFlags.Above)!=0&&vy>0)vy=0;
        travel+=step.magnitude*dt*1.85f;
        bob=Mathf.MoveTowards(bob,grounded?input.magnitude:0,dt*6);
        if(pawn.position.y<-6||Mathf.Abs(pawn.position.x)>68||Mathf.Abs(pawn.position.z)>78)Place(spawn,23,-8);
    }
    void Pose(){
        cam.transform.localPosition=new Vector3(0,cc.height-.12f+.026f*Mathf.Sin(2*travel)*bob,0)+Random.insideUnitSphere*shake;
        knock=Mathf.MoveTowards(knock,0,Time.deltaTime*5);
        cam.transform.localRotation=Quaternion.Euler(pitch-knock*1.48f,0,roll+knock*.52f);
        float pace=new Vector2(cc.velocity.x,cc.velocity.z).magnitude;
        cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,64+Mathf.Clamp(pace-4.5f,0,3)*1.35f+knock*1.5f,1-Mathf.Exp(-Time.deltaTime*10));
        float t=Time.time-swing;
        float hit=t<=.17f?Mathf.SmoothStep(0,1,t/.17f):1-Mathf.SmoothStep(0,1,(t-.17f)/.35f);
        float draw=t<.17f?Mathf.Sin(t/.17f*Mathf.PI):0;
        for(int i=0;i<held.Count;i++)held[i].gameObject.SetActive(i==(tool>=3?tool+1:tool));
        grip.localPosition=new Vector3(.384f+Mathf.Cos(travel)*bob*.025f-hit*.32f,-.436f+.016f*Mathf.Cos(travel*2)*bob+.004f*Mathf.Sin(Time.time*2)+hit*.18f+draw*.10f,.55f+hit*.12f);
        grip.localRotation=Quaternion.Euler(22+hit*40-draw*30,-27+hit*23,-16+hit*24);
        if(tool==1||tool>=3){
            grip.localPosition=new Vector3(.286f+Mathf.Cos(travel)*bob*.018f,-.259f+.008f*Mathf.Sin(2*travel)*bob,.395f);
            float recoil=tool==4?Mathf.Max(0,Time.time-lastSalvo):0;
            float punch=tool==4?Mathf.Clamp01(1-recoil*3.8f):Mathf.Clamp01((delay-Time.time-.39f)*5);
            grip.localRotation=Quaternion.Euler(-3-punch*11,-9,-3);
            if(tool==4)grip.localPosition+=new Vector3(.026f,-.023f,.082f);
        }
        if(tool==2){
            grip.localPosition=new Vector3(.275f+Mathf.Cos(travel)*bob*.018f,-.217f+.012f*Mathf.Cos(travel*2)*bob,.468f);
            grip.localRotation=Quaternion.Euler(16,-17,-7);
        }
        grip.localPosition+=new Vector3(inertia.x,inertia.y,0);
        grip.localRotation*=Quaternion.Euler(-inertia.y*80,-inertia.x*82,-inertia.x*115);
    }
    void Update(){
        if(audit)Measure();
        chips=0;
        if(Input.GetKeyDown(KeyCode.Escape)&&!audit)Pause(!paused);
        if(paused)return;
        if(!audit){
            if(Input.GetKeyDown(KeyCode.R)){ResetMap();return;}
            if(Input.GetKeyDown(KeyCode.H))hidden=!hidden;
            if(Input.GetKeyDown(KeyCode.Alpha1))tool=0;
            if(Input.GetKeyDown(KeyCode.Alpha2))tool=1;
            if(Input.GetKeyDown(KeyCode.Alpha3))tool=2;
            if(Input.GetKeyDown(KeyCode.Alpha4))tool=3;
            if(Input.GetKeyDown(KeyCode.Alpha5))tool=4;
            if(Input.mouseScrollDelta.y!=0)tool=(tool+(Input.mouseScrollDelta.y<0?1:4))%5;
            if(claw&&(tool!=3||!Input.GetMouseButton(0)))Release();
            if(Input.GetMouseButtonDown(0)&&Cursor.lockState!=CursorLockMode.Locked)Lock(true);
            inertia=Vector2.Lerp(inertia,Vector2.ClampMagnitude(new Vector2(-Input.GetAxisRaw("Mouse X"),-Input.GetAxisRaw("Mouse Y"))*.011f,.039f),1-Mathf.Exp(-Time.deltaTime*12));
            roll=Mathf.Lerp(roll,-Input.GetAxisRaw("Horizontal")*.7f,1-Mathf.Exp(-Time.deltaTime*9));
            yaw+=Input.GetAxisRaw("Mouse X")*sensitivity;
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sensitivity,-86,86);
            Walk(new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),Input.GetKeyDown(KeyCode.Space),Input.GetKey(KeyCode.LeftShift),Input.GetKey(KeyCode.LeftControl));
            if((tool==3||tool==4||tool==2)?Input.GetMouseButtonDown(0):Input.GetMouseButton(0))Use();
            if(Input.GetMouseButtonDown(1))Detonate();
            if(Input.GetKeyDown(KeyCode.E))Interact();
            if(Input.GetKeyDown(KeyCode.T))ToggleSpeed();
            if(Input.GetKeyDown(KeyCode.F2))handCamera.enabled=!handCamera.enabled;
            if(Input.GetKeyDown(KeyCode.F3))stats=!stats;
            if(Input.GetKeyDown(KeyCode.Backspace))Place(spawn,23,-8);
        }else Walk(steer,hop,runTest,lowTest);
        Pose();shake=Mathf.MoveTowards(shake,0,Time.deltaTime*.48f);
        if(strike&&Time.time>=swing+.17f){strike=false;Hit();}
        if(pending.Count>0&&Time.time>=fuse){fuse=Time.time+.18f;Blast(pending.Dequeue(),3.9f);}
        brightness=Mathf.MoveTowards(brightness,0,Time.deltaTime*37);
        TickExtra();
        TickTools();Lights();
        Point(0,flash,12,new Color(1,.42f,.1f)*brightness);
        Point(1,new Vector3(-3.35f,2.4f,3.55f),5,new Color(1,.55f,.22f)*(atlas.Get(20,22,32)>>24==5?1.7f:0));
        Point(2,new Vector3(2.3f,2.4f,3.55f),5,new Color(.5f,.8f,1)*(atlas.Get(71,22,32)>>24==5?1.3f:0));
        Shader.SetGlobalVectorArray("_Flares",points);Shader.SetGlobalVectorArray("_Hue",hues);
    }
    void Point(int i,Vector3 p,float reach,Color rgb){
        points[i]=new Vector4(p.x,p.y,p.z,1/(reach*reach));hues[i]=rgb;
    }
    void OnGUI(){
        if(hidden&&!paused)return;

        Overlay();
    }
    partial void Setup();
    partial void ResetExtra();
    partial void TickExtra();
    partial void Burst(Vector3 p,int type,float r);
    partial void Cue(int type,Vector3 p);
    partial void Overlay();
}
