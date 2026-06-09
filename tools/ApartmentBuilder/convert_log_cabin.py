import bpy, pathlib, shutil
src = pathlib.Path(r'D:\Code\metaverse\opensim\downloads\LowPolyLogCabin\cabin.fbx')
tex = pathlib.Path(r'D:\Code\metaverse\opensim\downloads\LowPolyLogCabin\Texture.png')
outdir = pathlib.Path(r'C:\Users\Kazi\Downloads\opensim_ready_log_cabin')
outdir.mkdir(exist_ok=True)
out_tex = outdir / 'Texture.png'
shutil.copy2(tex, out_tex)

bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()
bpy.ops.import_scene.fbx(filepath=str(src))
img = bpy.data.images.load(str(out_tex), check_existing=True)
for mat in bpy.data.materials:
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    bsdf = nodes.get('Principled BSDF')
    if bsdf:
        bsdf.inputs['Base Color'].default_value = (1,1,1,1)
        texnode = nodes.new(type='ShaderNodeTexImage')
        texnode.image = img
        mat.node_tree.links.new(texnode.outputs['Color'], bsdf.inputs['Base Color'])
    mat.diffuse_color = (1,1,1,1)
for obj in bpy.context.scene.objects:
    obj.select_set(True)
out = outdir / 'LowPolyLogCabin_OpenSim.dae'
bpy.ops.wm.collada_export(filepath=str(out), selected=True, apply_modifiers=True)
print('objects', len(bpy.data.objects))
print('exported', out, out.stat().st_size)
print('texture', out_tex, out_tex.stat().st_size)
