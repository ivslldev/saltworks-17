Shader "Pier/Mineral" {
Properties { _Base("Base", Color)=(1,1,1,1) _Override("Use solid",Float)=0 }
SubShader {
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass {
  Tags{"LightMode"="ForwardBase"}
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.5
  #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
  #include "UnityCG.cginc"
  #include "Lighting.cginc"
  #include "AutoLight.cginc"
  struct app {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 info:TEXCOORD0;};
  struct vary{float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float4 col:COLOR;float3 world:TEXCOORD1;float2 info:TEXCOORD2;SHADOW_COORDS(3) float3 local:TEXCOORD4;float3 norm:TEXCOORD5;float3 extra:TEXCOORD6;};
  float4 _Base;float _Override;
  float4 _Flares[12];float4 _Hue[12];
  sampler3D _Irradiance;
  float3 _House,_InvHouse;
  float4 _Bulbs[22],_Lumens[22],_BeamStart,_BeamDir,_Beacon;
  float _Dusk,_Gilt;
  vary vert(app v){
   vary o;
   o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
   o.normal=UnityObjectToWorldNormal(v.normal);o.col=lerp(v.color,_Base,_Override);
   o.local=v.vertex.xyz;o.norm=v.normal;
   o.extra=0;
   [loop]for(int j=0;j<22;j++){
      float3 to=_Bulbs[j].xyz-o.world;
      float d2=dot(to,to)+.07;
      float attenuation=saturate(1-d2*_Bulbs[j].w);
      o.extra+=_Lumens[j].rgb*attenuation*attenuation*(.23+.85*saturate(dot(o.normal,to)*rsqrt(d2)))/(1+.35*d2);
   }
   o.info=lerp(v.info,float2(1,.125),_Override);TRANSFER_SHADOW(o);return o;
  }
  float hash(float3 p){
   p=frac(p*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);
  }
  float4 frag(vary i):SV_Target{
   float3 n=normalize(i.normal),eye=normalize(_WorldSpaceCameraPos-i.world);
   int mat=(int)round(i.col.a*255);
   float3 color=i.col.rgb;
   float s=max(.005,i.info.y);
   float3 q=i.local/s-i.norm*.002;
   float3 f=frac(q);
   float3 edges=min(f,1-f)+abs(i.norm);
   float edge=min(min(edges.x,edges.y),edges.z);
   float dist=length(i.world-_WorldSpaceCameraPos);
   float grain=hash(floor(q*5));
   float close=saturate(1-dist/23);
   color*=1+close*.075*(grain-.5);
   color*=1-.055*close*(1-smoothstep(.005,.045,edge));
   if(mat==1&&s>.09){
     float2 tile=float2(abs(i.norm.x)>.7?q.z:q.x,q.y);
     if(abs(i.norm.y)>.7)tile.y=q.z;
     tile.x+=3*floor(tile.y/2)-4;
     float2 block=tile/float2(6,2);
     float2 dt=frac(block);
     float2 seam=min(dt,1-dt)*float2(6,2);
     float joint=min(seam.x,seam.y);
     float mixID=hash(float3(floor(block),3.6));
     float pock=hash(floor(q*9.0));
     float wear=hash(floor(q*2));
     float relief=joint+(.5-grain)*.042+(.5-pock)*.021;
     float grout=(1-smoothstep(.032,.082,relief));
     float lip=(1-smoothstep(.068,.164,relief))*(1-grout);
     float facet=seam.y<seam.x?(dt.y>.5?1:-1):(dt.x>.5?.45:-.45);
     color*=.924+.146*mixID+(.062*wear+.053*pock-.061)*close;
     color*=1+close*lip*facet*.31;
     float3 mortar=lerp(color,float3(.55,.47,.367),.59)*(.80+.18*pock);
     color=lerp(color,mortar,grout*close);
     color*=1-.14*close*saturate((.10-pock)*13)*saturate((.5-wear)*4);
   }
   if(mat==2||mat==6){
     float h=hash(floor(q*float3(.55,7,6)));
     color*=1+close*(h-.5)*.135;
     if(mat==2&&s>.09){
        float across=abs(i.norm.x)>.6?q.z:q.x;
        float along=abs(i.norm.y)>.6?q.z:q.y;
        float grainY=along+sin(1.3*across+along*3.2)*.034+sin(across*.75+along*1.4)*.052;
        color*=1+close*(hash(float3(floor(across*.63),floor(grainY*16),.12))-.5)*.148;
        color*=1-.24*close*(1-smoothstep(.004,.044,min(frac(along*.5),1-frac(along*.5))));
     }
   }
   float3 groundP=i.world.xyz;
   float wet=0;
   if(mat==11||mat>=14&&mat<=18){
    float2 p=groundP.xz;
    float g=hash(floor(groundP*23));
    float weather=hash(floor(groundP*3.5))*.06+hash(floor(groundP*.63))*.045;
    color*=.91+(g-.36)*.146+weather;
    if(mat==11){
      float2 tile=p*float2(.94,1.68);
      tile.x+=floor(tile.y)*.5;
      float2 coord=frac(tile);
      float joint=min(min(coord.x,1-coord.x),min(coord.y,1-coord.y));
      color*=.71+.29*smoothstep(.004,.028,joint);
      color*=.94+.13*hash(float3(floor(tile),.2));
    }
    float pool=sin(p.x*.89+p.y*.25+sin(p.y*3.6)*.45)+sin(p.y*1.47+sin(p.x*2.5)*.27)*.74;
    wet=smoothstep(1.26,1.43,pool+g*.15);
    if(mat==11||mat==16||mat==14)wet*=.34;
    color*=1-.23*wet;
   }
   float3 sun=normalize(_WorldSpaceLightPos0.xyz);
   float shade=SHADOW_ATTENUATION(i);
   float lam=saturate(dot(n,sun));
   float3 ambient=lerp(float3(.33,.29,.28),float3(.525,.635,.77),n.y*.5+.5);
   float3 loc=(i.world+n*.085-_House)*_InvHouse;
   float3 bound=min(loc,1-loc);
   float inside=saturate(min(min(bound.x,bound.y),bound.z)*18);
   if(inside>.001){
     float4 lum=tex3D(_Irradiance,loc);
     float3 indirect=ambient*(.43+.55*lum.y)+float3(.295,.194,.10)*lum.z+float3(.85,.65,.35)*lum.w;
     ambient=lerp(ambient,indirect,inside);
   }
   if(mat==8)ambient+=saturate(dot(-n,sun))*.145*float3(.95,.83,.3);
   float3 direct=lam*shade*_LightColor0.rgb;
   ambient*=lerp(float3(1,1,1),float3(.85,.77,.78),_Gilt);
   ambient=lerp(ambient,ambient*float3(.235,.35,.55),_Dusk);
   float3 light=ambient*i.info.x+direct+i.extra;
   if(_BeamStart.w>0){
      float3 to=i.world-_BeamStart.xyz;
      float sq=dot(to,to)+.0001;
      float fall=dot(to*rsqrt(sq),_BeamDir.xyz);
      float ring=smoothstep(.88,.976,fall)*(.58+.42*smoothstep(.967,.99,fall));
      light+=float3(1,.917,.754)*ring*(2.8/(1+.047*sq))*(.35+.65*saturate(dot(n,eye)));
   }
   if(_Beacon.w>0){
       float3 to=i.world-float3(0,15,41.75);
       float d2=dot(to,to)+.01;
       float cone=smoothstep(.959,.997,dot(to*rsqrt(d2),_Beacon.xyz));
       light+=_Beacon.w*cone*float3(1.3,.93,.42)*(1-saturate(d2*.00016));
   }
   float shine=(mat==3||mat==7)?.37:.036;
   float3 spec=shine*pow(saturate(dot(n,normalize(sun+eye))),22)*shade*_LightColor0.rgb;
   [unroll]for(int k=0;k<12;k++){
     float3 delta=_Flares[k].xyz-i.world;
     float d2=dot(delta,delta)+.025;
     float atten=saturate(1-d2*_Flares[k].w);
     light+=_Hue[k].rgb*(.17+saturate(dot(n,delta*rsqrt(d2))))*atten*atten/(1+.39*d2);
   }
   float3 finalColor=color*light+spec;
   finalColor+=wet*pow(1-saturate(dot(n,eye)),2.7)*float3(.28,.36,.43)*(.28+.72*shade);
   if(mat==3||mat==7)finalColor+=pow(1-saturate(dot(n,eye)),3)*float3(.13,.15,.17);
   if(mat==5)finalColor=color*2.3;
   float haze=1-exp(-max(0,dist-4)*.0089);
   return float4(lerp(finalColor,lerp(lerp(float3(.81,.84,.81),float3(1,.68,.445),_Gilt),float3(.105,.193,.298),_Dusk),haze),1);
  }
  ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
Fallback "Diffuse"
}
