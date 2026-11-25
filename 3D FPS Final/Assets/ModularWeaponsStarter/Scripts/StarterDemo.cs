using UnityEngine;

namespace ModularWeaponsStarter
{
    /// <summary>Controls the five static examples in the included demonstration scene.</summary>
    public sealed class StarterDemo : MonoBehaviour
    {
        public StarterConfiguration[] assemblies;
        bool configured;

        public void ShowConfigured(bool value)
        {
            configured = value;
            foreach (var assembly in assemblies)
                if (assembly) assembly.SetConfigured(value);
        }

        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16, 16, 380, 115), GUI.skin.box);
            GUILayout.Label("MODULAR WEAPONS — STARTER PACK");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Native weapons")) ShowConfigured(false);
            if (GUILayout.Button("Configured weapons")) ShowConfigured(true);
            GUILayout.EndHorizontal();
            GUILayout.Label(configured ? "Configured examples" : "Native examples");
            GUILayout.EndArea();
        }
    }
}
