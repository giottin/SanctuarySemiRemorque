"""Bake rendered glyph artwork; no font binary or client text component is shipped."""
from pathlib import Path
import sys
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Build/python-libs'))
from PIL import Image,ImageFont,ImageDraw
font=ImageFont.truetype(__import__('os').environ['SANCTUARY_PLATE_FONT'],44)
image=Image.new('RGBA',(768,768),(255,255,255,0));draw=ImageDraw.Draw(image)
extras={0:'œ',1:'Œ',2:'€',3:'–',4:'—',5:'’',6:'…'}
for i in range(256):
 c=extras.get(i,chr(i))
 if i<32 and i not in extras:continue
 box=draw.textbbox((0,0),c,font=font);x=(i%16)*48+24-(box[2]+box[0])/2;y=(i//16)*48-4
 draw.text((int(x),int(y)),c,font=font,fill=(255,255,255,255))
out=ROOT/'AssetsSource/Plate';out.mkdir(exist_ok=True);image.save(out/'Glyphs.png')
advances=Image.new('RGB',(256,1))
for i in range(256):
 c=extras.get(i,chr(i))
 advances.putpixel((i,0),(max(1,min(255,round(font.getlength(c)/48/1.5*255))),0,0))
advances.save(out/'Advances.png')
props='\n'.join(f'_G{i}("Glyph {i}",Float)=0.125490196' for i in range(200))
uniforms=','.join(f'_G{i}' for i in range(200))
select='\n'.join(f'if(index=={i})return _G{i};' for i in range(200))
shader='''Shader "Sanctuary/Rear Plate" {
Properties { _GlyphAtlas("Glyph artwork",2D)="white"{} _AdvanceAtlas("Glyph advances",2D)="white"{} _PlateLength("Text length",Float)=0
PROPS
}
SubShader {Tags {"Queue"="AlphaTest" "RenderType"="TransparentCutout"} Cull Off
Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
sampler2D _GlyphAtlas,_AdvanceAtlas;float _PlateLength;float UNIFORMS;
float _WorldRadius;float4 _WorldCenter,_CurveAxisMask;
float Glyph(int index){SELECT return 32.0/255;}
struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;float2 slot:TEXCOORD1;};
struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float visible:TEXCOORD1;};
v2f vert(appdata v){v2f o;float count=floor(_PlateLength*200+.5);float columns=max(1,min(14,count));float rows=max(1,ceil(count/columns));float h=min(.22/rows,.65/(columns*.60));float index=v.slot.x;
float row=floor(index/columns),column=fmod(index,columns),width=0,prefix=0,current=0;
for(int j=0;j<14;j++){int slot=(int)(row*columns)+j;if(j>=columns || slot>=count)continue;float c=floor(Glyph(slot)*255+.5);float advance=tex2Dlod(_AdvanceAtlas,float4((c+.5)/256,.5,0,0)).r*1.5;width+=advance;if(j<column)prefix+=advance;if(j==column)current=advance;}
h=min(h,.65/max(1,width));
v.vertex.xy=float2((-width*.5+prefix+current*.5+v.uv.x-.5)*h,((rows-1)*.5-row+v.uv.y-.5)*h);
float4 world=mul(unity_ObjectToWorld,v.vertex);if(_WorldRadius>.01){float3 rel=world.xyz-_WorldCenter.xyz;float distance=length(rel.xz*_CurveAxisMask.xy);float angle=distance/_WorldRadius;float radial=distance>.00001?sin(angle)*rel.y/distance:1;world.xz+=rel.xz*(radial-1)*_CurveAxisMask.xy;world.y=_WorldCenter.y+cos(angle)*rel.y;}
o.pos=mul(UNITY_MATRIX_VP,world);float code=floor(Glyph((int)index)*255+.5);o.uv=(float2(fmod(code,16),15-floor(code/16))+v.uv)/16;o.visible=index<count?1:0;return o;}
fixed4 frag(v2f i):SV_Target {fixed alpha=tex2D(_GlyphAtlas,i.uv).a*i.visible;clip(alpha-.4);return fixed4(.94,.94,.88,1);}
ENDCG } } }
'''
(ROOT/'AssetsSource/Shaders/RearPlate.shader').write_text(shader.replace('PROPS',props).replace('UNIFORMS',uniforms).replace('SELECT',select),encoding='utf-8')
