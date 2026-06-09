import bpy
print('has wm.collada_export', hasattr(bpy.ops.wm, 'collada_export'))
print('has export_scene', [name for name in dir(bpy.ops.export_scene) if 'collada' in name.lower() or 'dae' in name.lower()])
print('addons collada', [m.__name__ for m in bpy.utils.modules_from_path(bpy.utils.user_resource('SCRIPTS', path='addons')) if 'collada' in m.__name__.lower()][:10])
