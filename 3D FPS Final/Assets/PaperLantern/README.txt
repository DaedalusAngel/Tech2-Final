Thanks for downloading this Package.


All Models are ready to use as Prefabs, just drag and drop them out of the Prefab Folder into your Scene.

If you use another Pipeline, you can Import the corresponding .unitypackage from the "OtherPipelines" folder into your project.



Emission Flicker Script - Setup Guide

==================================================
OVERVIEW
==================================================

The EmissionFlicker script creates a dynamic flickering
effect for emissive materials and optional Light
components in Unity.

It is designed for:
- Vending Machines
- Neon Signs
- Lamps
- Sci-Fi Panels
- Horror Lights
- CRT Screens
- Any emissive prop requiring a flicker effect

The script smoothly randomizes emission intensity
between customizable values and can automatically
sync a child Light component with the emission.


==================================================
FEATURES
==================================================

- Randomized emission flickering
- Smooth intensity transitions
- Optional synchronized Light flickering
- Fully customizable in the Inspector
- Automatic child Light detection
- Lightweight and performance friendly


==================================================
INSTALLATION
==================================================

1. Import the package into your Unity project.
2. Add the "EmissionFlicker" script to your GameObject.
3. Assign a Renderer manually or leave it empty
   for automatic detection.
4. Ensure your material has:
   - Emission enabled
   - An Emission Map assigned


==================================================
LIGHT SETUP (OPTIONAL)
==================================================

To sync a Light component with the emission flicker:

1. Add a Light component as a child object.
2. Leave the "Target Light" field empty for
   automatic detection.

The script will automatically synchronize the
Light intensity with the emissive material.


==================================================
INSPECTOR SETTINGS
==================================================

[Renderer Settings]

Target Renderer
- The Renderer containing the emissive material.

Emission Property
- Usually "_EmissionColor".
- Only change this if your shader uses a different
  emission property name.


--------------------------------------------------

[Optional Light]

Sync Light Intensity
- Enables or disables synchronized Light flickering.

Light Multiplier
- Controls how bright the Light becomes relative
  to the emission intensity.

Examples:
- 1.0 = same intensity
- 2.0 = brighter light
- 0.5 = dimmer light


--------------------------------------------------

[Intensity Range]

Min Intensity
- Lowest possible emission brightness.

Max Intensity
- Highest possible emission brightness.


--------------------------------------------------

[Flicker Speed]

Controls how often the flicker target value changes.

Lower values:
- Faster flickering

Higher values:
- Slower flickering


--------------------------------------------------

[Emission Color]

Defines the emissive color tint.

==================================================
RECOMMENDED MATERIAL SETTINGS
==================================================

For best results:

- Enable HDR Emission
- Use Bloom in post-processing
- Use HDR colors for stronger glow effects


==================================================
SCRIPT COMPATIBILITY
==================================================

Compatible with:
- Built-in Render Pipeline
- Universal Render Pipeline (URP)
- High Definition Render Pipeline (HDRP)


==================================================
NOTES
==================================================

- The script automatically creates a material
  instance at runtime.
- Works with both static and dynamic props.
- Optimized for real-time applications and games.


==================================================
SUPPORT
==================================================

If you encounter any issues or have questions,
feel free to contact:

Email:
atlastigershop@gmail.com