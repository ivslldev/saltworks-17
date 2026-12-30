Shader "Pier/Line" {
 SubShader {
  Tags{"Queue"="Transparent+41"}
  Pass{
   Blend SrcAlpha One ZWrite Off Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct v {float4 vertex:POSITION;float4 col:COLOR;float2 uv:TEXCOORD0;};
   struct f {float4 pos:SV_POSITION;float4 col:COLOR;float2 uv:TEXCOORD0;};
   f vert(v i){f o;o.pos=UnityObjectToClipPos(i.vertex);o.col=i.col;o.uv=i.uv;return o;}
   float4 frag(f i):SV_Target{
    float a=pow(1-abs(2*i.uv.y-1),2);
    return float4(i.col.rgb*2.3,i.col.a*a);
   }
   ENDCG
  }
 }
}
