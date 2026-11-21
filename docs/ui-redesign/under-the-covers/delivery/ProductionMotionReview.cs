using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using WayOverBedtime.Data;

// Run from the same isolated Game View as the responsive review.
public static class ProductionMotionReview
{
    static string output;
    static bool reduced;
    static int shot;
    static readonly HashSet<string> openings = new HashSet<string>();
    static readonly List<string> observations = new List<string>();

    public static void Run()
    {
        output=Environment.GetEnvironmentVariable("WOB_REVIEW_OUTPUT");
        reduced=Environment.GetEnvironmentVariable("WOB_REDUCED")=="1";
        UiSceneVerifier.Verify();
        PhaseAReferencePreview.InspectMenus=MenuInteractions;
        PhaseAReferencePreview.Inspect=Inspect;
        PhaseAReferencePreview.InspectResults=Finish;
        PhaseAReferencePreview.ObserveOpening=Opening;
        PhaseAReferencePreview.Run();
    }

    static async Awaitable MenuInteractions()
    {
        var menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        var view=menu.view;
        var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left};
        var button=view.play;
        menu.ShowSettings();
        if(reduced)
        {
            view.settings.GetComponentInChildren<UiSectionTabs>().buttons[1].onClick.Invoke();
            view.reducedMotion.onClick.Invoke();
        }
        view.settings.back.onClick.Invoke();
        await Delay(.35f);
        Require(UiRoot.ReducedMotion==reduced && view.home.gameObject.activeInHierarchy,"Home and requested motion setting");
        var paper=button.GetComponent<PaperControl>();
        var art=(UnityEngine.UI.Image)new SerializedObject(paper).FindProperty("artwork").objectReferenceValue;
        var rect=(RectTransform)button.transform;
        var corners=new Vector3[4]; rect.GetWorldCorners(corners);
        var rest=art.transform.localScale;
        ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerDownHandler);
        await Delay(.16f);
        Require(reduced ? art.transform.localScale==rest : art.transform.localScale.x<rest.x,"Paper press scale");
        await Frame("pressed");
        ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerUpHandler);
        await Delay(.18f);
        var after=new Vector3[4]; rect.GetWorldCorners(after);
        Require(after.SequenceEqual(corners) && art.transform.localScale==rest,"Release restores artwork and keeps hit bounds");
        view.settingsAction.onClick.Invoke();
        await Sample("settings-open",view.settings);
        var tabs=view.settings.GetComponentInChildren<UiSectionTabs>();
        tabs.buttons[0].onClick.Invoke();
        var rail=(RectTransform)view.music.handleRect.parent;
        Vector2 At(float t) => RectTransformUtility.WorldToScreenPoint(null,rail.TransformPoint(new Vector2(Mathf.Lerp(rail.rect.xMin,rail.rect.xMax,t),0)));
        pointer.position=At(.25f); view.music.OnPointerDown(pointer);
        Require(Mathf.Abs(view.music.value-.25f)<.03f,"Music slider tap");
        pointer.position=At(.70f); view.music.OnDrag(pointer); view.music.OnPointerUp(pointer);
        Require(Mathf.Abs(view.music.value-.70f)<.03f,"Music slider drag");
        tabs.buttons[1].onClick.Invoke(); await Delay(.18f);
        Require(tabs.sections[1].activeInHierarchy,"Display tab selection");
        view.reducedFlash.onClick.Invoke();
        new LocalStore().LoadPreferences(out var saved);
        Require(saved.reducedFlash && saved.reducedMotion==reduced,"Saved motion and flash choices");
        view.settings.back.onClick.Invoke(); await Delay(.3f);
        Require(view.home.gameObject.activeInHierarchy && !menu.SettingsVisible,"Settings return");
        await Profile("title");
    }

    static async Awaitable Opening(string name)
    {
        if(name!="GameScene-pause" && !name.EndsWith("-terminal") && name!="win-opening" && name!="defeat-opening" && name!="game-confirm") return;
        if(!openings.Add(name)) return;
        var page = PresentedPage(name);
        await Sample(name,page);
    }

    static async Awaitable Inspect(string name)
    {
        if(name=="scene-curtain") { await Frame(name); return; }
        if(name=="GameScene-pause")
        {
            var page=UnityEngine.Object.FindFirstObjectByType<GameUiBinder>().pause;
            Require(Time.timeScale==0 && page.gameObject.activeInHierarchy,"Pause at zero time scale");
            Require(page.GetComponent<PaperPage>().Content.alpha>.99f,"Pause content fully visible");
        }
        if(name=="game-confirm")
        {
            var dialog=UnityEngine.Object.FindFirstObjectByType<UiDialogCover>();
            Require(dialog!=null && UiInputGate.HasModal,"Confirmation owns input");
            await Frame(name);
        }
        if(name=="GameScene-phone-hud" || name=="Night3Scene-phone-hud") await Profile(name + " (held visual pose)");
        if(name.EndsWith("-terminal") || name=="defeat-1-Mother" || name=="win-1-None")
        {
            var page = PresentedPage(name);
            Require(page.GetComponent<PaperPage>().Content.alpha>.99f,name+" reaches full opacity");
            await Frame(name);
        }
    }

    static UiPageView PresentedPage(string name)
    {
        if (name == "game-confirm")
            return UnityEngine.Object.FindFirstObjectByType<UiDialogCover>().GetComponent<UiPageView>();
        if (name == "GameScene-pause")
            return UnityEngine.Object.FindFirstObjectByType<GameUiBinder>().pause;
        if (name.EndsWith("-terminal"))
            return UnityEngine.Object.FindFirstObjectByType<DefeatPresentation>().overlay.GetComponent<UiPageView>();
        return UnityEngine.Object.FindFirstObjectByType<RunResultPresenter>().view;
    }

    static async Awaitable Sample(string name,UiPageView page)
    {
        if (page.GetComponent<UiMotion>() != null)
            throw new InvalidOperationException(name+" has a second reveal animation on its paper page");
        var groups=page.GetComponentsInChildren<CanvasGroup>();
        for(int i=0;i<12;i++)
        {
            await Awaitable.EndOfFrameAsync();
            if (reduced)
            {
                var rootGroup = page.GetComponent<CanvasGroup>();
                Require((rootGroup == null || rootGroup.alpha > .99f) && page.GetComponent<PaperPage>().Content.alpha > .99f,
                    name+" immediately visible with reduced motion");
            }
            observations.Add(name+" t="+Time.realtimeSinceStartupAsDouble.ToString("F3")+" "+
                string.Join(" ",groups.Where(g=>g!=null).Select(g=>g.name+"="+g.alpha.ToString("F2"))));
            if(i==0 || i==3 || i==11) await Frame(name+"-"+i);
            await Delay(.018f);
        }
        Require(page.GetComponent<PaperPage>().Content.alpha>.99f,name+" settles at full opacity");
    }

    static async Awaitable Profile(string name)
    {
        const int count=60;
        var samples=new double[count];
        double last=Time.realtimeSinceStartupAsDouble;
        for(int i=0;i<count;i++)
        {
            await Awaitable.NextFrameAsync();
            double now=Time.realtimeSinceStartupAsDouble;
            samples[i]=(now-last)*1000;
            last=now;
        }
        Array.Sort(samples);
        observations.Add($"{name}: {count} editor frames, median {samples[30]:F1} ms, p95 {samples[56]:F1} ms, Unity allocated {Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB, reserved {Profiler.GetTotalReservedMemoryLong()/1048576} MiB; {SystemInfo.graphicsDeviceName}");
    }

    static async Awaitable Frame(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var image=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(output,$"{shot++:00}-{name}.jpg"),image.EncodeToJPG(88));
        UnityEngine.Object.Destroy(image);
    }

    static async Awaitable Delay(float seconds)
    {
        double end=Time.realtimeSinceStartupAsDouble+seconds;
        while(Time.realtimeSinceStartupAsDouble<end) await Awaitable.NextFrameAsync();
    }

    static void Require(bool condition,string label)
    {
        if(!condition)
        {
            File.WriteAllLines(Path.Combine(output,"observations.txt"),observations.Append("FAIL "+label));
            throw new InvalidOperationException(label);
        }
        observations.Add("PASS "+label);
    }

    static Awaitable Finish()
    {
        File.WriteAllLines(Path.Combine(output,"observations.txt"),observations);
        return Awaitable.NextFrameAsync();
    }
}
