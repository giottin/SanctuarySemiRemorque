// Standard surface lighting with Eco world curvature and three independent paint areas.
Shader "Curved/Standard 4 Channel Colored"
{
 Properties {
  _MainTex("Albedo",2D)="white"{}
  _PaintMask("RGB paint areas",2D)="black"{}
  _UseVertexPaintMask("Native rig vertex paint areas",Float)=0
  _PaintCombinedTexture("Native paint compositor",2D)="white"{}
  _PaintedAmount("Paint blend",Range(0,1))=0
  _Color("Base color",Color)=(1,1,1,1)
  _ChannelRedColor("Area 1 - deck",Color)=(1,1,1,1)
  _ChannelGreenColor("Area 2 - cab",Color)=(1,1,1,1)
  _ChannelBlueColor("Area 3 - trim",Color)=(1,1,1,1)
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
  fixed4 _Color,_ChannelRedColor,_ChannelGreenColor,_ChannelBlueColor,_EmissionColor;
  float4 _PaintCombinedTexture_TexelSize;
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
   fixed3 tint=areas.r*_ChannelRedColor.rgb+areas.g*_ChannelGreenColor.rgb+areas.b*_ChannelBlueColor.rgb;
   // Native combined texture replaces solid tint when Eco has provided its paint atlas.
   if(_PaintedAmount>0.001 && _PaintCombinedTexture_TexelSize.z>2)
    tint=tex2D(_PaintCombinedTexture,input.uv_MainTex).rgb;
   output.Albedo=lerp(base,tint,painted);
   output.Emission=tex2D(_EmissionMap,input.uv_MainTex).rgb*_EmissionColor.rgb;
   output.Normal=UnpackScaleNormal(tex2D(_BumpMap,input.uv_MainTex),_BumpScale);
   output.Metallic=_Metallic;output.Smoothness=_Glossiness;output.Alpha=1;
  }
  ENDCG
 }
 Fallback "Diffuse"
}
