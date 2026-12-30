Shader "Pier/Lens" {
Properties { _MainTex("View",2D)="white"{} }
SubShader{
 Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Light,_Bloom;
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 float4 _MainTex_TexelSize;
 float2 _Proj;
 float4x4 _ToWorld;
 float _Exposure,_Dusk,_Gilt;
 float3 _House,_InvHouse,_SunDir,_Eye;
 sampler3D _Irradiance;
 float2 depthUV(float2 uv){
  #if UNITY_UV_STARTS_AT_TOP
  if(_MainTex_TexelSize.y<0)uv.y=1-uv.y;
  #endif
  return uv;
 }
 float depth(float2 p){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,p));}
 float3 vp(float2 uv){return float3((uv*2-1)*_Proj,1)*depth(uv);}
 float rand(float2 uv){return frac(52.982*frac(dot(uv,float2(.06711056,.00583715))));}
 float scatter(float3 ray,float len,float jitter){
   float3 eye=_Eye;
   float3 lower=_House,upper=_House+1/_InvHouse;
   float3 nearPlane=(lower-eye)/ray,farPlane=(upper-eye)/ray;
   float3 near3=min(nearPlane,farPlane),far3=max(nearPlane,farPlane);
   float start=max(0,max(max(near3.x,near3.y),near3.z));
   float end=min(len,min(min(far3.x,far3.y),far3.z));
   if(start>=end)return 0;
   float stepSize=(end-start)/22;
   float3 travelPos=(eye-_House+ray*(start+stepSize*jitter))*_InvHouse;
   float3 step3=ray*stepSize*_InvHouse;
   float light=0;
   [loop]for(int i=0;i<22;i++){
     float4 field=tex3Dlod(_Irradiance,float4(travelPos,0));
     // Air exposed to open sky has no enclosed, dust-filled beam.
     float enclosure=1-.83*smoothstep(.76,1,field.y);
     light+=max(0,field.x)*.84*enclosure+field.w*.45;
     travelPos+=step3;
   }
   return light*stepSize*(1-.86*_Dusk)*(.083+.14*pow(saturate(dot(ray,_SunDir)),5));
 }
 float4 shadows(v2f_img i):SV_Target{
   float2 uv=depthUV(i.uv);
   float3 p=vp(uv);
   float3 ray=normalize(mul((float3x3)_ToWorld,p));
   float jitter=rand(i.pos.xy);
   float shafts=scatter(ray,length(p),jitter);
   if(p.z>66)return float4(1,shafts,p.z,1);
   float2 d=abs(_MainTex_TexelSize.xy)*1.5;
   float3 l=p-vp(uv-float2(d.x,0)),r=vp(uv+float2(d.x,0))-p;
   float3 t=p-vp(uv-float2(0,d.y)),b=vp(uv+float2(0,d.y))-p;
   float3 n=normalize(cross(abs(t.z)<abs(b.z)?t:b,abs(l.z)<abs(r.z)?l:r));
   float ao=0;
   float2 rad=.56/(_Proj*p.z);
   float angle=6.283185*jitter;
   float2 dir=float2(cos(angle),sin(angle));
   [unroll]for(int k=0;k<14;k++){
     float f=(k+1.0)/14;
     float2 du=dir*(f*f*.62+.017)*min(.23,rad);
     float3 v=vp(uv+du)-p;
     float norm=dot(v,v)+.00004;
     ao+=max(0,dot(n,v)*rsqrt(norm)-.067)*saturate(1-norm);
     dir=mul(float2x2(-.7374,-.6755,.6755,-.7374),dir);
   }
   return float4(max(.39,1-ao*.15),shafts,p.z,1);
 }
 float4 isolate(v2f_img i):SV_Target{
   float3 l=0;
   [unroll]for(int k=0;k<4;k++){
     float2 d=float2((k&1)*2-1,(k/2)*2-1)*_MainTex_TexelSize.xy;
     float3 col=tex2D(_MainTex,i.uv+d).rgb;
     l+=max(0,col-.847)*.25;
   }
   return float4(l,1);
 }
 float4 blur(float2 uv,float2 dir){
   float4 l=tex2D(_MainTex,uv)*.2270;
   l+=(tex2D(_MainTex,uv+dir*1.3846)+tex2D(_MainTex,uv-dir*1.3846))*.3162;
   l+=(tex2D(_MainTex,uv+dir*3.2308)+tex2D(_MainTex,uv-dir*3.2308))*.0703;
   return l;
 }
 float4 blurX(v2f_img i):SV_Target{return blur(i.uv,float2(_MainTex_TexelSize.x*1.94,0));}
 float4 blurY(v2f_img i):SV_Target{return blur(i.uv,float2(0,_MainTex_TexelSize.y*1.94));}
 float4 composite(v2f_img i):SV_Target{
   float2 uv=i.uv;
   float3 base=tex2D(_MainTex,uv).rgb;
   float3 bloom=tex2D(_Bloom,uv).rgb;
   float z=depth(depthUV(uv));
   float2 shade=0;float w=0;
   [unroll]for(int j=-1;j<=1;j++){
    [unroll]for(int k=-1;k<=1;k++){
     float3 v=tex2D(_Light,uv+float2(j,k)*abs(_MainTex_TexelSize.xy)*1.84).xyz;
     float weight=.025+saturate(1-abs(z-v.z)/max(.09,.019*z));
     shade+=v.xy*weight;w+=weight;
    }
   }
   shade/=w;
   float3 lit=base*shade.x+lerp(float3(1,.785,.53),float3(1,.49,.19),_Gilt)*shade.y + bloom*.53;
   float v=dot(uv-.5,uv-.5);
   lit=lit*(1.06-v*.37)*_Exposure;
   // Film toe with a soft highlight shoulder; preserve a little blue in shade.
   lit=lerp(dot(lit,float3(.24,.68,.08)).xxx,lit,1.045);
   lit=lit*1.025+float3(-.014,-.009,.001);
   float3 high=max(0,lit-.69);
   lit=min(.69,lit)+high/(1+2.36*high);
   lit+=.007*(rand(i.pos.xy)-.5);
   return float4(lit,1);
 }
 ENDCG
 Pass{
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert_img
  #pragma fragment shadows
  ENDCG
 }
 Pass{
  CGPROGRAM
  #pragma target 3.0
  #pragma vertex vert_img
  #pragma fragment isolate
  ENDCG
 }
 Pass{
  CGPROGRAM
  #pragma target 3.0
  #pragma vertex vert_img
  #pragma fragment blurX
  ENDCG
 }
 Pass{
  CGPROGRAM
  #pragma target 3.0
  #pragma vertex vert_img
  #pragma fragment blurY
  ENDCG
 }
 Pass{
  CGPROGRAM
  #pragma target 3.0
  #pragma vertex vert_img
  #pragma fragment composite
  ENDCG
 }
}
}
