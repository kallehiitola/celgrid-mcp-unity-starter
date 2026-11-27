// Install once as Assets/Editor/CelgridImporter.cs; select sprite.json from an extracted pack.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CelgridImporter
{
    [Serializable] class Manifest { public Sheet spritesheet; }
    [Serializable] class Sheet { public Frame[] frames; public string tag; public bool loop; }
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
        var clip = new AnimationClip { frameRate = 1000f/sheet.frames[0].duration_ms };
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var timing = AnimationUtility.GetAnimationClipSettings(clip);
        timing.loopTime = sheet.loop;
        AnimationUtility.SetAnimationClipSettings(clip, timing);
        AssetDatabase.CreateAsset(clip, AssetDatabase.GenerateUniqueAssetPath(folder+"/"+sheet.tag+".anim"));
        AssetDatabase.SaveAssets();
        Selection.activeObject=clip;
    }
}
