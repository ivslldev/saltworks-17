Shader "Pier/Cinder" {
SubShader{
 Tags{"Queue"="Transparent+30" "IgnoreProjector"="True" "RenderType"="Transparent"}
 Pass {
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.5
  #include "UnityCG.cginc"
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  sampler3D _Irradiance;
  float3 _House, _InvHouse;
  float _Dusk;
  struct a2v{float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float4 data:TEXCOORD1;};
  struct v2f{float4 pos:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float4 data:TEXCOORD1;float4 screen:TEXCOORD2;};
  float hash(float2 p){
    float3 v=frac(p.xyx*.1031);v+=dot(v,v.yzx+33.33);return frac((v.x+v.y)*v.z);
  }
  float noise(float2 p){
    float2 f=frac(p);f=f*f*(3-2*f);p=floor(p);
    return lerp(lerp(hash(p),hash(p+float2(1,0)),f.x),lerp(hash(p+float2(0,1)),hash(p+1),f.x),f.y);
  }
  v2f vert(a2v v){
    v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.data=v.data;
    o.screen=ComputeScreenPos(o.pos);o.screen.z=-UnityObjectToViewPos(v.vertex).z;o.color=v.color;
    if(v.data.y==5){
      float3 coord=(v.vertex.xyz-_House)*_InvHouse;
      float4 field=tex3Dlod(_Irradiance,float4(coord,0));
      o.color.a*=saturate(field.x*.98+field.w*.3)*(1-.82*_Dusk)*(1-.78*field.y);
    }
    return o;
  }
  float4 frag(v2f i):SV_Target{
    float2 uv=i.uv;float age=i.data.x;float kind=i.data.y;
    float4 col=i.color;
    float dist=dot(uv,uv);
    if(kind==5){
        col.a*=saturate(1-dist)*saturate(.9*i.screen.z-.26)*saturate(2-i.screen.z*.18);
        return col;
    }
    if(kind==2){
        col.rgb*=4;
        col.a*=1-smoothstep(.23,1,dist);
        return col;
    }
    if(kind==4){
        col.rgb*=3.2;
        col.a*=pow(saturate(1-dist),4);
        return col;
    }
    float2 q=uv*2.2+i.data.z+age*float2(.3,-1.4);
    float f=noise(q)*.52+noise(q*2.64)*.26+noise(q*5.7)*.14+noise(q*13.9)*.08;
    float shape=saturate((.63+f*.92-dist-(1-f)*.38)*1.65);
    float eye=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.screen)));
    float soft=saturate((eye-i.screen.z)*1.55)*saturate(i.screen.z-.1);
    if(kind==1){
       float2 tongue=uv;
       tongue.x+=(f-.5)*(.45+.41*uv.y);
       tongue.x*=1.22+.49*uv.y;
       float taper=dot(tongue,tongue);
       shape*=smoothstep(.0,.35,.39+1.17*f-taper);
       float heat=saturate(1.05-age*1.23+f*.75-taper*.92-uv.y*.33);
       float3 flame=lerp(float3(.38,.064,.018),float3(1.98,.37,.035),smoothstep(.18,.62,heat));
       col.rgb=lerp(flame,float3(3.1,1.64,.32),smoothstep(.69,1,heat));
       col.a*=shape*smoothstep(.05,.44,heat)*soft;
    }else{
       col.rgb*=.53+.52*f+.24*uv.y;
       col.a*=shape*soft*(.44+f);
    }
    return col;
  }
  ENDCG
 }
}
}
