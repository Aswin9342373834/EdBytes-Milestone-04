using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class BuildPracticeScene
{
    const string WhiteSquareAssetPath = "Assets/EdByte/WhiteSquare.png";
    const int WhiteSquareSize = 16;

    static Sprite GetOrCreateWhiteSquareSprite()
    {
        if (!File.Exists(WhiteSquareAssetPath))
        {
            var tex = new Texture2D(WhiteSquareSize, WhiteSquareSize, TextureFormat.RGBA32, false);
            var pixels = new Color32[WhiteSquareSize * WhiteSquareSize];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color32(255, 255, 255, 255);
            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(WhiteSquareAssetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(WhiteSquareAssetPath, ImportAssetOptions.ForceUpdate);
        }

        var importer = AssetImporter.GetAtPath(WhiteSquareAssetPath) as TextureImporter;
        if (importer != null && (importer.textureType != TextureImporterType.Sprite
            || importer.spriteImportMode != SpriteImportMode.Single
            || !Mathf.Approximately(importer.spritePixelsPerUnit, WhiteSquareSize)))
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = WhiteSquareSize;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSquareAssetPath);
    }

    [MenuItem("EdBytes/Create Practice Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Sprite whiteSprite = GetOrCreateWhiteSquareSprite();
        if (whiteSprite == null)
        {
            Debug.LogError("Failed to load or create persistent sprite at " + WhiteSquareAssetPath);
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject Make(string name, Vector2 p, Vector2 size, Color colour, bool trigger = false)
        {
            var o = new GameObject(name);
            o.transform.position = p;
            o.transform.localScale = size;
            var renderer = o.AddComponent<SpriteRenderer>();
            renderer.sprite = whiteSprite;
            renderer.color = colour;
            o.AddComponent<BoxCollider2D>().isTrigger = trigger;
            return o;
        }

        Make("Ground", new Vector2(3, -1), new Vector2(20, 1), Color.gray);
        var player = Make("Player", new Vector2(-3, 1), new Vector2(.7f, 1), Color.blue);
        player.AddComponent<Rigidbody2D>().freezeRotation = true;
        player.AddComponent<PracticePlayer>();
        for (int i = 0; i < 3; i++)
            Make("Coin" + i, new Vector2(i * 2, 0.5f), new Vector2(.3f, .3f), Color.yellow, true).AddComponent<PracticeCoin>();
        Make("Hazard", new Vector2(4, -.3f), new Vector2(.8f, .4f), Color.red, true).AddComponent<PracticeHazard>();
        Make("Goal", new Vector2(8, 0), new Vector2(.4f, 1.5f), Color.green, true).AddComponent<PracticeGoal>();

        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.gameObject.AddComponent<PracticeScore>();
        camera.orthographic = true;
        camera.orthographicSize = 5;
        camera.transform.position = new Vector3(2, 1, -10);

        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>())
        {
            if (sr.sprite == null)
                Debug.LogError("SpriteRenderer has null Sprite on " + sr.gameObject.name, sr.gameObject);
        }

        EditorSceneManager.SaveScene(scene, "Assets/Practice.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Practice.unity", true) };
    }
}
