using System;
using UnityEngine;

namespace ModularWeaponsStarter
{
    /// <summary>Body and metal tint pairs. Optical surfaces are intentionally excluded.</summary>
    [DisallowMultipleComponent]
    public sealed class StarterFinishGroups : MonoBehaviour
    {
        public Renderer[] material1 = Array.Empty<Renderer>();
        public Renderer[] metal1 = Array.Empty<Renderer>();
        public Renderer[] material2 = Array.Empty<Renderer>();
        public Renderer[] metal2 = Array.Empty<Renderer>();
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public void SetPair(int pair, Color body, Color metal)
        {
            if (pair != 1 && pair != 2) throw new ArgumentOutOfRangeException(nameof(pair));
            Apply(pair == 1 ? material1 : material2, body);
            Apply(pair == 1 ? metal1 : metal2, metal);
        }

        static void Apply(Renderer[] targets, Color color)
        {
            // Property blocks preserve the shared material, texture and PBR response.
            foreach (var target in targets)
            {
                if (!target) continue;
                var block = new MaterialPropertyBlock();
                target.GetPropertyBlock(block);
                block.SetColor(BaseColor, color);
                target.SetPropertyBlock(block);
            }
        }

        [ContextMenu("Restore Original Finishes")]
        public void RestoreOriginalFinishes()
        {
            foreach (var group in new[] { material1, metal1, material2, metal2 })
                foreach (var target in group) if (target) target.SetPropertyBlock(null);
        }
    }
}
