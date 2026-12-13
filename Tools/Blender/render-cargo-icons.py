"""Icônes transparentes des cinq modèles originaux."""
import bpy
from mathutils import Vector
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
out=ROOT/'AssetsSource/Icons';out.mkdir(exist_ok=True)
for kind in ['universal','mining','logging','refrigerated','tanker']:
    bpy.ops.wm.open_mainfile(filepath=str(ROOT/'AssetsSource/Blender'/f'{kind}.blend'))
    scene=bpy.context.scene
    scene.render.film_transparent=True
    scene.render.resolution_x=512;scene.render.resolution_y=512
    scene.render.image_settings.color_mode='RGBA'
    scene.camera.data.ortho_scale=6.5
    if kind=='refrigerated':
        scene.camera.location=(7,9,6)
        scene.camera.rotation_euler=(Vector((0,0,.9))-scene.camera.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(out/f'Icon_{kind}.png')
    bpy.ops.render.render(write_still=True)
