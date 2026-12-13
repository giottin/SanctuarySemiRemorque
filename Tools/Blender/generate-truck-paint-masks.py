"""Project vanilla 3D surface roles into the semi's existing UV atlas. No mesh edits."""
import sys,json,math
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree
ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/'Build/python-libs'))
from PIL import Image,ImageFilter
data=json.loads((ROOT/'Build/truck-paint-reference.json').read_text(encoding='utf-8'))
native=data['native'];tree=BVHTree.FromPolygons(native['vertices'],native['triangles'],all_triangles=True)
roles=[]
for tri in native['triangles']:
 colors=[native['colors'][i][:3] for i in tri]
 scores=[sum(c[a] for c in colors) for a in range(3)]
 white=all(min(c)>240 for c in colors)
 roles.append(2 if white or scores[0]>scores[2] else 3 if scores[2]>100 else 0)
SIZE=1024;NONE=(0,0,0,255);COLORS={0:NONE,1:(255,0,0,255),2:(0,255,0,255),3:(0,0,255,255)}
out=ROOT/'AssetsSource/TruckPaint';out.mkdir(parents=True,exist_ok=True)
def components(vertices,triangles):
 roots={}
 def key(i):return tuple(round(v,3) for v in vertices[i])
 def find(k):
  roots.setdefault(k,k)
  if roots[k]!=k:roots[k]=find(roots[k])
  return roots[k]
 for tri in triangles:
  for i in tri[1:]:roots[find(key(i))]=find(key(tri[0]))
 ids={}
 for tri in triangles:ids.setdefault(find(key(tri[0])),set()).update(tri)
 bounds={k:([min(vertices[i][a] for i in indices) for a in range(3)],[max(vertices[i][a] for i in indices) for a in range(3)]) for k,indices in ids.items()}
 return [bounds[find(key(tri[0]))] for tri in triangles]
report={}
for name,legacy in data['legacy'].items():
 vertices=legacy['vertices'];uv=legacy['uv']
 for group,triangles in enumerate(legacy['groups']):
  image=Image.new('RGBA',(SIZE,SIZE),NONE);pixels=image.load();priority=bytearray(SIZE*SIZE)
  band=Image.new('L',(SIZE,SIZE));bandpixels=band.load()
  for tri,(lo,hi) in zip(triangles,components(vertices,triangles)):
   points=[vertices[i] for i in tri];coords=[(uv[i][0]*(SIZE-1),(1-uv[i][1])*(SIZE-1)) for i in tri]
   (ax,ay),(bx,by),(cx,cy)=coords;den=(by-cy)*(ax-cx)+(cx-bx)*(ay-cy)
   if abs(den)<1e-8:continue
   wheel=lo[2]<.10 and hi[2]<.75 and (lo[0]>.45 or hi[0]<-.45)
   # Mirror housings only: their low mounting hardware shares UVs with guards.
   mirror=name=='cab' and lo[2]>1.30 and (lo[0]>.70 or hi[0]<-.70) and hi[1]<-.9
   guard=lo[2]>=.58 and hi[2]<=.86 and (lo[0]>.52 or hi[0]<-.52)
   centre=[sum(v[a] for v in points)/3 for a in range(3)]
   above_box=name=='trailer' and .27<abs(centre[0])<.85 and 2.20<centre[1]<3.05 and .35<centre[2]<1.02
   for y in range(max(0,math.floor(min(v[1] for v in coords))),min(SIZE-1,math.ceil(max(v[1] for v in coords)))+1):
    for x in range(max(0,math.floor(min(v[0] for v in coords))),min(SIZE-1,math.ceil(max(v[0] for v in coords)))+1):
     a=((by-cy)*(x-cx)+(cx-bx)*(y-cy))/den;b=((cy-ay)*(x-cx)+(ax-cx)*(y-cy))/den;c=1-a-b
     if min(a,b,c)<-.001:continue
     p=[a*points[0][i]+b*points[1][i]+c*points[2][i] for i in range(3)]
     if wheel or above_box or mirror:role=0;rank=4
     elif guard:role=2;rank=3
     elif name=='trailer':role=1 if min(v[2] for v in points)>=.72 else 0;rank=1 if role else 2
     elif p[1]>-.65:role=0;rank=2  # fuel tanks / chassis behind the cab stay unpainted
     else:
      hit,normal,index,distance=tree.find_nearest(Vector((p[0],p[2],-p[1])))
      role=roles[index] if index is not None and distance<.12 else 0
      rank=1 if role else 2
     offset=y*SIZE+x
     if rank<priority[offset]:continue
     priority[offset]=rank;pixels[x,y]=COLORS[role]
     bandpixels[x,y]=255 if role==3 and .90<p[2]<1.14 else 0
  if name=='cab' and group==0:
   # The native mid-height trim is an outline: retain its fine perimeter and
   # fill the centre with cab paint, including the step below the door handle.
   inside=band.filter(ImageFilter.MinFilter(5));ip=inside.load()
   for y in range(SIZE):
    for x in range(SIZE):
     if ip[x,y] and pixels[x,y]==COLORS[3]:pixels[x,y]=COLORS[2]
  # Pad only unused atlas texels, never protected mechanical surfaces. This
  # prevents bilinear filtering from creating bright seams at UV island edges.
  frontier=[(x,y,pixels[x,y]) for y in range(SIZE) for x in range(SIZE) if pixels[x,y]!=NONE]
  for padding in range(2):
   next_frontier=[]
   for x,y,color in frontier:
    for dx,dy in ((-1,0),(1,0),(0,-1),(0,1)):
     nx=x+dx;ny=y+dy
     if 0<=nx<SIZE and 0<=ny<SIZE and priority[ny*SIZE+nx]==0:
      pixels[nx,ny]=color;priority[ny*SIZE+nx]=1;next_frontier.append((nx,ny,color))
   frontier=next_frontier
  target=out/f'{name}-{group}.png';image.save(target)
  report[target.name]={'pixels':{str(k):sum(1 for p in image.getdata() if p==v) for k,v in COLORS.items()},'source':'Native TruckBody_LOD0 vertex surface labels projected onto unchanged semi mesh UVs'}
(out/'mask-report.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print('Native surface paint masks written:',list(report))
