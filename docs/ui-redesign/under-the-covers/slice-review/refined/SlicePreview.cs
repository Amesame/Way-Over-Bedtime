using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WayOverBedtime.Data;

public static class SlicePreview
{
    static readonly string Output = (Environment.GetEnvironmentVariable("WOB_REVIEW_OUTPUT") ?? Path.Combine(Path.GetTempPath(),"wob-review")) + Path.DirectorySeparatorChar;
    static EditorWindow window;
    static object group;
    static int motionFrame;
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        LocalStore.EditorRootOverride = Path.Combine(Path.GetTempPath(),"wob-slice-"+Guid.NewGuid().ToString("N"));
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        var assembly = typeof(EditorWindow).Assembly;
        var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
        var sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
        group = sizesType.GetProperty("currentGroup", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).GetValue(sizes);
        int index = (int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group, null) +
                    (int)group.GetType().GetMethod("GetCustomCount").Invoke(group, null);
        var size = Activator.CreateInstance(assembly.GetType("UnityEditor.GameViewSize"),
            Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType"), "FixedResolution"), 1280, 720, "Slice review 1280×720");
        group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { size });
        window = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window, index);
        window.Focus();
        UiRoot.EditorDpiOverride = 160;
        EditorApplication.playModeStateChanged += Changed;
        EditorApplication.isPlaying = true;
    }

    private static async void Changed(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode) return;
        try
        {
            Directory.CreateDirectory(Output);
            await Awaitable.WaitForSecondsAsync(.75f);
            var menu = UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
            foreach ((int w,int h) in new[]{(1280,720),(1440,720),(1560,720),(1600,720),(1024,768),(691,389)})
            {
                Resolution(w,h);
                await Awaitable.WaitForSecondsAsync(.21f);
                foreach (float text in new[]{1f,1.5f,2f})
                {
                    string key=$"{w}x{h}-{text*100:0}";
                    menu.ShowSettings();
                    menu.view.textScale.value = text-1;
                    menu.HidePanels();
                    UiRoot.Apply(new PreferencesData{textScale=text,reducedMotion=true});
                    await Awaitable.WaitForSecondsAsync(.13f);
                    await Save(key+"-home");
                    menu.ShowSettings();
                    var tabs = menu.view.settings.GetComponentInChildren<UiSectionTabs>();
                    tabs.Select(0);
                    await Awaitable.WaitForSecondsAsync(.15f);
                    await Save(key+"-audio");
                    tabs.Select(1);
                    await Awaitable.WaitForSecondsAsync(.13f);
                    await Save(key+"-display");
                }
            }
            Resolution(1560,720);
            await Awaitable.WaitForSecondsAsync(.25f);
            var root=UnityEngine.Object.FindFirstObjectByType<UiRoot>();
            menu.view.textScale.value=0;
            foreach(bool right in new[]{false,true})
            {
                root.safeArea.anchorMin=right?Vector2.zero:new Vector2(.075f,0);
                root.safeArea.anchorMax=right?new Vector2(.925f,1):Vector2.one;
                string edge=right?"right":"left";
                menu.HidePanels();
                await Save("cutout-"+edge+"-home");
                menu.ShowSettings();
                var cutoutTabs=menu.view.settings.GetComponentInChildren<UiSectionTabs>();
                cutoutTabs.Select(0);
                await Save("cutout-"+edge+"-audio");
                cutoutTabs.Select(1);
                await Save("cutout-"+edge+"-display");
            }
            root.Refresh();
            Resolution(1280,720);
            await Awaitable.WaitForSecondsAsync(.22f);
            menu.ShowSettings();
            var audioTest = menu.view.settings.GetComponentInChildren<UiSectionTabs>();
            audioTest.Select(0);
            foreach(float value in new[]{0f,.35f,1f})
            {
                menu.view.music.value=value;
                if (menu.view.musicValue.text != $"{Mathf.RoundToInt(value*100)}%" ||
                    !Mathf.Approximately(menu.view.music.fillRect.GetComponent<UnityEngine.UI.Image>().fillAmount,value))
                    throw new Exception("Music rail failed to reflect value");
            }
            var music=menu.view.music;
            var rail=(RectTransform)music.handleRect.parent;
            var pointerCheck=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
            { button=UnityEngine.EventSystems.PointerEventData.InputButton.Left };
            Vector2 At(float percent) => RectTransformUtility.WorldToScreenPoint(null,
                rail.TransformPoint(new Vector2(Mathf.Lerp(rail.rect.xMin,rail.rect.xMax,percent),0)));
            pointerCheck.position=At(.25f);
            music.OnPointerDown(pointerCheck);
            if (Mathf.Abs(music.normalizedValue-.25f)>.025f) throw new Exception("Music rail rejected pointer tap");
            pointerCheck.position=At(.70f);
            music.OnDrag(pointerCheck);
            music.OnPointerUp(pointerCheck);
            if (Mathf.Abs(music.normalizedValue-.70f)>.025f) throw new Exception("Music rail rejected drag");
            music.value=1;
            audioTest.Select(1);
            menu.view.reducedMotion.onClick.Invoke();
            menu.view.reducedFlash.onClick.Invoke();
            if (!UiRoot.ReducedMotion || !UiRoot.ReducedFlash) throw new Exception("Display preferences failed");
            var persistedStore = new LocalStore();
            persistedStore.LoadPreferences(out var preferences);
            if (!preferences.reducedMotion || !preferences.reducedFlash) throw new Exception("Preferences were not saved");
            await Awaitable.WaitForSecondsAsync(.14f);
            await Save("display-checked");
            menu.view.reducedMotion.onClick.Invoke();
            menu.view.reducedFlash.onClick.Invoke();
            File.WriteAllText(Output+"interaction.txt","Music fill and labels verified at 0%, 35%, 100%. Pointer tap and drag checked at 25% and 70%. Both toggles verified in saved preferences.");
            UiRoot.Apply(new PreferencesData{textScale=1,reducedMotion=false,effectsVolume=.8f});
            menu.HidePanels();
            await Awaitable.WaitForSecondsAsync(.25f);
            var pointer = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
            {button=UnityEngine.EventSystems.PointerEventData.InputButton.Left};
            var settingsButton=menu.view.settingsAction.gameObject;
            for (int i=0;i<102;i++)
            {
                if (i==7) UnityEngine.EventSystems.ExecuteEvents.Execute(settingsButton,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
                if (i==12)
                {
                    UnityEngine.EventSystems.ExecuteEvents.Execute(settingsButton,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerUpHandler);
                    menu.view.settingsAction.onClick.Invoke();
                }
                if (i==37) menu.view.settings.GetComponentInChildren<UiSectionTabs>().buttons[1].onClick.Invoke();
                if (i==62) menu.view.reducedMotion.onClick.Invoke();
                if (i==86) menu.view.settings.back.onClick.Invoke();
                await Save($"motion-{motionFrame++:000}");
                await Awaitable.WaitForSecondsAsync(.026f);
            }
            if (menu.SettingsVisible) throw new Exception("Back did not return to Home");
            menu.HidePanels();
            var forSpecimen=menu.view.play.GetComponentInChildren<TMPro.TMP_Text>();
            var wordmark=menu.view.home.GetComponentsInChildren<UnityEngine.UI.Image>()
                .First(x=>x.name=="IllustratedTitle");
            wordmark.gameObject.SetActive(false);
            foreach(var item in menu.view.home.GetComponentsInChildren<RectTransform>())
                if(item.name=="SoundRequirement" || item.name=="AudioRequired") item.gameObject.SetActive(false);
            menu.view.play.gameObject.SetActive(false);
            menu.view.choose.gameObject.SetActive(false);
            var reference = menu.view.home.transform.Find("ScreenFrame");
            var specimens = new[]{"Way Over Bedtime","Play Night 1","Settings","Caught by Mother",
                "Retry Night","Something in the Room","0123456789"};
            for(int i=0;i<specimens.Length;i++)
            {
                var specimen=UiFactory.Text(reference,"Specimen"+i,specimens[i], i<2?59: i<5?44:35);
                specimen.font=forSpecimen.font;
                specimen.fontSharedMaterial=forSpecimen.fontSharedMaterial;
                specimen.alignment=TMPro.TextAlignmentOptions.MidlineLeft;
                specimen.rectTransform.anchorMin=new Vector2(.11f,.79f-i*.083f);
                specimen.rectTransform.anchorMax=new Vector2(.62f,.88f-i*.083f);
                specimen.rectTransform.offsetMin=specimen.rectTransform.offsetMax=Vector2.zero;
            }
            await Awaitable.WaitForSecondsAsync(.21f);
            await Save("unity-font-specimen");
            EditorApplication.playModeStateChanged += CaptureEditing;
            EditorApplication.isPlaying = false;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }

    private static async void CaptureEditing(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode) return;
        try
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
            var menu = UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
            if (menu.view.home.GetComponent<PaperPage>()==null || menu.view.settings.GetComponent<PaperPage>()==null)
                throw new Exception("Authored hierarchy missing after reopening TitleScene");
            var view=menu.view.home.transform.Find("ScreenFrame");
            Selection.activeGameObject=view.gameObject;
            EditorApplication.ExecuteMenuItem("Window/General/Hierarchy");
            EditorApplication.ExecuteMenuItem("Window/General/Inspector");
            await System.Threading.Tasks.Task.Delay(900);
            File.WriteAllText(Output+"editmode.ready", "TitleScene was reopened after Play Mode and both pages were present.");
            await System.Threading.Tasks.Task.Delay(1600);
            UnityEditor.SceneManagement.PrefabStageUtility.OpenPrefab("Assets/UI/Resources/UI/MetaViews.prefab");
            await System.Threading.Tasks.Task.Delay(1050);
            var prefab=UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage().prefabContentsRoot;
            var play=prefab.GetComponent<MetaMenuView>().play;
            Selection.activeGameObject=play.gameObject;
            await System.Threading.Tasks.Task.Delay(650);
            File.WriteAllText(Output+"prefab.ready", "MetaViews was reopened in Prefab Mode.");
            await System.Threading.Tasks.Task.Delay(1600);
            Selection.activeObject=AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/UI/Resources/UI/UiTheme.asset");
            await System.Threading.Tasks.Task.Delay(650);
            File.WriteAllText(Output+"inspector.ready", "Selected UiTheme in the Inspector.");
            await System.Threading.Tasks.Task.Delay(1800);
            EditorApplication.Exit(0);
        }
        catch(Exception ex)
        {
            Debug.LogException(ex);
            EditorApplication.Exit(1);
        }
    }

    static void Resolution(int w,int h)
    {
        var a=typeof(EditorWindow).Assembly;
        int index=(int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group,null)+(int)group.GetType().GetMethod("GetCustomCount").Invoke(group,null);
        var size=Activator.CreateInstance(a.GetType("UnityEditor.GameViewSize"),Enum.Parse(a.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),w,h,"Slice review");
        group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window,index);
    }
    private static async Awaitable Save(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var image = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Output + name + ".png", image.EncodeToPNG());
        UnityEngine.Object.Destroy(image);
        if (!name.StartsWith("motion"))
        {
            var safe = Screen.safeArea;
            string meta = $"scene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} state={name} width={Screen.width} height={Screen.height} scale={UiRoot.TextScale} dpi=160 safe={safe}";
            var root = UnityEngine.Object.FindFirstObjectByType<UiRoot>();
            File.AppendAllText(Output+"frames.txt",meta+$" canvasSafe={root.safeArea.anchorMin}-{root.safeArea.anchorMax}\n");
            if (!name.StartsWith("unity-font"))
                File.AppendAllLines(Output+"layout.txt",UiLayoutAudit.Validate().Select(x=>$"{name}: {x}"));
            foreach (var t in UnityEngine.Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None))
            {
                if (!t.gameObject.activeInHierarchy || string.IsNullOrWhiteSpace(t.text)) continue;
                t.ForceMeshUpdate();
                string assets=string.Join(",",System.Linq.Enumerable.Distinct(System.Linq.Enumerable.Select(
                    System.Linq.Enumerable.Take(t.textInfo.characterInfo,t.textInfo.characterCount),
                    c=>c.fontAsset!=null ? c.fontAsset.name : "-")));
                File.AppendAllText(Output+"fonts.txt",$"{name} {t.name} | {t.text.Replace("\n"," ")} | {t.font.name} | {t.fontSharedMaterial.name} | {t.fontSize} | {t.fontStyle} | fallback={assets} | overflow={t.isTextOverflowing}\n");
            }
        }
    }
}
