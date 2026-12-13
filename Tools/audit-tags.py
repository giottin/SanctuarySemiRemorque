"""Index des attributs Tag littéraux déclarés dans les sources locales Eco.
Ce n'est pas un dump du registre TagManager au runtime (tags hérités/calculés exclus).
"""
import argparse
import json
import re
from collections import defaultdict
from pathlib import Path

parser=argparse.ArgumentParser()
parser.add_argument('core',type=Path)
args=parser.parse_args()
tags=defaultdict(set)
for path in args.core.rglob('*.cs'):
    text=path.read_text(encoding='utf-8-sig')
    for tag in re.findall(r'\[Tag\("([^"\r\n]+)"\)',text): tags[tag].add(str(path.relative_to(args.core)))
root=Path(__file__).resolve().parents[1]
result={'scope':'Literal declared tags only; runtime inheritance not enumerated',
        'tags':{tag:sorted(files) for tag,files in sorted(tags.items())}}
(root/'Build/declared-tags.json').write_text(json.dumps(result,indent=2,ensure_ascii=False),encoding='utf8')
print(f'{len(tags)} tags littéraux déclarés')
for tag in ('Silica','Excavatable','CrushedRock','Rock','Ore','ConcentraredOre','ConcentratedOre','Coal','Wood','Hardwood','Softwood','Food','Raw Food','Prepared Food','Liquid Fuel'):
    print(tag, len(tags.get(tag,())), 'fichiers')
