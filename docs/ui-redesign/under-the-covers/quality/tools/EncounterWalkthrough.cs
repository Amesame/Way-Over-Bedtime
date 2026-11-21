using System.Collections;
using System.Linq;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;
using WayOverBedtime.Data;
using Object = UnityEngine.Object;
using Phase = UnityEngine.InputSystem.TouchPhase;

// Long acceptance run for the isolated Play Mode project. Inputs obey the shipping clocks.
// Clip identity and obstacle phase time the synthetic player. Audio recognition on a phone is separate.
public sealed class EncounterWalkthrough : UiPointerFixture
{
    private string previousRoot, journeyRoot, previousTitle, previousOrigin;
    private RunUiSummary previousResult;

    [SetUp] public void BeginCampaignFixture()
    {
        previousRoot = LocalStore.EditorRootOverride;
        previousResult = UiSessionContext.Result;
        previousTitle = UiSessionContext.TitleDestination;
        previousOrigin = UiSessionContext.BriefingOrigin;
        journeyRoot = Path.Combine(Application.temporaryCachePath, "journey-" + System.Guid.NewGuid().ToString("N"));
        LocalStore.EditorRootOverride = journeyRoot;
        UiSessionContext.Result = null;
        UiSessionContext.TitleDestination = null;
        UiSessionContext.BriefingOrigin = null;
    }

    [TearDown] public void RestoreCampaignFixture()
    {
        LocalStore.EditorRootOverride = previousRoot;
        UiSessionContext.Result = previousResult;
        UiSessionContext.TitleDestination = previousTitle;
        UiSessionContext.BriefingOrigin = previousOrigin;
        if (Directory.Exists(journeyRoot)) Directory.Delete(journeyRoot, true);
    }

    private Touchscreen screen;
    private int sequence = 100;
    private static Vector2 At(float x, float y) => new Vector2(Screen.width*x, Screen.height*y);

    [UnityTest, Timeout(600000)] public IEnumerator FightThroughMother() => Complete(1);
    [UnityTest, Timeout(900000)] public IEnumerator JumpThroughParents() => Complete(2);
    [UnityTest, Timeout(900000)] public IEnumerator RunThroughShadow() => Complete(3);

    [UnityTest, Timeout(180000)] public IEnumerator ReleaseAtFathersFalseDeparture() => ThreatResult(2);
    [UnityTest, Timeout(180000)] public IEnumerator SleepThroughShadow() => ThreatResult(3);

    private IEnumerator ThreatResult(int number)
    {
        new LocalStore().SavePreferences(new PreferencesData { tutorialSeen = true });
        SceneManager.LoadScene(UiSessionContext.SceneForNight(number));
        yield return null;
        yield return new WaitForSecondsRealtime(.5f);
        var guide = Object.FindFirstObjectByType<NightBriefingPresenter>();
        yield return Tap(guide.briefing.primary, true);
        yield return new WaitForSecondsRealtime(3.2f);
        screen = Touchscreen.current;
        var night = NightController.Instance;
        var a = At(.42f,.38f);
        var b = At(.61f,.40f);
        int first = ++sequence, second = ++sequence;
        Contact(first,a,Phase.Began);
        Contact(second,b,Phase.Began);
        var expected = number == 2 ? DefeatCause.Father : DefeatCause.Shadow;
        float deadline = Time.realtimeSinceStartup + 130;
        var mistake = number == 2 ? NightPhase.FakeDeparture : NightPhase.Defence;
        while (night.Phase != mistake && !night.IsTerminal && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.AreEqual(mistake, night.Phase);
        if (number == 2)
        {
            Contact(first,a,Phase.Ended);
            Contact(second,b,Phase.Ended);
        }
        yield return WaitForResult("DeathScene", 12);
        if (number == 3)
        {
            Contact(first,a,Phase.Ended);
            Contact(second,b,Phase.Ended);
            yield return null;
        }
        Assert.AreEqual(expected, UiSessionContext.Result.defeatCause);
        var result = Object.FindFirstObjectByType<RunResultPresenter>();
        Assert.AreEqual("Caught by " + expected, result.view.title.text);
        Assert.IsTrue(result.variants[number+2].activeInHierarchy);
        yield return Tap(result.help, true);
        yield return Tap(result.guidance.help.back, true);
        yield return Tap(result.view.primary, true);
        yield return WaitForResult(UiSessionContext.SceneForNight(number), 5);
        Assert.IsTrue(Object.FindFirstObjectByType<NightBriefingPresenter>().briefing.gameObject.activeInHierarchy);
        Debug.Log($"Encounter consequence {number}: {mistake} → {expected} result → Help → Retry → briefing");
    }

    private IEnumerator Complete(int number)
    {
        var store = new LocalStore();
        store.SaveProgress(new ProgressData { unlockedNight=number,
            completedNightIds=Enumerable.Range(1,number-1).ToArray(),
            badgeIds=number>1 ? new[]{"First Night"} : new string[0] });
        store.SavePreferences(new PreferencesData {tutorialSeen=true});
        UiSessionContext.TitleDestination = null;
        SceneManager.LoadScene("TitleScene");
        yield return null;
        yield return null;
        yield return new WaitForSecondsRealtime(.6f);
        var menu = Object.FindFirstObjectByType<MetaMenuController>();
        yield return Tap(menu.view.choose, true);
        yield return Tap(menu.view.chapterActions[number-1], true);
        yield return WaitForResult(UiSessionContext.SceneForNight(number), 8);
        screen = Touchscreen.current;
        yield return StartPlaying(number);

        // Lose the opening attempt by leaving the phone exposed or letting an obstacle through.
        if (number == 3) yield return TouchGlass(.08f);
        yield return WaitForResult("DeathScene", 100);
        var expected = number == 1 ? DefeatCause.Mother : DefeatCause.Obstacle;
        Assert.AreEqual(expected, UiSessionContext.Result.defeatCause);
        Debug.Log($"Encounter journey {number} natural defeat {expected} → Retry");
        yield return Tap(Object.FindFirstObjectByType<RunResultPresenter>().view.primary,true);
        yield return WaitForResult(UiSessionContext.SceneForNight(number), 8);
        yield return StartPlaying(number);

        var night = NightController.Instance;
        var player = PlayerScript.Instance;
        var audio = AudioManagerScript.Instance;
        int last = -1;
        float deadline = Time.realtimeSinceStartup + 700;
        while (night && !night.IsTerminal && Time.realtimeSinceStartup < deadline)
        {
            var clip = audio.EnemySource.clip;
            if (clip != null && (clip == audio.motherMusic || clip == audio.fatherMusic || clip == audio.shadowMusic))
            {
                Debug.Log($"Encounter journey {number} cue {clip.name}, progress {last}");
                // A player has four seconds of music before inspection. Clear a rock that is
                // already approaching, so that raising the phone later leaves time to react.
                if (number == 2 && player.IsPhoneOn())
                {
                    var jumping = JumpingPandaHost.Instance.Model;
                    int score = jumping.Score;
                    while (!night.IsTerminal && jumping.Score == score &&
                           jumping.NextObstacleTime - jumping.SimulationTime < .85f)
                    {
                        if (jumping.IsGrounded && jumping.NextObstacleTime - jumping.SimulationTime < .47f)
                            yield return TouchGlass(.5f);
                        else yield return null;
                    }
                    if (night.IsTerminal) break;
                }
                if (player.IsPhoneOn()) yield return SwipePhone(false);
                if (clip == audio.shadowMusic)
                {
                    var target = (RectTransform)Object.FindFirstObjectByType<FlashlightButton>().transform;
                    var point = RectTransformUtility.WorldToScreenPoint(null,target.TransformPoint(target.rect.center));
                    int finger = ++sequence;
                    Contact(finger,point,Phase.Began);
                    while (!night.IsTerminal && audio.EnemySource.clip == clip) yield return null;
                    Contact(finger,point,Phase.Ended);
                }
                else
                {
                    var a = At(.43f,.36f);
                    var b = At(.61f,.40f);
                    int first = ++sequence, second = ++sequence;
                    Contact(first,a,Phase.Began);
                    Contact(second,b,Phase.Began);
                    // During Father's false departure the normal track returns briefly.
                    // Keep the same two contacts until his second motif has also ended.
                    while (!night.IsTerminal && audio.EnemySource.clip == clip) yield return null;
                    if (clip == audio.fatherMusic)
                    {
                        while (!night.IsTerminal && audio.EnemySource.clip != clip) yield return null;
                        while (!night.IsTerminal && audio.EnemySource.clip == clip) yield return null;
                    }
                    Contact(first,a,Phase.Ended);
                    Contact(second,b,Phase.Ended);
                }
                yield return null;
                continue;
            }
            if (!player.IsPhoneOn())
            {
                yield return SwipePhone(true);
                continue;
            }
            int progress;
            if (number == 1)
            {
                progress = 60-player.ReturnPandaHealth();
                if (player.AttackReady) yield return TouchGlass(.5f);
            }
            else if (number == 2)
            {
                var model=JumpingPandaHost.Instance.Model;
                progress=model.Score;
                if (model.IsGrounded && model.NextObstacleTime-model.SimulationTime < .47f)
                    yield return TouchGlass(.5f);
            }
            else
            {
                var model=LaneRunnerHost.Instance.Model;
                progress=model.Score;
                if (model.CurrentLane == model.BlockedLane)
                    yield return TouchGlass(model.CurrentLane == Lane.Left ? .94f : .06f);
            }
            if (progress != last && progress % 10 == 0)
                Debug.Log($"Encounter journey {number} objective {progress}");
            last=progress;
            yield return null;
        }
        yield return WaitForResult("WinScene",6);
        var run = UiSessionContext.Result;
        Assert.IsTrue(run.victory);
        Assert.AreEqual(number==1 ? 60 : number==2 ? 100 : 50, run.objectiveProgress);
        Assert.AreEqual(SaveStatus.Saved,run.saveOutcome);
        store.LoadProgress(out var saved);
        Assert.Contains(number,saved.completedNightIds);
        Assert.AreEqual(Mathf.Min(3,number+1),saved.unlockedNight);
        Assert.AreEqual(1,saved.recentResults.Count(r=>r.runId==run.runId));
        Debug.Log($"Encounter journey {number} {run.objectiveProgress} saved, unlocked {saved.unlockedNight}, badges {string.Join(", ",saved.badgeIds)}");
        yield return Tap(Object.FindFirstObjectByType<RunResultPresenter>().view.primary,true);
        yield return WaitForResult(number == 3 ? "TitleScene" : UiSessionContext.SceneForNight(number+1), 8);
        if (number == 3) Assert.IsTrue(Object.FindFirstObjectByType<MetaMenuController>().ChooseNightVisible);
        else Assert.AreEqual(UiSessionContext.SceneForNight(number+1),SceneManager.GetActiveScene().name);
    }

    private IEnumerator StartPlaying(int night)
    {
        Assert.AreEqual(UiSessionContext.SceneForNight(night), SceneManager.GetActiveScene().name);
        yield return Tap(Object.FindFirstObjectByType<NightBriefingPresenter>().briefing.primary,true);
        yield return new WaitForSecondsRealtime(3.2f);
        Assert.AreEqual(NightPhase.Playing, NightController.Instance.Phase);
        yield return SwipePhone(true);
    }

    private IEnumerator SwipePhone(bool up)
    {
        var low=At(.62f,.28f);
        var high=At(.62f,.75f);
        int id=++sequence;
        Contact(id,up ? low : high,Phase.Began);
        yield return null;
        Contact(id,up ? high : low,Phase.Moved);
        yield return null;
        Contact(id,up ? high : low,Phase.Ended);
        yield return new WaitForSecondsRealtime(.30f);
        Assert.AreEqual(up, PlayerScript.Instance.IsPhoneOn(),"Phone power after a touch swipe");
    }

    private IEnumerator TouchGlass(float x)
    {
        var bounds=PlayerScript.Instance.PlayerVisual.PhoneScreenBounds;
        var point=(Vector2)Camera.main.WorldToScreenPoint(new Vector3(Mathf.Lerp(bounds.min.x,bounds.max.x,x),
            bounds.center.y,bounds.center.z));
        int id=++sequence;
        Contact(id,point,Phase.Began);
        yield return null;
        Contact(id,point,Phase.Ended);
        yield return null;
    }

    private void Contact(int id, Vector2 point, Phase phase) =>
        InputSystem.QueueStateEvent(screen,new TouchState { touchId=id, position=point, phase=phase });

    private static IEnumerator WaitForResult(string name,float seconds)
    {
        float deadline=Time.realtimeSinceStartup+seconds;
        while (Time.realtimeSinceStartup < deadline && SceneManager.GetActiveScene().name != name)
        {
            if (name=="WinScene" && SceneManager.GetActiveScene().name=="DeathScene") break;
            yield return null;
        }
        Assert.AreEqual(name,SceneManager.GetActiveScene().name,UiSessionContext.Result?.defeatCause.ToString());
        yield return new WaitForSecondsRealtime(.5f);
    }
}
