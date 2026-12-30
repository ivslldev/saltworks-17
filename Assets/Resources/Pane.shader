Shader "Pier/Pane" {
SubShader {
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
  ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct vary {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;};
  vary vert(appdata_base v){vary o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);return o;}
  float4 frag(vary i):SV_Target{
   float3 view=normalize(i.world-_WorldSpaceCameraPos),r=reflect(view,i.n);
   float f=pow(1-saturate(-dot(view,i.n)),3);
   return float4(lerp(float3(.12,.29,.3),float3(.74,.92,1),smoothstep(-.1,.25,r.y)),.23+f*.6);
  }
  ENDCG
 }
}
}
