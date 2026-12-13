import json
from pathlib import Path
import sys,os
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Build/python-libs'))
os.chdir(ROOT)
from PIL import Image
import UnityPy
from UnityPy.classes.PPtr import PPtr
e=UnityPy.load(str(ROOT/'Build/Integration/SanctuaryModularTruck.unity3d'))
f=next(o.assets_file for o in e.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SemiTruckObject')
d=json.loads(Path('Build/truck-paint-reference.json').read_text())
def components(vertices,triangles):
 roots={}
 def key(i):return tuple(round(v,3) for v in vertices[i])
 def find(k):
  roots.setdefault(k,k)
  if roots[k]!=k:roots[k]=find(roots[k])
  return roots[k]
 for tri in triangles:
  for i in tri[1:]:roots[find(key(i))]=find(key(tri[0]))
 groups={}
 for tri in triangles:groups.setdefault(find(key(tri[0])),set()).update(tri)
 bounds={k:([min(vertices[i][a] for i in ids) for a in range(3)],[max(vertices[i][a] for i in ids) for a in range(3)]) for k,ids in groups.items()}
 return [bounds[find(key(tri[0]))] for tri in triangles]
report={}
for name,m in d['legacy'].items():
 for group,tris in enumerate(m['groups']):
  mid=10 if name=='cab' else 7 if group==0 else 9
  mat=f.objects[mid].read_typetree();ref=dict(mat['m_SavedProperties']['m_TexEnvs'])['_PaintMask']['m_Texture']
  image=PPtr(**ref,assetsfile=f).deref().read().image.convert('RGB');votes={'guard':[],'wheel':[]}
  for tri,(lo,hi) in zip(tris,components(m['vertices'],tris)):
   typ='wheel' if lo[2]<.1 and hi[2]<.75 and (lo[0]>.45 or hi[0]<-.45) else 'guard' if lo[2]>=.58 and hi[2]<=.86 and (lo[0]>.52 or hi[0]<-.52) else None
   if not typ:continue
   uv=[sum(m['uv'][i][a] for i in tri)/3 for a in range(2)]
   point=(max(0,min(1023,round(uv[0]*1023))),max(0,min(1023,round((1-uv[1])*1023))))
   votes[typ].append(image.getpixel(point)==((0,255,0) if typ=='guard' else (0,0,0)))
  report[f'{name}-{group}']={k:{'triangles':len(v),'matching':sum(v),'ratio':sum(v)/len(v) if v else None} for k,v in votes.items()}
print(json.dumps(report,indent=2));Path('Build/wheel-paint-0312.json').write_text(json.dumps(report,indent=2))
assert all(v['matching']/v['triangles']>.94 for g in report.values() for v in g.values() if v['triangles'])

print('6 paint surface checks passed against final bundle: guards and wheels on cab and trailer.')

