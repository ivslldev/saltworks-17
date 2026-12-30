using System.Collections.Generic;
using UnityEngine;

public partial class Pier{
    struct Contact{public Volume target;public Vector3 p,dir;public float radius;}
    readonly Queue<Contact> collisions=new Queue<Contact>();
    readonly Queue<Contact> breaks=new Queue<Contact>();
    Volume claw;
    public void ShearingImpact(Volume part,Vector3 pos){
        if(breaks.Count<10)breaks.Enqueue(new Contact{target=part,p=pos});
    }
    float lastSalvo=-8;
    Material lineMat;
    LineRenderer cable;
    Transform lineRoot;
    bool ThrowReady=>claw!=null&&claw.body!=null;
    void ResetTools(){
        collisions.Clear();breaks.Clear();claw=null;lastSalvo=-8;
        if(!lineMat)lineMat=new Material(Resources.Load<Shader>("Line"));
        if(!cable){
            lineRoot=Child("Magnet",transform);
            cable=lineRoot.gameObject.AddComponent<LineRenderer>();
            cable.sharedMaterial=lineMat;cable.widthMultiplier=.033f;cable.numCornerVertices=2;
            cable.positionCount=10;cable.useWorldSpace=true;cable.startColor=new Color(.11f,.82f,1,.98f);cable.endColor=cable.startColor;
        }
        cable.enabled=false;
    }
    void Grab(){
        if(!Aim(10,out var h))return;
        var v=h.collider.GetComponentInParent<Volume>();
        if(!v||v.core)return;
        claw=v.Extract(h.point,cam.transform.forward);
        if(!ThrowReady)return;
        if(claw.body.mass>1200){Note("Глыба слишком тяжёлая. Разбейте её на части.");claw=null;return;}
        Play(7,h.point,.55f,.74f);claw.body.WakeUp();
        claw.body.useGravity=false;claw.body.angularDamping=5;
        delay=Time.time+.17f;
        Debug.Log("LIFT "+claw.body.mass);
    }
    void Release(){
        if(ThrowReady){claw.body.useGravity=true;claw.body.angularDamping=.19f;}
        claw=null;cable.enabled=false;
    }
    void Throw(){
        if(!ThrowReady)return;
        var rb=claw.body;claw.bolted=true;
        rb.linearVelocity=cam.transform.forward*26+Vector3.up*1.7f;
        rb.angularVelocity=Random.insideUnitSphere*5;
        Play(8,cam.transform.position,.57f,.92f);
        shake=.025f;Release();delay=Time.time+.3f;
    }
    void FixedUpdate(){
        if(!ThrowReady)return;
        var rb=claw.body;
        var desired=cam.transform.position+cam.transform.forward*2.94f;
        var delta=desired-rb.worldCenterOfMass;
        if(delta.sqrMagnitude>170){Release();return;}
        var pull=Vector3.ClampMagnitude(delta*95-rb.linearVelocity*16,145);
        rb.AddForce(pull,ForceMode.Acceleration);
        if(rb.linearVelocity.sqrMagnitude>225)rb.linearVelocity=rb.linearVelocity.normalized*15;
    }
    public void Impact(Volume from,Collision c,bool thrown){
        if(collisions.Count>6||!from||from==claw)return;
        var p=c.GetContact(0);
        Volume other=c.collider.GetComponentInParent<Volume>();
        if(!other||other==from||other.core||other.prop)return;
        float kg=from.body.mass;
        if(!thrown&&(kg<100||c.relativeVelocity.magnitude<7.1f))return;
        var r=thrown?Mathf.Min(1.65f,.72f+Mathf.Sqrt(kg)*.065f):Mathf.Min(.89f,Mathf.Sqrt(kg)*.023f);
        collisions.Enqueue(new Contact{target=other,p=p.point,dir=-p.normal,radius=r});
    }
    void Salvo(RaycastHit hit){
        if(pending.Count>0)return;
        Play(8,cam.transform.position,.9f,.6f);
        var p=hit.point;
        var dir=cam.transform.forward;dir.y=0;dir.Normalize();
        var side=Vector3.Cross(Vector3.up,dir);
        pending.Enqueue(p);
        // Progress across the facade first, then tear through the building in depth.
        for(int r=0;r<3;r++){
            for(int j=0;j<3;j++){
                int x=(r%2==1?1-j:j-1);if(x==0&&r==0)continue;
                Vector3 target=p+dir*(r*3.75f)+side*x*4.8f+Vector3.up*(r==0?.45f:r==1?1.5f:.8f);
                pending.Enqueue(target);
            }
        }
        delay=Time.time+2.6f;lastSalvo=Time.time;fuse=Time.time+.18f;
    }
    void TickTools(){
        if(collisions.Count>0){
            var c=collisions.Dequeue();
            if(c.target&&c.target.gameObject.activeInHierarchy){
                int material=c.target.Dig(c.p,c.radius,c.dir*3.2f,false);
                if(material>0){Cloud(c.p,c.radius,false);Play(1,c.p,.62f,.7f);}
            }
        }
        if(breaks.Count>0&&pending.Count==0){
            var stress=breaks.Dequeue();
            if(stress.target&&stress.target!=claw)stress.target.Crack(stress.p);
        }
        if(ThrowReady){
            Vector3 start=grip.TransformPoint(0,.02f,.35f),end=claw.body.worldCenterOfMass;
            cable.enabled=true;
            for(int j=0;j<10;j++){
                float f=j/9f;
                cable.SetPosition(j,Vector3.Lerp(start,end,f)+Vector3.down*(Mathf.Sin(f*Mathf.PI)*.127f));
            }
            Point(11,end+Vector3.up*.9f,3,new Color(.22f,.71f,1)*1.9f);
        }else{
            cable.enabled=false;
            Point(11,Vector3.zero,1,Color.black);
        }
    }
}
