using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class VerifyArtwork
{
    public static void Run()
    {
        const string root = "Assets/Artwork";
        var images = Directory.GetFiles(root, "*.png", SearchOption.AllDirectories);
        foreach (string path in images)
        {
            if (!AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Any())
                throw new Exception("Missing Sprite import: " + path);
        }

        (string scene, string file, long id)[] references =
        {
            ("TitleScene", "Title.png", 21300000),
            ("GameScene", "Phone.png", 3894415531740123212),
            ("GameScene", "Eyelid.png", -6135080082204310820),
            ("GameScene", "Mother silhouette.png", -7257921674921478780),
            ("GameScene", "Rabbit and Panda.png", 21300000),
            ("GameScene", "Rabbit stab Panda.png", 21300000),
            ("WinScene", "Rabbit kill Panda.png", 21300000)
        };
        foreach (var reference in references)
        {
            string path = root + "/Hoang/" + reference.file;
            bool imported = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
                .Any(sprite => AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite, out string _, out long id) && id == reference.id);
            bool sceneUsesIt = AssetDatabase.GetDependencies("Assets/Scenes/" + reference.scene + ".unity")
                .Contains(path);
            if (!imported || !sceneUsesIt)
                throw new Exception("Missing scene reference: " + reference.scene + " -> " + path + " / " + reference.id);
        }

        string package = Environment.GetEnvironmentVariable("WOB_ARTWORK_PACKAGE");
        if (!string.IsNullOrEmpty(package))
        {
            AssetDatabase.ExportPackage(root, package, ExportPackageOptions.Recurse);
            if (!File.Exists(package)) throw new Exception("Unity package export is missing.");
        }
        UiSceneVerifier.Verify();
        Debug.Log($"Artwork verification passed: {images.Length} sprites, {references.Length} scene references. Package: {package}");
    }
}
