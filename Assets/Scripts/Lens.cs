using UnityEngine;
[RequireComponent(typeof(Camera))]
public class Lens:MonoBehaviour{
    Material film;
    Camera view;
    public float exposure=1;
    void Awake(){
        view=GetComponent<Camera>();
        view.depthTextureMode=DepthTextureMode.Depth;
        film=new Material(Resources.Load<Shader>("Lens"));
    }
    void OnRenderImage(RenderTexture source,RenderTexture dest){
        float f=Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f);
        film.SetVector("_Proj",new Vector4(f*view.aspect,f,0,0));
        film.SetVector("_Eye",view.transform.position);
        film.SetMatrix("_ToWorld",view.transform.localToWorldMatrix);
        film.SetFloat("_Exposure",exposure);
        int w=source.width/2,h=source.height/2;
        var ao=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGBHalf);
        var low=RenderTexture.GetTemporary(w/2,h/2,0,RenderTextureFormat.ARGBHalf);
        var blur=RenderTexture.GetTemporary(w/2,h/2,0,RenderTextureFormat.ARGBHalf);
        ao.filterMode=low.filterMode=blur.filterMode=FilterMode.Bilinear;
        Graphics.Blit(source,ao,film,0);
        Graphics.Blit(source,low,film,1);
        Graphics.Blit(low,blur,film,2);
        Graphics.Blit(blur,low,film,3);
        film.SetTexture("_Light",ao);film.SetTexture("_Bloom",low);
        Graphics.Blit(source,dest,film,4);
        RenderTexture.ReleaseTemporary(ao);RenderTexture.ReleaseTemporary(low);RenderTexture.ReleaseTemporary(blur);
    }
}
