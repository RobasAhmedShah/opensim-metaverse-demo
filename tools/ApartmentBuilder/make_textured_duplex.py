import bpy, pathlib, zipfile, shutil
src = pathlib.Path(r'C:\Users\Kazi\Downloads\duplex.glb')
zip_path = pathlib.Path(r'C:\Users\Kazi\Downloads\duplex.zip')
outdir = pathlib.Path(r'C:\Users\Kazi\Downloads\duplex_opensim')
outdir.mkdir(exist_ok=True)
texture_path = outdir / 'duplex_baked_texture.jpeg'
if zip_path.exists():
    with zipfile.ZipFile(zip_path) as z:
        with z.open('textures/gltf_embedded_0.jpeg') as r, texture_path.open('wb') as w:
            shutil.copyfileobj(r, w)
else:
    shutil.copy2(pathlib.Path(r'C:\Users\Kazi\Downloads\duplex_textures\duplex_baked_texture_0.jpg'), texture_path)

bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()
bpy.ops.import_scene.gltf(filepath=str(src))
img = bpy.data.images.load(str(texture_path), check_existing=True)
img.filepath = str(texture_path)
for mat in bpy.data.materials:
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    bsdf = nodes.get('Principled BSDF')
    if bsdf:
        bsdf.inputs['Base Color'].default_value = (1, 1, 1, 1)
        bsdf.inputs['Roughness'].default_value = 0.55
        if 'Alpha' in bsdf.inputs:
            bsdf.inputs['Alpha'].default_value = 1.0
        tex = nodes.new(type='ShaderNodeTexImage')
        tex.image = img
        mat.node_tree.links.new(tex.outputs['Color'], bsdf.inputs['Base Color'])
    mat.diffuse_color = (1, 1, 1, 1)

for obj in bpy.context.scene.objects:
    obj.select_set(True)

dae_path = outdir / 'duplex_textured.dae'
bpy.ops.wm.collada_export(filepath=str(dae_path), selected=True, apply_modifiers=True)
print('exported', dae_path, dae_path.stat().st_size)
print('texture', texture_path, texture_path.stat().st_size)
