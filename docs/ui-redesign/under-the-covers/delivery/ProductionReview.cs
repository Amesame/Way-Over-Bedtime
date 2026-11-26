using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WayOverBedtime.Data;

// Copy alongside PhaseAReferencePreview into Assets/Editor in an isolated checkout.
public static class ProductionReview
{
    static (int w,int h,string edge)[] formats = {
        (1280,720,"full"), (1440,720,"full"), (1560,720,"full"), (1600,720,"full"),
        (1024,768,"full"), (691,389,"full"), (1560,720,"left"), (1560,720,"right"),
        (1920,1080,"full"), (2400,1080,"dense")
    };
    static readonly Dictionary<(int,int),int> indices = new Dictionary<(int,int),int>();
    static EditorWindow window;
    static object group;
    static string output;
    static bool probe;
    static bool phone;
    static bool reference;
    static HashSet<string> selectedScreens;
    public static void RunKeyboard()
    {
        PhaseAReferencePreview.MenusOnly = true;
        Run();
    }

    public static void Run()
    {
        output=Environment.GetEnvironmentVariable("WOB_REVIEW_OUTPUT");
        Directory.CreateDirectory(output);
        probe=Environment.GetEnvironmentVariable("WOB_PROBE")=="1";
        phone = Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "phone";
        if (phone) formats = new[] {(1280,576,"inset240"),(1280,576,"full320")};
        reference = Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "reference";
        if (reference) formats = new[] {(1280,720,"full"),(1280,576,"inset240"),(1280,576,"full320")};
        string selection = Environment.GetEnvironmentVariable("WOB_SCREENS");
        if (!string.IsNullOrEmpty(selection)) selectedScreens = new HashSet<string>(selection.Split(','));
        PhaseAReferencePreview.Inspect=Inspect;
        PhaseAReferencePreview.InspectMenus=PhaseAReferencePreview.MenusOnly ? Keyboard : Menus;
        if (selectedScreens != null && selectedScreens.All(name => name.StartsWith("settings-")))
            PhaseAReferencePreview.MenusOnly = true;
        PhaseAReferencePreview.InspectResults=Results;
        PhaseAReferencePreview.Run();
        var a=typeof(EditorWindow).Assembly;
        var sizesType=a.GetType("UnityEditor.GameViewSizes");
        var sizes=typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
        group=sizesType.GetProperty("currentGroup",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).GetValue(sizes);
        window=EditorWindow.GetWindow(a.GetType("UnityEditor.GameView"));
        indices[(1280,720)]=(int)window.GetType().GetProperty("selectedSizeIndex").GetValue(window);
        foreach (var v in formats)
        {
            if(indices.ContainsKey((v.w,v.h))) continue;
            int idx=(int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group,null)+(int)group.GetType().GetMethod("GetCustomCount").Invoke(group,null);
            var size=Activator.CreateInstance(a.GetType("UnityEditor.GameViewSize"),Enum.Parse(a.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),v.w,v.h,"Production review");
            group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size}); indices[(v.w,v.h)]=idx;
        }
    }
    static async Awaitable Keyboard()
    {
        var menu = UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        var view = menu.view;
        menu.ShowLeaderboard();
        view.leaderboard.GetComponentInChildren<UiSectionTabs>().Select(1);
        var root = menu.GetComponentInParent<UiRoot>();
        foreach (var v in formats.Where(f => f.w == 1280 || f.w == 691 || f.edge == "dense"))
        {
            window.GetType().GetProperty("selectedSizeIndex").SetValue(window,indices[(v.w,v.h)]);
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            if (Screen.width != v.w || Screen.height != v.h) throw new Exception("Keyboard review size mismatch");
            UiRoot.EditorDpiOverride = v.edge == "dense" ? 480 : 160;
            foreach (float scale in new[] {1f,1.5f,2f})
            {
                UiRoot.Apply(new PreferencesData {textScale=scale,reducedMotion=true});
                view.nickname.text = "UnderTheCovers16";
                view.nickname.ActivateInputField();
                UiRoot.EditorKeyboardHeight = v.h * .45f;
                root.Refresh();
                for (int i=0;i<4;i++) await Awaitable.NextFrameAsync();
                if (!view.nickname.isFocused || Mathf.Abs(root.safeArea.anchorMin.y - .45f) > .001f)
                    throw new Exception("Guest field focus or simulated keyboard inset failed");
                if (!view.register.IsInteractable() || view.nickname.text != "UnderTheCovers16")
                    throw new Exception("Guest input or registration action lost during keyboard layout");
                if (view.guest.text.Contains("3–16"))
                    throw new Exception("A corrected nickname is still marked invalid");
                string key = $"{v.w}x{v.h}-{scale*100:0}";
                await Record("keyboard-"+key);
                view.nickname.text = "x";
                view.register.onClick.Invoke();
                if (view.nickname.isFocused) throw new Exception("Registration failed to dismiss editing");
                UiRoot.EditorKeyboardHeight = null;
                root.Refresh();
                await Awaitable.NextFrameAsync();
                if (!view.guest.isActiveAndEnabled || !view.guest.text.Contains("3–16") ||
                    view.nickname.text != "x" || root.safeArea.GetComponentInChildren<UiDialogCover>() != null)
                    throw new Exception("Guest validation must retain the nickname and show the correction on the Guest tab");
                await Record("validation-"+key);
                if (!view.leaderboard.back.IsInteractable() || !view.leaderboard.back.gameObject.activeInHierarchy ||
                    !view.leaderboard.GetComponentInChildren<UiSectionTabs>().gameObject.activeInHierarchy)
                    throw new Exception("Leaderboard navigation failed to return after keyboard dismissal");
                var error = UiDialog.Notice(menu.transform, "Leaderboard", "Registration failed\nThis request could not be accepted. Try Register again.");
                await Record("long-error-"+key);
                error.primary.onClick.Invoke();
                await Awaitable.NextFrameAsync();
            }
        }

        async Awaitable Record(string name)
        {
            for (int i=0;i<4;i++) await Awaitable.NextFrameAsync();
            await Awaitable.EndOfFrameAsync();
            File.AppendAllText(Path.Combine(output,"keyboard.tsv"),name+"\t"+string.Join(" | ",UiLayoutAudit.Validate())+"\n");
            if (name.EndsWith("-200")) SaveFrame(name);
        }
    }

    static async Awaitable Menus()
    {
        var menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        await Inspect("home");
        menu.ShowSettings();
        await Awaitable.WaitForSecondsAsync(.3f);
        var tabs=menu.view.settings.GetComponentInChildren<UiSectionTabs>();
        tabs.Select(0); await Inspect("settings-audio");
        if (tabs.sections.Length > 2)
        {
            tabs.Select(2);
            await Inspect("settings-mix");
            if (selectedScreens != null && selectedScreens.Contains("settings-mix-max"))
            {
                var levels = menu.view.mixSliders.Select(slider => slider.value).ToArray();
                foreach (var slider in menu.view.mixSliders) slider.value = 1;
                await Inspect("settings-mix-max");
                for (int i = 0; i < levels.Length; i++) menu.view.mixSliders[i].value = levels[i];
            }
        }
        tabs.Select(1); await Inspect("settings-display");
        menu.HidePanels();
    }
    static async Awaitable Results()
    {
        foreach (var status in new[]{SaveStatus.Failed,SaveStatus.FutureSchemaPreserved})
        {
            UiSessionContext.Result=new RunUiSummary {night=3,victory=true,saveOutcome=status,objectiveProgress=50};
            SceneManager.LoadScene("WinScene");
            await Awaitable.NextFrameAsync(); await Awaitable.NextFrameAsync();
            await Inspect("win-"+status);
            if(status==SaveStatus.Failed)
            {
                UnityEngine.Object.FindFirstObjectByType<RunResultPresenter>().Primary();
                await Inspect("unsaved-confirmation");
            }
        }
        UiSessionContext.Result=null;
        SceneManager.LoadScene("WinScene");
        await Awaitable.NextFrameAsync(); await Awaitable.NextFrameAsync();
        await Inspect("empty-result");
    }
    static async Awaitable Inspect(string screen)
    {
        if (selectedScreens != null && !selectedScreens.Contains(screen)) return;
        if (screen == "scene-curtain")
        {
            await Awaitable.EndOfFrameAsync();
            SaveFrame(screen);
            return;
        }
        bool supplement=Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY")=="illustrations";
        bool densityPass=Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY")=="density";
        bool readingPass=Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY")=="reading";
        if (readingPass && !screen.StartsWith("night-selection") && !screen.EndsWith("-briefing")) return;
        if(densityPass && !(screen=="home" || screen.StartsWith("settings-") || screen.StartsWith("night-selection") ||
            screen=="help-threats" || screen.EndsWith("-pause") || screen.StartsWith("win-") || screen.StartsWith("defeat-"))) return;
        bool illustrated=screen.StartsWith("night-selection") || screen.StartsWith("win-") || screen.StartsWith("defeat-") || screen=="empty-result";
        var binder = UnityEngine.Object.FindFirstObjectByType<GameUiBinder>();
        bool countdown = screen.EndsWith("countdown");
        if (countdown)
        {
            if (!binder.preparation.gameObject.activeInHierarchy || string.IsNullOrEmpty(binder.preparation.count.text))
                throw new Exception("Countdown was absent at capture: "+screen);
            // Hold the presented countdown frame while resizing. The actual three-second clock continues.
            binder.enabled=false;
        }
        float originalTime=Time.timeScale; Time.timeScale=0;
        try
        {
            foreach(var v in formats)
            {
                if (densityPass && v.edge!="dense") continue;
                bool all=Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY")=="all";
                if (!all && !densityPass && !readingPass && (v.h==1080 && !supplement || supplement && v.h!=1080 && !illustrated)) continue;
                UiRoot.EditorDpiOverride=v.edge=="inset240" ? 240 : v.edge=="full320" ? 320 : v.edge=="dense" ? 480 : 160;
                if(probe && v.w!=691 && v.w!=1024 && v.edge!="left") continue;
                window.GetType().GetProperty("selectedSizeIndex").SetValue(window,indices[(v.w,v.h)]);
                await Awaitable.NextFrameAsync(); await Awaitable.NextFrameAsync();
                if(Screen.width!=v.w || Screen.height!=v.h) throw new Exception("Game View resize failed");
                var root=UnityEngine.Object.FindFirstObjectByType<UiRoot>();
                UiRoot.EditorSafeAreaOverride=v.edge=="inset240" ? new Rect(65,0,v.w-65,v.h) : v.edge!="left" && v.edge!="right" ? (Rect?)null :
                    new Rect(v.edge=="left" ? v.w*.075f : 0,0,v.w*.925f,v.h);
                root.Refresh();
                foreach(float scale in new[]{1f,1.5f,2f})
                {
                    if ((reference && scale != 1f) || (probe && scale == 1.5f)) continue;
                    UiRoot.Apply(new PreferencesData{textScale=scale,reducedMotion=!reference});
                    for(int frame=0;frame<4;frame++) await Awaitable.NextFrameAsync();
                    await Awaitable.EndOfFrameAsync();
                    string key=$"{screen} {v.w}x{v.h} {v.edge} {scale*100:0}";
                    var errors=UiLayoutAudit.Validate().ToList();
                    var safe=UiRoot.ScreenSafeArea;
                    var expectedMin=new Vector2(safe.xMin/v.w,safe.yMin/v.h);
                    var expectedMax=new Vector2(safe.xMax/v.w,safe.yMax/v.h);
                    if(root.safeArea.anchorMin!=expectedMin || root.safeArea.anchorMax!=expectedMax)
                        errors.Add("Safe area was not applied");
                    var viewport=UnityEngine.Object.FindFirstObjectByType<GameplayViewport>();
                    if(viewport!=null)
                    {
                        var pixels=viewport.GetComponent<Camera>().pixelRect;
                        if(Mathf.Abs(pixels.center.x-safe.center.x)>1 || Mathf.Abs(pixels.center.y-safe.center.y)>1 ||
                            Mathf.Abs(pixels.width-pixels.height*16/9)>2)
                            errors.Add("Gameplay camera framing differs from the safe-area center or 16:9");
                        if((pixels.xMin>1 && !viewport.leftBorder.enabled) || (v.w-pixels.xMax>1 && !viewport.rightBorder.enabled) ||
                            (pixels.yMin>1 && !viewport.bottomBorder.enabled) || (v.h-pixels.yMax>1 && !viewport.topBorder.enabled))
                            errors.Add("Uncovered gameplay viewport border");
                    }
                    var top=root.GetComponentsInChildren<UiPageView>().OrderBy(page=>page.GetComponent<Image>().depth).LastOrDefault();
                    Transform owner=top!=null ? top.transform : root.transform;
                    foreach(var scroll in owner.GetComponentsInChildren<ScrollRect>())
                    {
                        foreach(var label in scroll.content.GetComponentsInChildren<TMP_Text>())
                            if(label.isTextOverflowing) errors.Add("Scroll text overflow: "+label.name);
                        if (scroll.content.rect.height > scroll.viewport.rect.height+2)
                        {
                            float original=scroll.verticalNormalizedPosition;
                            scroll.verticalNormalizedPosition=0;
                            Canvas.ForceUpdateCanvases();
                            var corners=new Vector3[4];
                            scroll.content.GetWorldCorners(corners);
                            if(Mathf.Abs(scroll.viewport.InverseTransformPoint(corners[0]).y-scroll.viewport.rect.yMin)>2)
                                errors.Add("Scroll bottom unreachable: "+scroll.name);
                            scroll.verticalNormalizedPosition=original;
                        }
                    }
                    if ((probe && v.w==691 && scale==2) || (!probe && v.w==1024 && scale==2))
                        SaveFrame(screen);
                    if(v.w==1920 && scale==1 && (screen=="settings-audio" || screen=="defeat-1-Mother" || screen=="GameScene-phone-hud"))
                        SaveFrame(key.Replace(' ','-'));
                    if (screen.EndsWith("-briefing") && (v.w==1280 && scale==2 || v.w==691 && scale==2 || v.edge=="dense" && scale==1.5f))
                        SaveFrame(key.Replace(' ','-'));
                    if(!probe && (screen=="home" || screen=="night-selection" || screen=="Night3Scene-phone-hud" || screen=="win-3-None")
                        && (v.edge=="right" || v.edge=="left" || v.w==691 || v.w==1280) && scale!=1.5f)
                        SaveFrame(key.Replace(' ','-'));
                    if (densityPass && scale==2) SaveFrame(screen);
                    if (selectedScreens != null &&
                        (v.w == 691 || v.w == 1024 || v.w == 1280) && scale != 1.5f)
                        SaveFrame(key.Replace(' ','-'));
                    if (reference) SaveFrame(key.Replace(' ','-'));
                    if (phone && ((v.edge=="inset240" && scale==1) || (v.edge=="full320" && scale==2)))
                        SaveFrame(key.Replace(' ','-'));
                    foreach(var pager in owner.GetComponentsInChildren<UiEntryPager>())
                        if(pager.page.Large) await CheckPages(pager.previous,pager.next,errors);
                    foreach(var reader in owner.GetComponentsInChildren<UiReadingPages>())
                        await CheckPages(reader.previous,reader.next,errors);
                    File.AppendAllText(Path.Combine(output,"matrix.tsv"),key+"\t"+string.Join(" | ",errors.Distinct())+"\n");
                }
            }
        }
        finally
        {
            window.GetType().GetProperty("selectedSizeIndex").SetValue(window,indices[(1280,720)]);
            var root=UnityEngine.Object.FindFirstObjectByType<UiRoot>();
            UiRoot.EditorDpiOverride=160;
            UiRoot.EditorSafeAreaOverride=null;
            if(root!=null) root.Refresh();
            UiRoot.Apply(new PreferencesData{textScale=1,reducedMotion=false});
            if (countdown && binder != null) binder.enabled=true;
            Time.timeScale=countdown && NightController.Instance.Phase!=WayOverBedtime.Core.NightPhase.Preparation ? 1 : originalTime;
            await Awaitable.NextFrameAsync();
        }
    }

    static async Awaitable CheckPages(Button previous,Button next,List<string> errors)
    {
        int page=1;
        while(next.interactable && page<64)
        {
            next.onClick.Invoke();
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            Canvas.ForceUpdateCanvases();
            page++;
            errors.AddRange(UiLayoutAudit.Validate().Select(message=>"Page "+page+": "+message));
        }
        if(next.interactable) errors.Add("Pager did not terminate");
        while(previous.interactable && page-->0) previous.onClick.Invoke();
    }

    static void SaveFrame(string name)
    {
        var shot=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(output,name+".jpg"),shot.EncodeToJPG(90));
        UnityEngine.Object.Destroy(shot);
    }
}
