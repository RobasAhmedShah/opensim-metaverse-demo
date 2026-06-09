import bpy
print(bpy.app.version_string)
print('collada callable probe', hasattr(bpy.ops.wm, 'collada_export'))
