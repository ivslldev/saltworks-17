using UnityEngine;
using System.Collections.Generic;
public partial class Pier {
    Rigidbody[] recorders=new Rigidbody[2];
    Vector3[] anchors=new Vector3[2];
    bool[] secured=new bool[2];
    Vector3 terminal=new Vector3(0,1.15f,38.65f);
    int recovered,near=-1;
    float started,wonTime,toastEnd;
    string toast="";
    bool powered;
    bool fuelLost,viaductLost,roofLost;
    bool stats,slow;
    float frames,fps,lastStats;
    void PutRecorder(Volume item,int i){
        var box=item.gameObject.AddComponent<BoxCollider>();
        box.size=new Vector3(item.nx,item.ny,item.nz)*item.s;box.center=box.size*.5f;
        item.gameObject.layer=13;
        var rb=item.gameObject.AddComponent<Rigidbody>();
        rb.mass=11;rb.linearDamping=.84f;rb.angularDamping=1.34f;
        rb.interpolation=RigidbodyInterpolation.Interpolate;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        recorders[i]=rb;anchors[i]=rb.position;
    }
    void Stick(RaycastHit hit){
        if(charges.Count>=28){Note("Лимит зарядов   /   ПКМ — подрыв");return;}
        Transform fix=Child("Primer",hit.collider.attachedRigidbody?hit.collider.transform:map);
        fix.SetPositionAndRotation(hit.point,Quaternion.LookRotation(hit.normal));
        var model=held[3];
        var puck=Volume.Make("@Mine",model.transform.localPosition,Quaternion.identity,fix,model.s,model.nx,model.ny,model.nz,model.data,0);
        foreach(Transform part in puck.transform)part.gameObject.layer=14;
        charges.Add(fix);
    }
    void Note(string message,float duration=2.65f){toast=message;toastEnd=Time.unscaledTime+duration;}
    void Pause(bool on){
        paused=on;Lock(!paused);Time.timeScale=on?0:slow?.28f:1;AudioListener.pause=on;
    }
    void ToggleSpeed(){
        slow=!slow;Time.timeScale=slow?.28f:1;Time.fixedDeltaTime=.02f*Time.timeScale;
    }
    partial void ResetGoal(){
        secured[0]=secured[1]=false;powered=false;near=-1;recovered=0;toastEnd=-10;
        started=Time.time;wonTime=0;fuelLost=viaductLost=roofLost=false;
        if(slow)ToggleSpeed();
        Physics.IgnoreLayerCollision(10,13);Physics.IgnoreLayerCollision(9,13);
    }
    void Interact(){
        if(near<0||powered)return;
        if(near==2){
            powered=true;wonTime=Time.time-started;Play(9,terminal,.8f,1.22f);
            FlashBeacon();near=-1;
            Debug.Log("SIGNAL ONLINE "+wonTime);
            return;
        }
        int i=near;
        if(secured[i])return;
        secured[i]=true;recorders[i].gameObject.SetActive(false);recovered++;
        Play(9,cam.transform.position,.88f);
        Note(recovered==2?"ОБА САМОПИСЦА У ВАС    /    К МАЯКУ":(i==0?"ПОРТ":"БАР")+"    /    САМОПИСЕЦ ПОЛУЧЕН");
        Debug.Log("RECOVER "+i);
        near=-1;
    }
    void FlashBeacon(){
        for(int j=0;j<70;j++)Spark(terminal+Vector3.up,Random.insideUnitSphere*6+Vector3.up*3);
    }
    partial void TickGoal(){
        charges.RemoveAll(o=>!o);
        float best=2.64f;
        near=-1;
        for(int j=0;j<2;j++){
            var item=recorders[j];
            if(secured[j]){Point(3+j,Vector3.zero,1,Color.black);continue;}
            Vector3 p=item.worldCenterOfMass;
            if(p.y<-1.79f)item.AddForce(Vector3.up*22,ForceMode.Acceleration);
            if(p.y<-4||Mathf.Abs(p.x)>35||p.z< -30||p.z>58){
                item.position=anchors[j]+Vector3.up*1.4f;item.linearVelocity=Vector3.zero;
            }
            Point(3+j,p+Vector3.up*.25f,2.25f,new Color(.33f,1,.71f)*(.88f+.22f*Mathf.Sin(Time.time*4)));
            float d=Vector3.Distance(cam.transform.position,p);
            if(d<best&&(d<1.45f||!Physics.Linecast(cam.transform.position,p,1))){
                best=d;near=j;
            }
        }
        if(!powered&&recovered==2&&(terminal-pawn.position).magnitude<3.43f)near=2;
        if(powered){
            float pulse=Mathf.Pow(Mathf.Max(0,Mathf.Cos(Time.time*2.35f)),6);
            Point(10,new Vector3(0,14.78f,40),24,new Color(1,.71f,.22f)*(1+38*pulse));
            if(Random.value<Time.deltaTime*.63f)Spark(terminal,Random.insideUnitSphere*2+Vector3.up*4);
        }else Point(10,terminal,5,new Color(.34f,.83f,1));
        frames++;
        float elapsed=Time.unscaledTime-lastStats;
        if(elapsed>.35f){fps=frames/elapsed;frames=0;lastStats=Time.unscaledTime;}
        if(audit)return;
        if(Input.GetKeyDown(KeyCode.F5)){
            string shots=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,Application.isEditor?"../Shots":"../../Shots"));
            System.IO.Directory.CreateDirectory(shots);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(shots,"Pier-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));
        }
    }
}
