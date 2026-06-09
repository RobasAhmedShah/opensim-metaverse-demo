import bpy, pathlib
src = r'C:\Users\Kazi\Downloads\duplex.glb'
out = r'C:\Users\Kazi\Downloads\duplex.dae'
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()
bpy.ops.import_scene.gltf(filepath=src)
print('objects', len(bpy.data.objects))
# Move model origin near center, scale to OpenSim-friendly meters if needed.
for obj in bpy.context.scene.objects:
    obj.select_set(True)
bpy.ops.wm.collada_export(filepath=out, selected=True, apply_modifiers=True)
print('exported', out, pathlib.Path(out).stat().st_size)
