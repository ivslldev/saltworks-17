Shader "Pier/Clouds" {
SubShader {
 Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.5
  #include "UnityCG.cginc"
  float3 _SunDir;
  float _Dusk,_Gilt;
  struct v2f{float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
  v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.ray=v.vertex.xyz;return o;}
  float hash(float2 p){
    float3 p3=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
    p3+=dot(p3,p3.yzx+33.33);
    return frac((p3.x+p3.y)*p3.z);
  }
  float noise(float2 p){
    float2 f=frac(p);f=f*f*(3-2*f);
    float2 a=floor(p);
    return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),
                lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
  }
  float cloud(float2 p){
    float a=.55*noise(p);p=mul(float2x2(1.73,-1.3,1.3,1.73),p);
    a+=.24*noise(p);p=mul(float2x2(1.68,1.2,-1.2,1.68),p);
    a+=.13*noise(p);a+=.064*noise(p*2.1)+.035*noise(p*4.9);return a;
  }
  float4 frag(v2f i):SV_Target{
    float3 d=normalize(i.ray);
    float sun=saturate(dot(_SunDir,d)),h=saturate(d.y);
    float3 horizon=lerp(float3(1,.877,.687),float3(1.2,.94,.62),sun);
    float3 zenith=float3(.165,.394,.635);
    float3 sky=lerp(horizon,lerp(float3(.54,.75,.84),zenith,smoothstep(.12,.93,h)),smoothstep(0,.31,h));
    float2 cloudUV=d.xz/max(.045,h+.075)*1.21+float2(.0028*_Time.y,.11);
    float density=cloud(cloudUV*float2(.92,1.41));
    float mask=smoothstep(.46,.7,density)*smoothstep(.02,.16,h);
    float rim=smoothstep(.63,.42,density);
    sky=lerp(sky,lerp(float3(.72,.769,.794),float3(1.04,.99,.89),saturate(.38+rim*.52+sun*.18-h*.23)),mask*.90);
    sky=lerp(sky,lerp(float3(1.125,.63,.31),float3(.225,.312,.48),smoothstep(.02,.74,h))+mask*float3(.23,.154,.108),_Gilt*.86);
    float star=step(.9975,hash(floor(d.xz/(max(.02,h)+.37)*467)))*smoothstep(.22,.70,h);
    float3 night=lerp(float3(.38,.29,.326),float3(.041,.091,.20),smoothstep(0,.56,h))+mask*float3(.032,.031,.05)+star*.6;
    sky=lerp(sky,night,_Dusk);
    sky+=lerp(float3(1,.74,.44),float3(.32,.48,.78),_Dusk)*(.26*pow(sun,10)+.44*pow(sun,90)+.9*pow(sun,800)+5*smoothstep(.99966,.99982,sun));
    // Three receding headlands with a granular evergreen tree line.
    float2 p=normalize(d.xz+1e-5);
    if(d.y<.22){
        [unroll]for(int l=0;l<3;l++){
            float2 u=p*(2.6+l*1.1)+l*17;
            float hill=(.02+cloud(u)*.145+.055*noise(u*3))*(1-l*.26);
            float seg=atan2(p.x,p.y)*215;
            float fir=max(0,1-abs(frac(seg)-.5)*2)*(.003+.014*hash(float2(l,floor(seg))));
            hill+=fir*(.24+.26*l)-.04+noise(u*16)*.017;
            float3 ridge=lerp(float3(.72,.754,.737),float3(.33,.465,.47),l*.48)+sun*.11;
            ridge+=.05*noise(u*40)-.04*smoothstep(hill-.03,hill,d.y);
            ridge=lerp(ridge,ridge*float3(1.09,.808,.65),_Gilt);
            ridge=lerp(ridge,ridge*float3(.25,.328,.472),_Dusk);
            sky=lerp(sky,ridge,1-smoothstep(hill-.001,hill+.001,d.y));
        }
    }
    return float4(sky,1);
  }
  ENDCG
 }
}
}
