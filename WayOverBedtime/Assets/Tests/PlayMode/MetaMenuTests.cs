using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class MetaMenuTests
{
    [UnityTest]
    public IEnumerator TitleSceneBuildsSettingsAndRecordsPanels()
    {
        SceneManager.LoadScene("TitleScene");
        yield return null;
        yield return null;

        MetaMenuController menu = Object.FindFirstObjectByType<MetaMenuController>();
        Assert.IsNotNull(menu);
        Assert.IsNotNull(Find(menu.transform, "SettingsButton"));
        Assert.IsNotNull(Find(menu.transform, "RecordsButton"));

        menu.ShowSettings();
        Assert.IsTrue(menu.SettingsVisible);
        Assert.IsTrue(menu.EffectsVolume >= 0f && menu.EffectsVolume <= 1f);

        menu.ShowRecords();
        Assert.IsTrue(menu.RecordsVisible);
        Assert.IsFalse(menu.SettingsVisible);
        Text records = Find(menu.transform, "RecordsText")?.GetComponent<Text>();
        Assert.IsNotNull(records);
        StringAssert.Contains("NIGHTS CLEARED", records.text);

        menu.HidePanels();
        Assert.IsFalse(menu.SettingsVisible);
        Assert.IsFalse(menu.RecordsVisible);
    }

    private static Transform Find(Transform root, string name)
    {
        if (root.name == name)
        {
            return root;
        }

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = Find(root.GetChild(i), name);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}
