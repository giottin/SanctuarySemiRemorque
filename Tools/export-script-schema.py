"""Extrait uniquement les schémas de champs sérialisés présents dans le bundle.
Aucune méthode/implémentation cliente propriétaire n'est copiée.
"""
import json
from pathlib import Path
import sys
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Build/python-libs'))
import UnityPy
from UnityPy.classes.PPtr import PPtr

def node_schema(n):
    return {'type':n.m_Type,'name':n.m_Name,'children':[node_schema(c) for c in n.m_Children]}

bundle=next((ROOT/'References').glob('semitruck-*/Mods/UserCode/SemiTruck/SemiTruck.unity3d'))
env=UnityPy.load(str(bundle))
result={}
for reader in env.objects:
    if reader.type.name!='MonoBehaviour': continue
    tree=reader.read_typetree()
    if not tree['m_Script']['m_PathID']:
        print('Null script in reference',reader.path_id)
        continue
    script=PPtr(**tree['m_Script'],assetsfile=reader.assets_file).deref()
    definition=script.read_typetree()
    key=definition['m_AssemblyName']+':'+definition['m_Namespace']+'.'+definition['m_ClassName']
    schema=node_schema(reader.serialized_type.node)
    if key in result and result[key]['schema']!=schema: raise RuntimeError('Schémas divergents : '+key)
    result[key]={'script':definition,'schema':schema}
(ROOT/'Build/client-field-schemas.json').write_text(json.dumps(result,indent=2),encoding='utf8')
for key,item in result.items():
    print(key,[(n['type'],n['name']) for n in item['schema']['children'] if not n['name'].startswith('m_')])
