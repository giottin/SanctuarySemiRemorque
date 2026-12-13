"""Mesure les BoxCollider dans le repère de chaque prefab, transformations incluses."""
import itertools
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def transform_point(t, point):
    p, q, scale = t['m_LocalPosition'], t['m_LocalRotation'], t['m_LocalScale']
    x, y, z = (point[i] * scale[k] for i, k in enumerate('xyz'))
    a, b, c, w = (q[k] for k in 'xyzw')
    # Rotation quaternion Unity, puis translation locale.
    return [(1-2*b*b-2*c*c)*x+(2*a*b-2*c*w)*y+(2*a*c+2*b*w)*z+p['x'],
            (2*a*b+2*c*w)*x+(1-2*a*a-2*c*c)*y+(2*b*c-2*a*w)*z+p['y'],
            (2*a*c-2*b*w)*x+(2*b*c+2*a*w)*y+(1-2*a*a-2*b*b)*z+p['z']]


def measure(data):
    objects = {(r['file'], r['id']): r['data'] for r in data['records'] if r['type'] == 'GameObject'}
    transforms = {(r['file'], r['id']): r['data'] for r in data['records'] if r['type'] == 'Transform'}
    by_go = {(f, t['m_GameObject']['m_PathID']): (i, t) for (f, i), t in transforms.items()}
    result = []
    for r in data['records']:
        if r['type'] != 'BoxCollider':
            continue
        collider, file = r['data'], r['file']
        go = collider['m_GameObject']['m_PathID']
        transform_id, t = by_go[(file, go)]
        chain, seen = [], set()
        while transform_id:
            if transform_id in seen:
                raise ValueError('Cycle dans la hiérarchie')
            seen.add(transform_id)
            chain.append(t)
            transform_id = t['m_Father']['m_PathID']
            if transform_id:
                t = transforms[(file, transform_id)]
        names = [objects[(file, t['m_GameObject']['m_PathID'])]['m_Name'] for t in reversed(chain)]
        center, size = collider['m_Center'], collider['m_Size']
        corners = [[center[k]+signs[i]*size[k]/2 for i, k in enumerate('xyz')] for signs in itertools.product((-1, 1), repeat=3)]
        for t in chain:
            corners = [transform_point(t, p) for p in corners]
        low = [min(p[i] for p in corners) for i in range(3)]
        high = [max(p[i] for p in corners) for i in range(3)]
        result.append({'path': '/'.join(names), 'trigger': collider.get('m_IsTrigger', False),
                       'min': low, 'max': high, 'size': [high[i]-low[i] for i in range(3)]})
    return result


if __name__ == '__main__':
    data = json.loads((ROOT / 'Build/assets-inspection.json').read_text(encoding='utf8'))
    result = measure(data)
    (ROOT / 'Build/rig-measurements.json').write_text(json.dumps(result, indent=2), encoding='utf8')
    for row in result:
        print(row['path'], 'size=', [round(x, 3) for x in row['size']], 'min=', [round(x, 3) for x in row['min']])
