// Install once as Assets/Editor/CelgridImporter.cs; select sprite.json from an extracted pack.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CelgridImporter
{
    [Serializable] class Manifest { public Sheet spritesheet; }
    [Serializable] class Sheet { public Frame[] frames; public string tag; public bool loop; public Tag[] tags; }
    [Serializable] class Tag { public string name; public int from, to; }
    [Serializable] class Frame { public string name; public int source_width, source_height; public float duration_ms; public int[] pivot; }

    [MenuItem("Assets/Celgrid/Import animation", true)]
    static bool CanImport() => Path.GetFileName(AssetDatabase.GetAssetPath(Selection.activeObject)) == "sprite.json";

    [MenuItem("Assets/Celgrid/Import animation")]
    static void Import()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        string folder = Path.GetDirectoryName(path).Replace('\\','/');
        var sheet = JsonUtility.FromJson<Manifest>(File.ReadAllText(path)).spritesheet;
        var keys = new ObjectReferenceKeyframe[sheet.frames.Length + 1];
        float time = 0;
        for (int i = 0; i < sheet.frames.Length; i++)
        {
            var frame = sheet.frames[i];
            string png = folder + "/frames/" + frame.name + ".png";
            var importer = AssetImporter.GetAtPath(png) as TextureImporter;
            if (importer == null) throw new IOException("Missing frame " + png);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2((float)frame.pivot[0]/frame.source_width, 1f-(float)frame.pivot[1]/frame.source_height);
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            var sprite = AssetDatabase.LoadAllAssetsAtPath(png).OfType<Sprite>().Single();
            keys[i] = new ObjectReferenceKeyframe { time = time, value = sprite };
            time += frame.duration_ms / 1000f;
        }
        keys[keys.Length-1] = new ObjectReferenceKeyframe { time = time, value = keys[keys.Length-2].value };
        int step = 0;  // the clip's frame rate lands every held frame on a whole frame
        foreach (var f in sheet.frames) step = Gcd(step, Mathf.Max(1, Mathf.RoundToInt(f.duration_ms)));
        var clip = Save(folder, sheet.tag, keys, sheet.loop, 1000f / step);
        // A jump's phases (crouch, rise, apex, fall, land) as their own clips, jump_rise.anim and so on.
        if (sheet.tags != null)
            for (int t = 1; t < sheet.tags.Length; t++)
            {
                var tag = sheet.tags[t];
                var part = new ObjectReferenceKeyframe[tag.to - tag.from + 2];
                for (int i = 0; i <= tag.to - tag.from; i++)
                    part[i] = new ObjectReferenceKeyframe { time = keys[tag.from + i].time - keys[tag.from].time, value = keys[tag.from + i].value };
                part[part.Length-1] = new ObjectReferenceKeyframe { time = keys[tag.to + 1].time - keys[tag.from].time, value = keys[tag.to].value };
                Save(folder, "jump_" + tag.name, part, false, 1000f / step);
            }
        AssetDatabase.SaveAssets();
        Selection.activeObject=clip;
    }

    static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

    static AnimationClip Save(string folder, string name, ObjectReferenceKeyframe[] keys, bool loop, float rate)
    {
        var clip = new AnimationClip { frameRate = rate };
        // Unity shows the last key for one more step, so the key that closes the clip comes a step early, or not at all.
        var end = keys[keys.Length-1];
        end.time -= 1f / rate;
        var shown = keys.Take(keys.Length-1);
        keys = (end.time > keys[keys.Length-2].time + 0.5f / rate ? shown.Append(end) : shown).ToArray();
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var timing = AnimationUtility.GetAnimationClipSettings(clip);
        timing.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, timing);
        AssetDatabase.CreateAsset(clip, AssetDatabase.GenerateUniqueAssetPath(folder+"/"+name+".anim"));
        return clip;
    }
}
