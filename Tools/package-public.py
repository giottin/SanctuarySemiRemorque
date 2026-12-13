"""Create source or install archives. Never bypass pending redistribution approval."""
from pathlib import Path
import argparse,hashlib,json,zipfile,subprocess
ROOT=Path(__file__).resolve().parents[1]
p=argparse.ArgumentParser();p.add_argument('--installable',action='store_true');a=p.parse_args()
state=json.loads((ROOT/'publication.json').read_text(encoding='utf-8'))
out=ROOT/'Release';out.mkdir(exist_ok=True)
if a.installable:
 if not state.get('license_retained',False) or not state['binary_redistribution_approved']:raise SystemExit('Installable distribution blocked: license and binary rights approval required.')
 bundle=ROOT/'Build/Integration/SanctuaryModularTruck.unity3d'
 if not bundle.is_file():raise SystemExit('Compile the full matching-version bundle first.')
 files=[(f,'Mods/UserCode/SanctuaryModularTruck/'+f.relative_to(ROOT/'Source').as_posix()) for f in (ROOT/'Source').rglob('*.cs')]+[(bundle,'Mods/UserCode/SanctuaryModularTruck/'+bundle.name)]
 files += [(ROOT/n,n) for n in ('LICENSE','THIRD_PARTY_NOTICES.md','docs/en/installation.md','docs/fr/installation.md')]
 label='Eco14.3-Beta'
else:
 paths=subprocess.check_output(['git','ls-files','-z'],cwd=ROOT).decode().split('\0')
 files=[(ROOT/n,n) for n in paths if n and (ROOT/n).is_file()]
 label='Source' if state.get('license_retained',False) else 'Source-Review'
target=out/f'Sanctuary-Semi-Remorque-{label}-{state["version"]}.zip'
if target.exists():raise SystemExit('Archive already exists; preserve the earlier artifact.')
with zipfile.ZipFile(target,'w',zipfile.ZIP_DEFLATED) as z:
 for f,n in files:z.write(f,n)
 if a.installable:z.writestr('MANIFEST.json',json.dumps({n:hashlib.sha256(f.read_bytes()).hexdigest() for f,n in files},indent=2))
sha=hashlib.sha256(target.read_bytes()).hexdigest();target.with_suffix('.zip.sha256').write_text(sha+'  '+target.name+'\n')
print(target.name,sha)
