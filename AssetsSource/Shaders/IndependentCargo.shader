// Standard surface lighting with Eco world curvature and three independent paint areas.
Shader "Sanctuary/Independent Cargo"
{
 Properties {
  _MainTex("Albedo",2D)="white"{}
  _PaintMask("RGB paint areas",2D)="black"{}
  _UseVertexPaintMask("Native rig vertex paint areas",Float)=0
  _PaintCombinedTexture("Native paint compositor",2D)="white"{}
  _Cargo1R("Container Area 1 R",Float)=0.160784314
  _Cargo1G("Container Area 1 G",Float)=0.360784314
  _Cargo1B("Container Area 1 B",Float)=0.458823529
  _Cargo2R("Container Area 2 R",Float)=0.101960784
  _Cargo2G("Container Area 2 G",Float)=0.141176471
  _Cargo2B("Container Area 2 B",Float)=0.168627451
  _Cargo3R("Container Area 3 R",Float)=0.290196078
  _Cargo3G("Container Area 3 G",Float)=0.329411765
  _Cargo3B("Container Area 3 B",Float)=0.360784314
  _Color("Base color",Color)=(1,1,1,1)
  _UnusedCargoRed("Area 1 - deck",Color)=(1,1,1,1)
  _UnusedCargoGreen("Area 2 - cab",Color)=(1,1,1,1)
  _UnusedCargoBlue("Area 3 - trim",Color)=(1,1,1,1)
  _Metallic("Metallic",Range(0,1))=0
  _Glossiness("Smoothness",Range(0,1))=0.15
  [Normal] _BumpMap("Normal",2D)="bump"{}
  _BumpScale("Normal strength",Float)=1
  _EmissionMap("Headlight emission",2D)="white"{}
  _EmissionColor("Emission color",Color)=(0,0,0,0)
 }
 SubShader {
  Tags { "RenderType"="Opaque" }
  LOD 200
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows vertex:bend addshadow
  #pragma target 3.0
  #include "UnityCG.cginc"
  #include "UnityStandardUtils.cginc"
  sampler2D _MainTex,_PaintMask,_PaintCombinedTexture,_BumpMap,_EmissionMap;
  fixed4 _Color,_UnusedCargoRed,_UnusedCargoGreen,_UnusedCargoBlue,_EmissionColor;
  float4 _PaintCombinedTexture_TexelSize;
  float _Cargo1R,_Cargo1G,_Cargo1B,_Cargo2R,_Cargo2G,_Cargo2B,_Cargo3R,_Cargo3G,_Cargo3B;
  half _Metallic,_Glossiness,_PaintedAmount,_BumpScale,_UseVertexPaintMask;
  float _WorldRadius; float4 _WorldCenter,_CurveAxisMask;
  struct Input { float2 uv_MainTex; fixed4 color:COLOR; };
  void bend(inout appdata_full vertex) {
   if(_WorldRadius<=0.01)return;
   float4 world=mul(unity_ObjectToWorld,vertex.vertex);
   float3 relative=world.xyz-_WorldCenter.xyz;
   float2 mask=_CurveAxisMask.xy;
   float distance=length(relative.xz*mask);
   float angle=distance/_WorldRadius;
   float radial=distance>0.00001 ? sin(angle)*relative.y/distance : 1;
   world.xz+=relative.xz*(radial-1)*mask;
   world.y=_WorldCenter.y+cos(angle)*relative.y;
   vertex.vertex=mul(unity_WorldToObject,world);
  }
  void surf(Input input,inout SurfaceOutputStandard output) {
   fixed3 base=tex2D(_MainTex,input.uv_MainTex).rgb*_Color.rgb;
   fixed3 areas=saturate(lerp(tex2D(_PaintMask,input.uv_MainTex).rgb,input.color.rgb,_UseVertexPaintMask));
   half painted=saturate(areas.r+areas.g+areas.b);
   fixed3 tint=areas.r*fixed3(_Cargo1R,_Cargo1G,_Cargo1B)+areas.g*fixed3(_Cargo2R,_Cargo2G,_Cargo2B)+areas.b*fixed3(_Cargo3R,_Cargo3G,_Cargo3B);
   output.Albedo=lerp(base,tint,painted);
   output.Emission=tex2D(_EmissionMap,input.uv_MainTex).rgb*_EmissionColor.rgb;
   output.Normal=UnpackScaleNormal(tex2D(_BumpMap,input.uv_MainTex),_BumpScale);
   output.Metallic=_Metallic;output.Smoothness=_Glossiness;output.Alpha=1;
  }
  ENDCG
 }
 Fallback "Diffuse"
}
