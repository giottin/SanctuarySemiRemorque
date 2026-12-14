"""Audit only tracked publication files; never print a secret value."""
from pathlib import Path
import hashlib,json,re,subprocess,sys
ROOT=Path(__file__).resolve().parents[1]
paths=[p for p in subprocess.check_output(['git','ls-files','-z'],cwd=ROOT).decode().split('\0') if p]
errors=[]
patterns=[r'github_pat_[A-Za-z0-9_]{30,}',r'gh[pousr]_[A-Za-z0-9]{30,}',r'AKIA[0-9A-Z]{16}',r'-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----',r'[A-Za-z]:[\\/](?:Users|Program Files)[\\/]',r'/Users/[A-Za-z0-9_-]+/']
for name in paths:
 p=ROOT/name
 if name.startswith(('References/','Build/','Release/')) or p.suffix.lower() in ('.dll','.unity3d','.dmp','.log','.ttf','.otf','.pem','.pfx','.key'):errors.append('Forbidden publication file: '+name)
 if not p.is_file():errors.append('Missing tracked file: '+name);continue
 if p.suffix.lower() in ('.png','.jpg','.jpeg'):continue
 text=p.read_text(encoding='utf-8-sig',errors='replace')
 if any(re.search(q,text) for q in patterns):errors.append('Potential private content: '+name)
 if p.suffix.lower()=='.md':
  for target in re.findall(r'\]\(([^)]+)\)',text):
   if '://' in target or target.startswith(('#','mailto:')):continue
   local=target.split('#',1)[0]
   if local and not (p.parent/local).exists():errors.append('Broken local link: '+name+' -> '+target)
source=[n for n in paths if n.startswith('Source/') and n.endswith('.cs')]
if len(source)!=16:errors.append('Expected complete runtime: 16 C# source files')
for name in ('README.md','README.fr.md','LICENSE','THIRD_PARTY_NOTICES.md','CREDITS.md','CONTRIBUTING.md','CHANGELOG.md','SECURITY.md'):
 if name not in paths:errors.append('Missing required file: '+name)
for name in ('README.md','README.fr.md'):
 text=(ROOT/name).read_text(encoding='utf-8-sig')
 if json.loads((ROOT/'publication.json').read_text(encoding='utf-8-sig'))['version'] not in text or 'release-1129' not in text:errors.append('Version mismatch: '+name)
if errors:
 print('\n'.join(errors));sys.exit(1)
print(f'PASS: {len(paths)} tracked files, all 16 runtime sources, no blocked binary/private-path pattern, local documentation links valid.')
