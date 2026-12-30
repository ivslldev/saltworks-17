Shader "Pier/Tide" {
SubShader {
 Tags{"Queue"="Geometry+30" "RenderType"="Opaque"}
 Pass{
  Cull Off
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  float3 _SunDir;
  float _Dusk,_Gilt;
  sampler2D _Reflection;
  float4x4 _Mirror;
  struct v2f {float4 pos:SV_POSITION;float3 wp:TEXCOORD0;};
  v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
  float hash(float2 q){
    float3 p=frac(q.xyx*.1031);
    p+=dot(p,p.yxz+33.33);return frac((p.x+p.z)*p.y);
  }
  float noise(float2 p){
    float2 f=frac(p);f=f*f*(3-2*f);
    float2 a=floor(p);
    return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),
                lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
  }
  float4 frag(v2f i):SV_Target{
    float3 e=normalize(_WorldSpaceCameraPos-i.wp);float dist=distance(i.wp,_WorldSpaceCameraPos);
    float2 p=i.wp.xz;
    float t=_Time.y;
    float2 flow=float2(noise(p*float2(1.4,3.6)+float2(t*.37,.2*t)),noise(p*float2(3.3,5.1)-t*.51))-.5;
    float2 ripple=float2(noise(p*float2(4.3,9.5)+float2(.17*t,t)),noise(p*float2(1.2,12)-t))-.5;
    float2 slope=.13*flow+.055*ripple*saturate(1-dist/45)+.036*float2(sin(t*1.36+p.y*4+p.x*1.7),cos(t*.9+1.1*p.x+3*p.y));
    float3 n=normalize(float3(slope.x,1,slope.y));
    float3 r=reflect(-e,n);
    float4 mirror=mul(_Mirror,float4(i.wp,1));
    float2 uv=mirror.xy/mirror.w*.5+.5;
    float2 warped=uv+slope*.22;
    float3 reflected=tex2D(_Reflection,warped).rgb;
    float2 nearEdge=min(warped,1-warped);
    float sky=saturate(smoothstep(.001,.07,min(nearEdge.x,nearEdge.y))*step(0,mirror.w)*1.04);
    reflected=lerp(float3(.60,.74,.78),reflected,sky);
    float sun=pow(max(0,dot(r,_SunDir)),760);
    float fres=.21+.77*pow(1-saturate(dot(n,e)),3);
    float3 sea=lerp(float3(.046,.24,.25),float3(.148,.46,.448),noise(p*.254));
    sea*=1-.70*_Dusk-.22*_Gilt;
    float3 color=lerp(sea,reflected,fres)+sun*float3(4.7,3,1.44);
    float edge=min(max(abs(p.x)-26,abs(p.y+3.5)-20.5),max(abs(p.x)-15,abs(p.y-44)-12));
    float foam=1-smoothstep(.0,.57,.05+edge+.31*sin(6*p.x+t*2.9+p.y)+.6*ripple.y);
    color=lerp(color,float3(.85,.89,.75),foam*saturate(ripple.x*1.6+.34));
    return float4(lerp(color,float3(.66,.77,.76)*(1-.72*_Dusk),smoothstep(50,230,dist)),1);
  }
  ENDCG
 }
}
}
