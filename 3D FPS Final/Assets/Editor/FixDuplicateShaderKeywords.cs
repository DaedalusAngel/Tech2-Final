// Put this file in Assets/Editor/
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class FixDuplicateShaderKeywords
{
    // Matches #pragma multi_compile / shader_feature (+ _local, _fragment, _vertex variants)
    static readonly Regex Pragma = new Regex(
        @"^(\s*#pragma\s+(?:multi_compile|shader_feature)(?:_local)?(?:_fragment|_vertex)?)(\s+.*)$");

    [MenuItem("Tools/Shaders/Fix Duplicate Keywords (selected folder)")]
    static void Run()
    {
        string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(folder) || !AssetDatabase.IsValidFolder(folder))
        {
            Debug.LogError("Select a folder in the Project window first (e.g. Assets/GeoncheonggungComplex).");
            return;
        }

        int filesChanged = 0, linesChanged = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Shader", new[] { folder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".shader")) continue;

            string[] lines = File.ReadAllText(path).Split('\n');
            var output = new List<string>();
            var seen = new HashSet<string>();
            bool changed = false;

            foreach (string raw in lines)
            {
                bool cr = raw.EndsWith("\r");
                string line = cr ? raw.Substring(0, raw.Length - 1) : raw;
                string trimmed = line.TrimStart();

                // Duplicates only matter within one pass, so reset at each Pass/SubShader
                if (Regex.IsMatch(trimmed, @"^(Pass|SubShader)\b")) seen.Clear();

                Match m = Pragma.Match(line);
                if (m.Success && !trimmed.StartsWith("//"))
                {
                    var kept = new List<string>();
                    bool hasRealKeyword = false;

                    foreach (string tok in m.Groups[2].Value.Split(new[] { ' ', '\t' },
                                 System.StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (tok == "_" || tok == "__") { kept.Add(tok); continue; }
                        if (seen.Add(tok)) { kept.Add(tok); hasRealKeyword = true; }
                        else { changed = true; linesChanged++; }
                    }

                    if (!hasRealKeyword && kept.Count != m.Groups[2].Value.Split(
                            new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries).Length)
                        continue; // every keyword was a duplicate: drop the whole line

                    line = m.Groups[1].Value + " " + string.Join(" ", kept);
                }

                output.Add(line + (cr ? "\r" : ""));
            }

            if (changed)
            {
                File.WriteAllText(path, string.Join("\n", output));
                filesChanged++;
                Debug.Log("Fixed duplicate keywords in " + path);
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"Done. {filesChanged} shader file(s) changed, {linesChanged} duplicate keyword(s) removed.");
    }
}
