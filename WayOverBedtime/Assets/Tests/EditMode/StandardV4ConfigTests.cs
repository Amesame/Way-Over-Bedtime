using NUnit.Framework;
using UnityEditor;
using WayOverBedtime.Config;
using WayOverBedtime.Core;

public class StandardV4ConfigTests
{
    [Test]
    public void GameRulesMatchBaseline()
    {
        GameRules rules = AssetDatabase.LoadAssetAtPath<GameRules>("Assets/Config/GameRules_standard-v4.asset");

        Assert.IsNotNull(rules);
        Assert.AreEqual("standard-v4", rules.rulesVersion);
        Assert.AreEqual("standard-v4", rules.profileId);
        Assert.AreEqual(4f, rules.postEncounterGraceSeconds, 0.001f);
        Assert.AreEqual(3, rules.nights.Length);
        Assert.IsNotNull(rules.nights[0]);
        Assert.IsNotNull(rules.nights[1]);
        Assert.IsNotNull(rules.nights[2]);
    }

    [Test]
    public void NightDefinitionsUseTheFixedCampaignMapping()
    {
        NightDefinition night1 = LoadNight("Assets/Config/NightDefinition_1.asset");
        NightDefinition night2 = LoadNight("Assets/Config/NightDefinition_2.asset");
        NightDefinition night3 = LoadNight("Assets/Config/NightDefinition_3.asset");

        AssertNight(night1, 1, MinigameId.FightPanda, 60, "fight-v1", true, false, false);
        AssertNight(night2, 2, MinigameId.JumpingPanda, 100, "jump-v1", true, true, false);
        AssertNight(night3, 3, MinigameId.LaneRunner, 50, "lane-v1", true, true, true);
    }

    [Test]
    public void ThreatProfileMatchesStandardV4()
    {
        ThreatProfile profile = AssetDatabase.LoadAssetAtPath<ThreatProfile>("Assets/Config/ThreatProfile_standard-v4.asset");

        Assert.IsNotNull(profile);
        CollectionAssert.AreEqual(new[] { 12f, 10f, 15f, 11f }, profile.motherApproach);
        CollectionAssert.AreEqual(new[] { 20f, 24f, 18f, 22f }, profile.fatherApproach);
        CollectionAssert.AreEqual(new[] { 14f, 12f, 18f, 16f }, profile.shadowApproach);
        Assert.AreEqual(4f, profile.motherLeadIn, 0.001f);
        Assert.AreEqual(5f, profile.motherInspection, 0.001f);
        Assert.AreEqual(1f, profile.fatherFakeDeparture, 0.001f);
        Assert.AreEqual(3f, profile.fatherRecheck, 0.001f);
        Assert.AreEqual(6f, profile.shadowDefence, 0.001f);
        Assert.AreEqual(2f, profile.shadowHold, 0.001f);
    }

    private static NightDefinition LoadNight(string path)
    {
        NightDefinition night = AssetDatabase.LoadAssetAtPath<NightDefinition>(path);
        Assert.IsNotNull(night, path);
        return night;
    }

    private static void AssertNight(
        NightDefinition night,
        int id,
        MinigameId minigame,
        int objective,
        string course,
        bool mother,
        bool father,
        bool shadow)
    {
        Assert.AreEqual(id, night.nightId);
        Assert.AreEqual(minigame, night.minigame);
        Assert.AreEqual(objective, night.objective);
        Assert.AreEqual(course, night.courseId);
        Assert.AreEqual(mother, night.mother);
        Assert.AreEqual(father, night.father);
        Assert.AreEqual(shadow, night.shadow);
    }
}
