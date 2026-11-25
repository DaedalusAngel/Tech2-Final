LOW POLY MODULAR WEAPON BUNDLE - STARTER PACK
Unity URP edition

GETTING STARTED
Use a Unity 6.3 URP project with Universal RP 17.3.0. Import this package,
then open Scenes/StarterWeapons.unity or Scenes/StarterComponents.unity.
In Play Mode, the Native and Configured buttons switch all five examples.
Drag a Prefabs/Weapons or Prefabs/Components asset into your own scene.
An active URP pipeline is required. Built-in and HDRP materials are not included.

CONTENTS
5 weapon assets, 36 attachment assets, 117 ammunition states and 1 ammunition clip.
159 native prefabs: 41 weapon/component prefabs, 117 ammunition prefabs and 1 clip.
5 additional configured weapon prefabs and 5 switchable assembly prefabs.
5 additional fit examples; 174 prefabs in total.
2 demonstration scenes, 160 FBX files (159 model states plus one internal support
mesh file), URP materials, their referenced textures, and 3 small scripts.
Documentation/Contents.json lists model counts and the five example builds.
The support file holds two fitted rail pads used by the supplied examples;
it is not an additional advertised accessory.

MODELS AND ASSEMBLIES
Prefab roots have position/rotation zero and scale one; dimensions use metres.
Forward is +Z. Internal import and mounting transforms preserve the source
shape and fit; do not reset those child transforms.
The five configured examples include all required component geometry and
materials. Components have named parent objects and separately selectable
meshes. Both configurations share the underlying mesh and material assets.
StarterConfiguration.SetConfigured(bool) switches the supplied static variants.
This is not a general attachment-placement, animation or weapon gameplay system.
Moving a component to another weapon requires authoring and checking its fit.

PAIRED FINISHES
Each weapon/component native or assembled prefab has a StarterFinishGroups component with four
renderer lists: material1 + metal1, and material2 + metal2. Original colors,
textures and metal/roughness response are the defaults. Some assets use only
one pair. Optical surfaces and artwork are excluded from those lists.
SetPair(1, bodyColor, metalColor) and SetPair(2, bodyColor, metalColor) apply
temporary base-color overrides while retaining shared textures and PBR values.
RestoreOriginalFinishes clears this component's renderer property blocks.
If another system also uses property blocks, coordinate their ownership.
Editing a shared material directly affects every prefab that references it.

OPTICS AND TEXTURE CHANNELS
Reticle artwork is already included once in each optic prefab. Do not add a
second reticle plane. Reticles are static artwork, with no zoom, parallax,
ballistics or optical calibration system.
Lens materials use alpha blending, no depth writes and no shadow casting.
Backface culling prevents closed lens meshes from stacking duplicate surfaces;
specular/environment highlights are disabled on the display lenses.
Two opaque source display lenses use a Unity-only opacity of 0.18; other lens
opacity/color inputs and all lens geometry/artwork are retained.
Base textures use sRGB. Normal maps use Unity's normal-map import mode.
Original combined maps use G for roughness and B for metallic. The included
converted Unity maps put metallic in R and smoothness in A, with the source
material factors applied. No manual reconnecting of those channels is needed.

REVIEW STATUS AND SCOPE
Five additional prefabs in Prefabs/Alternatives demonstrate Foregrip_21,
TacticalDevice_7, Optic_Reflex_17, Optic_Scope_9 and Stock_18 on the native AR_45.
Each is a separate static fit example. Other hosts and supporting modules need
separate fit checks. The original five configured builds are retained.
Meshes are static and are not rigged. This package does not include LODs,
reload/firing animations, colliders, audio or a playable controller.
The optional browser workbench is provided as Source/Workbench_source.zip.
Extract it outside Assets. Python 3.8+ is required for this optional web tool.
Double-click Start.command on macOS or Start.bat on Windows. The inner
Workbench folder must stay beside the launchers. Windows is not yet tested.
20 optional camouflage base-color patterns, a 4K atlas and 20 URP example
materials are included. See Documentation/Camouflage.txt. Other optional
texture collections are not included.
Compatibility validation is specific to Unity 6000.3.21f1, URP 17.3.0 and macOS
Metal. Other versions, rendering pipelines and build targets need separate checks.

AMMUNITION
Prefabs/Ammunition contains 58 full cartridge variants, 52 independent
projectiles and 7 case states for the five weapon calibers. Existing variants
can share geometry; these counts describe appearances/states, not unique shapes.
Original materials and converted metallic/smoothness maps are assigned.
Ammunition is standalone static artwork; it does not use finish-group scripts
or install through the browser workbench. No loading or projectile logic is
included. 12-gauge types include only the independent forms present in the
source artwork; absent forms have not been created.

AMMUNITION CLIP
Prefabs/Ammunition/AmmoClip_1.prefab is a standalone empty visual clip for AR_43.
Its coated body and metal details use material1 and metal1 finish groups.
It is supplied for scene placement and animation authoring. No automatic
weapon installation, loading or ejection logic is included.

MULTILINGUAL USER MANUAL
Open Documentation/User_Manual.html in a browser for English, Simplified Chinese,
Japanese and Korean. It works offline without a server. Plain-text editions
User_Manual_en.txt, User_Manual_zh-CN.txt, User_Manual_ja-JP.txt and
User_Manual_ko-KR.txt are in the same folder. Covers ammunition, camouflage,
Unity setup, assembly, paired finishes and workbench startup.
