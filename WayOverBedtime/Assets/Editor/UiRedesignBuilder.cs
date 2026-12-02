using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEditor.U2D;
using UnityEngine.UI;

/// <summary>Repeatable authoring of the shared UI and migration of all six saved scenes.</summary>
public static class UiRedesignBuilder
{
    private const string Ui="Assets/UI/Resources/UI/";
    private static UiTheme Theme => UiTheme.Current;
    private static Sprite Art(string file) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Artwork/"+file+".png");
    private static readonly string[] ResultNames={"Night1Clear","Night2Clear","Night3Clear","MotherDefeat","FatherDefeat","ShadowDefeat","JumpObstacleDefeat","LaneObstacleDefeat"};
    private static readonly string[] GameTracks={"fight-arena-v01","jump-track-v01","lane-track-v01"};
    private static T Ensure<T>(GameObject go) where T:Component { var value=go.GetComponent<T>(); return value!=null ? value : go.AddComponent<T>(); }
    private static void SetRef(UnityEngine.Object target,string field,UnityEngine.Object value)
    { var data=new SerializedObject(target); data.FindProperty(field).objectReferenceValue=value; data.ApplyModifiedPropertiesWithoutUndo(); }

    [MenuItem("Tools/Way Over Bedtime/Redesign/Build all UI and scenes")]
    public static void BuildAll()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode before rebuilding UI.");
        BuildAssets();
        foreach (string name in new[]{"TitleScene","GameScene","Night2Scene","Night3Scene","WinScene","DeathScene"})
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+name+".unity");
            if (name=="GameScene" || name=="Night2Scene" || name=="Night3Scene") Night1RoomBuilder.BuildRoom(false);
            MigrateCurrentScene(); EditorSceneManager.SaveScene(scene);
        }
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("Redesign: assets and all six scenes rebuilt.");
    }
    public static void BuildAssets()
    {
        Directory.CreateDirectory(Ui); Directory.CreateDirectory("Assets/UI/Prefabs");
        AssetDatabase.Refresh();
        var theme=AssetDatabase.LoadAssetAtPath<UiTheme>(Ui+"UiTheme.asset");
        if (theme==null) { theme=ScriptableObject.CreateInstance<UiTheme>(); AssetDatabase.CreateAsset(theme,Ui+"UiTheme.asset"); }
        theme.headingFont = theme.bodyFont = theme.semiboldFont = UnderTheCoversFonts.Schoolbell;
        theme.panelSlice=BuildSlice(); EditorUtility.SetDirty(theme); AssetDatabase.SaveAssets();
        BuildIcons();
        SavePage("Confirmation","Are you sure?","", "Confirm",null,"Cancel",true);
        BuildHelp(); BuildBriefing(); BuildPause(); BuildMeta(false); BuildMeta(true); BuildResults();
        BuildSharedControls();
        AssetDatabase.SaveAssets();
    }
    private static Sprite BuildSlice()
    {
        string path="Assets/UI/PanelSlice.png";
        if (!File.Exists(path))
        {
            var texture=new Texture2D(32,32,TextureFormat.RGBA32,false);
            for(int y=0;y<32;y++) for(int x=0;x<32;x++)
            {
                bool edge=x<2 || y<2 || x>29 || y>29;
                bool corner=(x<3 || x>28) && (y<3 || y>28);
                texture.SetPixel(x,y,corner ? Color.clear : edge ? new Color(.74f,.69f,.61f,1) : Color.white);
            }
            texture.Apply(); File.WriteAllBytes(path,texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
        }
        AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.textureType=TextureImporterType.Sprite;
        importer.spriteBorder=new Vector4(8,8,8,8); importer.mipmapEnabled=false; importer.isReadable=false;
        var platform=importer.GetPlatformTextureSettings("Android"); platform.overridden=true; platform.format=TextureImporterFormat.ETC2_RGBA8; importer.SetPlatformTextureSettings(platform); importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static void BuildIcons()
    {
        Directory.CreateDirectory("Assets/UI/Icons");
        // Code-authored ink symbols; original character artwork is untouched.
        foreach(var name in new[]{"gear","help","trophy","close","chevron","loading","impact"})
        {
            string path="Assets/UI/Icons/"+name+".png";
            if (!File.Exists(path))
            {
                var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);
                for(int y=0;y<64;y++) for(int x=0;x<64;x++)
                {
                    float dx=x-31.5f,dy=y-31.5f,r=Mathf.Sqrt(dx*dx+dy*dy); bool on=false;
                    switch(name)
                    {
                        case "gear": on=r>12 && r<23+(Mathf.Cos(Mathf.Atan2(dy,dx)*8)>0 ? 5 : 0); break;
                        case "help": on=(r>24 && r<28) || (y>30 && y<49 && ((x>28 && x<35) || (y>42 && x>22 && x<41))) || (x>28 && x<35 && y>17 && y<24); break;
                        case "trophy": on=(y>28 && y<52 && Mathf.Abs(dx)<(y-20)*.5f) || (Mathf.Abs(dx)<3 && y>14 && y<30) || (Mathf.Abs(dx)<14 && y>10 && y<15); break;
                        case "close": on=(Mathf.Abs(dx-dy)<3 || Mathf.Abs(dx+dy)<3) && r<28; break;
                        case "chevron": on=Mathf.Abs(dx+Mathf.Abs(dy)-10)<4 && Mathf.Abs(dy)<22; break;
                        case "loading": on=r>20 && r<26 && Mathf.Atan2(dy,dx)<2.4f; break;
                        case "impact": on=r<26 && Mathf.Abs(Mathf.Sin(Mathf.Atan2(dy,dx)*4))<.2f; break;
                    }
                    texture.SetPixel(x,y,on ? Color.white : Color.clear);
                }
                texture.Apply(); File.WriteAllBytes(path,texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
            }
            AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.textureType=TextureImporterType.Sprite; importer.mipmapEnabled=false; importer.isReadable=false; importer.SaveAndReimport();
        }
        BuildPhoneMask();
        string atlasPath="Assets/UI/Icons.spriteatlas";
        var atlas=AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
        if(atlas==null) { atlas=new SpriteAtlas(); AssetDatabase.CreateAsset(atlas,atlasPath); }
        var old=atlas.GetPackables(); if(old.Length>0) atlas.Remove(old);
        atlas.Add(new UnityEngine.Object[]{AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/Artwork/UI"),AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/UI/Icons"),Theme.panelSlice});
        var settings=atlas.GetTextureSettings(); settings.generateMipMaps=false; settings.readable=false; atlas.SetTextureSettings(settings);
        var android=atlas.GetPlatformSettings("Android"); android.overridden=true; android.format=TextureImporterFormat.ETC2_RGBA8; atlas.SetPlatformSettings(android);
        EditorUtility.SetDirty(atlas);
    }
    /// <summary>
    /// Rounded glass mask: one antialiased pixel at the border, the same outline as the painted bezel.
    /// Bytes are rewritten only when the shape changed so importing stays stable.
    /// </summary>
    public static Sprite BuildPhoneMask()
    {
        const string path="Assets/UI/Icons/phone-mask.png";
        const int width=1016, height=427; const float radius=12f;
        var pixels=new Color32[width*height];
        float halfWidth=width*.5f, halfHeight=height*.5f;
        float innerX=halfWidth-radius, innerY=halfHeight-radius;
        for(int y=0;y<height;y++) for(int x=0;x<width;x++)
        {
            float px=Mathf.Abs(x+.5f-halfWidth)-innerX, py=Mathf.Abs(y+.5f-halfHeight)-innerY;
            float outside=Mathf.Sqrt(Mathf.Max(px,0)*Mathf.Max(px,0)+Mathf.Max(py,0)*Mathf.Max(py,0));
            float distance=Mathf.Min(Mathf.Max(px,py),0)+outside-radius;
            // A one-pixel ramp keeps the rounded corners from stair-stepping at 1:1.
            float alpha=Mathf.Clamp01(.5f-distance);
            pixels[y*width+x]=new Color32(255,255,255,(byte)Mathf.RoundToInt(alpha*255));
        }
        var texture=new Texture2D(width,height,TextureFormat.RGBA32,false);
        texture.SetPixels32(pixels); texture.Apply();
        var bytes=texture.EncodeToPNG(); UnityEngine.Object.DestroyImmediate(texture);
        if (!File.Exists(path) || !bytes.SequenceEqual(File.ReadAllBytes(path))) File.WriteAllBytes(path,bytes);
        AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        string before=EditorJsonUtility.ToJson(importer);
        importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=100; importer.mipmapEnabled=false; importer.isReadable=false;
        importer.alphaIsTransparency=true; importer.wrapMode=TextureWrapMode.Clamp; importer.filterMode=FilterMode.Bilinear;
        importer.maxTextureSize=2048; importer.textureCompression=TextureImporterCompression.Uncompressed;
        var settings=new TextureImporterSettings(); importer.ReadTextureSettings(settings);
        settings.spriteMeshType=SpriteMeshType.FullRect; settings.spriteAlignment=(int)SpriteAlignment.Center;
        importer.SetTextureSettings(settings);
        var android=importer.GetPlatformTextureSettings("Android");
        android.name="Android"; android.overridden=true; android.maxTextureSize=2048; android.format=TextureImporterFormat.ASTC_4x4;
        android.compressionQuality=100; importer.SetPlatformTextureSettings(android);
        if (before!=EditorJsonUtility.ToJson(importer)) importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static UiPageView Page(Transform parent,string name,string title,string description,bool modal=true)
    {
        var background=UiFactory.Fill(parent,name,Theme.charcoal); UiFactory.Stretch(background.rectTransform); background.raycastTarget=true;
        var page=background.gameObject.AddComponent<UiPageView>(); if(modal) background.gameObject.AddComponent<UiModal>();
        var inset=UiFactory.Rect(background.transform,"PageInset"); UiFactory.Stretch(inset); inset.offsetMin=new Vector2(48,32); inset.offsetMax=new Vector2(-48,-32);
        UiFactory.Scroll(inset,"PageScroll",out var content); page.content=content;
        var rule=UiFactory.Fill(content,"LamplightRule",Theme.lamplight); UiFactory.Layout(rule.gameObject,2);
        page.title=UiFactory.Text(content,"Title",title,40,true);
        page.description=UiFactory.Text(content,"Description",description,28);
        page.status=UiFactory.Text(content,"Status","",24); page.status.color=Theme.agedPaper;
        return page;
    }
    private static Image Picture(Transform parent,string name,Sprite sprite,float height)
    { var image=UiFactory.Fill(parent,name,Color.white); image.sprite=sprite; image.type=Image.Type.Simple; image.preserveAspect=true; UiFactory.Layout(image.gameObject,height); return image; }
    private static void Actions(UiPageView page,string primary,string secondary,string back)
    {
        if(primary!=null) page.primary=UiFactory.Button(page.content,"PrimaryAction",primary,true);
        if(secondary!=null) page.secondary=UiFactory.Button(page.content,"SecondaryAction",secondary);
        if(back!=null) page.back=UiFactory.Button(page.content,"Back",back);
    }
    private static GameObject Save(GameObject root,string path)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null || prefab.GetComponentInChildren<PaperPage>(true) == null)
        {
            UiScreenComposer.Compose(root);
            prefab = PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }
    private static void SavePage(string name,string title,string description,string primary,string secondary,string back,bool modal)
    { var page=Page(null,name,title,description,modal); Actions(page,primary,secondary,back); Save(page.gameObject,Ui+name+".prefab"); }
    private static void BuildHelp()
    {
        var root=UiFactory.Rect(null,"Guidance"); UiFactory.Stretch(root);
        var presenter=root.gameObject.AddComponent<NightBriefingPresenter>();
        presenter.help=Page(root,"Help","How to play","Sound required.");
        presenter.pageCounter=UiFactory.Text(presenter.help.content,"PageCounter","1 / 3",24);
        presenter.lessonIllustration=Picture(presenter.help.content,"LessonPlate",Art("Tutorial/swipe-up-v01"),160);
        presenter.lessonPlates=new[]{Art("Tutorial/swipe-up-v01"),Art("Tutorial/hold-two-v01"),Art("Tutorial/hold-flashlight-v01")};
        presenter.musicExamples=new Button[4]; presenter.motifs=new AudioClip[4];
        string[] names={"Normal","Mother","Father","Shadow"};
        for(int i=0;i<4;i++)
        {
            presenter.musicExamples[i]=UiFactory.Button(presenter.help.content,names[i]+"MusicExample",names[i]);
            var cueIcon=UiFactory.Fill(presenter.musicExamples[i].transform,"PlayCue",Theme.lamplight);
            cueIcon.sprite=Art("UI/play-v01"); cueIcon.preserveAspect=true;
            cueIcon.rectTransform.anchorMin=cueIcon.rectTransform.anchorMax=new Vector2(.08f,.5f); cueIcon.rectTransform.sizeDelta=new Vector2(24,24);
            presenter.motifs[i]=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/"+names[i]+".wav");
        }
        Actions(presenter.help,"Next",null,"Back");
        presenter.help.gameObject.SetActive(false);
        Save(root.gameObject,Ui+"Guidance.prefab");
        // The existing Tutorial GUID now supplies the same paged, reachable help view.
        var tutorial=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Ui+"Guidance.prefab"));
        Save(tutorial,"Assets/Artwork/Prefabs/Tutorial.prefab");
    }
    private static void BuildBriefing()
    {
        var page=Page(null,"NightBriefing","Night briefing","Sound required. Listen to the music.");
        var columns=UiFactory.Rect(page.content,"BriefingColumns"); columns.gameObject.AddComponent<ResponsiveCards>().columnCount=2;
        var left=UiFactory.Stack(columns,"Objective",0,16); var right=UiFactory.Stack(columns,"Controls",0,16);
        page.description.transform.SetParent(left,false);
        page.illustration=Picture(left,"PhoneGameIllustration",Art("Minigames/fight-arena-v01"),180);
        UiFactory.Text(right,"Heading","The bedroom",32,true);
        page.gameObject.AddComponent<NightBriefingView>().controls=UiFactory.Text(right,"Controls","Hide the phone and listen.");
        Actions(page,"Start Night","Help",null); Save(page.gameObject,Ui+"NightBriefing.prefab");
    }
    private static void BuildPause()
    {
        var page=Page(null,"Pause","Paused","Take a breath. Resume gives you three seconds to restore your hold.");
        Actions(page,"Resume",null,"End Night");
        UiFactory.Button(page.content,"Settings","Settings"); UiFactory.Button(page.content,"Help","Help"); UiFactory.Button(page.content,"Retry","Retry Same Night");
        Save(page.gameObject,"Assets/Artwork/Prefabs/Pause.prefab");
    }
    private static void BuildMeta(bool gameplay)
    {
        string path = Ui + (gameplay ? "GameplayMetaViews" : "MetaViews") + ".prefab";
        var existing = AssetDatabase.LoadAssetAtPath<MetaMenuView>(path);
        if (existing != null && UnderTheCoversSlice.IsAuthored(existing.settings)) return;
        var root=UiFactory.Rect(null,gameplay ? "GameplayMetaViews" : "MetaViews"); UiFactory.Stretch(root);
        var view=root.gameObject.AddComponent<MetaMenuView>();
        view.settings=Page(root,"SettingsPanel","Settings","Sound is required: threat cues are music-only. Silent play has no equivalent warning.");
        view.musicValue=UiFactory.Text(view.settings.content,"MusicValue","Music volume / 100%"); view.music=UiFactory.Slider(view.settings.content,"MusicSlider");
        view.effectsValue=UiFactory.Text(view.settings.content,"EffectsValue","Effects volume / 100%"); view.effects=UiFactory.Slider(view.settings.content,"EffectsSlider");
        view.textScaleValue=UiFactory.Text(view.settings.content,"TextScaleValue","Menu text size / 100%"); view.textScale=UiFactory.Slider(view.settings.content,"TextScaleSlider");
        view.reducedMotion=UiFactory.Button(view.settings.content,"ReducedMotion","Reduced Motion / Off"); view.reducedMotionLabel=view.reducedMotion.GetComponentInChildren<TMP_Text>();
        view.reducedFlash=UiFactory.Button(view.settings.content,"ReducedFlash","Reduced Flash / Off"); view.reducedFlashLabel=view.reducedFlash.GetComponentInChildren<TMP_Text>();
        UiFactory.Text(view.settings.content,"SettingsNote","Preferences are stored on this device.\nSound is required. Music-only threat information, two-finger gestures and sustained holds remain accessibility limitations.",24);
        Actions(view.settings,null,null,gameplay ? "Back to Pause" : "Back"); view.settings.gameObject.SetActive(false);
        if (!gameplay)
        {
            view.home=Page(root,"Home","","One more game before the lights come on.",false);
            var bg=view.home.GetComponent<Image>(); bg.color=new Color(0,0,0,.45f);
            // Keep the doorway free; artwork and primary actions occupy the left side.
            var inset=(RectTransform)view.home.transform.GetChild(0); inset.anchorMax=new Vector2(.62f,1);
            var title=Picture(view.home.content,"IllustratedTitle",Art("Hoang/Title"),180); title.transform.SetSiblingIndex(1);
            view.home.title.gameObject.SetActive(false); view.home.status.text="Sound required";
            view.home.content.GetComponent<VerticalLayoutGroup>().spacing=8;
            view.play=UiFactory.Button(view.home.content,"PlayNightButton","Choose a night",true);
            view.choose=UiFactory.Button(view.home.content,"ChooseNightButton","Nights");
            var utility=UiFactory.Rect(view.home.content,"Utilities"); utility.gameObject.AddComponent<ResponsiveUtilities>();
            view.recordsAction=UiFactory.Button(utility,"RecordsButton","Records"); view.leaderboardAction=UiFactory.Button(utility,"LeaderboardButton","Leaderboard");
            view.settingsAction=UiFactory.Button(utility,"SettingsButton","Settings"); view.helpAction=UiFactory.Button(utility,"HelpButton","Help");
            view.chooseNight=Page(root,"ChooseNightPanel","Choose night","Three chapters. Keep the phone a secret until dawn.");
            var cards=UiFactory.Rect(view.chooseNight.content,"Chapters"); cards.gameObject.AddComponent<ResponsiveCards>();
            view.chapterActions=new Button[3]; view.chapterStatus=new TMP_Text[3]; view.chapterBests=new TMP_Text[3];
            for(int i=0;i<3;i++)
            {
                var card=UiFactory.Stack(cards,"Chapter"+(i+1),24,16); var surface=card.gameObject.AddComponent<Image>(); surface.sprite=Theme.panelSlice; surface.type=Image.Type.Sliced; surface.color=Theme.raised; surface.raycastTarget=false;
                Picture(card,"MinigameArt",Art("Minigames/"+GameTracks[i]),140);
                UiFactory.Text(card,"Night","NIGHT "+(i+1).ToString("00"),24).color=Theme.lamplight;
                UiFactory.Text(card,"ChapterTitle",NightBriefingPresenter.Titles[i],32,true);
                UiFactory.Text(card,"Minigame",NightBriefingPresenter.Games[i],28);
                UiFactory.Text(card,"Objective",NightBriefingPresenter.Objectives[i],24);
                var portraits=UiFactory.Row(card,"ThreatPortraits");
                for(int t=0;t<=i;t++) Picture(portraits,"Threat"+t,Art("Encounters/"+(t==0 ? "mother-idle-b-v01" : t==1 ? "father-inspect-v02" : "shadow-active-v02")),72);
                UiFactory.Text(card,"Threats",i==0 ? "Mother" : i==1 ? "Mother / Father" : "Mother / Father / Shadow",24);
                view.chapterStatus[i]=UiFactory.Text(card,"State","Available",24);
                view.chapterBests[i]=UiFactory.Text(card,"Best","No personal best yet",24);
                view.chapterActions[i]=UiFactory.Button(card,"Night"+(i+1)+"Button","Play Night "+(i+1),true);
            }
            Actions(view.chooseNight,null,null,"Back"); view.chooseNight.gameObject.SetActive(false);
            view.records=Page(root,"RecordsPanel","Records","Your campaign, saved on this device.");
            view.recordRows=UiFactory.Stack(view.records.content,"RecordRows"); Actions(view.records,null,null,"Back"); view.records.gameObject.SetActive(false);
            view.leaderboard=Page(root,"LeaderboardPanel","Leaderboard","Standard rules. Submission is optional; nothing uploads automatically.");
            var tabs=UiFactory.Row(view.leaderboard.content,"NightTabs"); view.nightTabs=new Button[3];
            for(int i=0;i<3;i++) view.nightTabs[i]=UiFactory.Button(tabs,"BoardNight"+(i+1)+"Button","Night "+(i+1));
            UiFactory.Text(view.leaderboard.content,"GuestHeading","Guest identity",32,true);
            view.nickname=UiFactory.Input(view.leaderboard.content,"NicknameInput"); view.register=UiFactory.Button(view.leaderboard.content,"RegisterButton","Register guest");
            view.nickname.GetComponent<UiKeyboardFocus>().formEnd=view.register.GetComponent<RectTransform>();
            view.guest=UiFactory.Text(view.leaderboard.content,"GuestStatus","");
            UiFactory.Text(view.leaderboard.content,"BoardHeading","Rankings",32,true);
            view.boardRows=UiFactory.Stack(view.leaderboard.content,"BoardRows");
            view.refresh=UiFactory.Button(view.leaderboard.content,"RefreshButton","Refresh");
            view.submit=UiFactory.Button(view.leaderboard.content,"SubmitButton","Submit selected victory",true);
            view.pendingRows=UiFactory.Stack(view.leaderboard.content,"PendingRows");
            view.deleteGuest=UiFactory.Button(view.leaderboard.content,"DeleteButton","Delete online guest");
            Actions(view.leaderboard,null,null,"Back"); view.leaderboard.gameObject.SetActive(false);
        }
        Save(root.gameObject,Ui+(gameplay ? "GameplayMetaViews" : "MetaViews")+".prefab");
    }
    private static void BuildResults()
    {
        for(int i=0;i<8;i++)
        {
            var rect=UiFactory.Stack(null,ResultNames[i]);
            string art=i<3 ? "Minigames/"+GameTracks[i] : i==3 ? "Encounters/mother-jumpscare-v01" : i==4 ? "Encounters/father-jumpscare-v01" : i==5 ? "Encounters/shadow-jumpscare-v01" : "Minigames/"+GameTracks[i==6 ? 1 : 2];
            Picture(rect,"OutcomeIllustration",Art(art),240);
            if(i<3) Picture(rect,"Panda",Art("Minigames/"+(i==0 ? "panda-defeated-v01" : i==1 ? "panda-airborne-v01" : "panda-lane-run-v01")),100);
            Save(rect.gameObject,"Assets/Artwork/Prefabs/Results/"+ResultNames[i]+".prefab");
        }
        var page=Page(null,"ResultShell","Night complete","",false);
        var result=page.gameObject.AddComponent<RunResultPresenter>(); result.view=page;
        page.title.fontSize=56; page.title.GetComponent<UiText>().baseSize=56;
        var columns=UiFactory.Rect(page.content,"ResultComposition"); columns.gameObject.AddComponent<ResponsiveCards>().columnCount=2;
        var summary=UiFactory.Stack(columns,"Summary",0,16); var artwork=UiFactory.Stack(columns,"Artwork",0,16);
        page.title.transform.SetParent(summary,false); page.description.transform.SetParent(summary,false); page.status.transform.SetParent(summary,false);
        result.variants=new GameObject[8];
        for(int i=0;i<8;i++)
        {
            result.variants[i]=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Artwork/Prefabs/Results/"+ResultNames[i]+".prefab"),artwork);
            result.variants[i].SetActive(false);
        }
        Actions(page,"Next Night",null,null);
        result.replay=UiFactory.Button(page.content,"Replay","Replay"); result.choose=UiFactory.Button(page.content,"ChooseNight","Nights");
        result.retrySave=UiFactory.Button(page.content,"RetrySave","Retry Save",true); result.help=UiFactory.Button(page.content,"Help","How to play"); result.submit=UiFactory.Button(page.content,"Submit","Submit victory");
        foreach(var action in new[]{page.primary,result.replay,result.choose,result.retrySave,result.help,result.submit}) action.transform.SetParent(summary,false);
        Save(page.gameObject,Ui+"ResultShell.prefab");
    }
    private static void BuildSharedControls()
    {
        var prompt=UiFactory.Stack(null,"PreparationPanel",16,4);
        prompt.anchorMin=prompt.anchorMax=new Vector2(.5f,1); prompt.pivot=new Vector2(.5f,1);
        prompt.anchoredPosition=new Vector2(0,-24); prompt.sizeDelta=new Vector2(360,216);
        prompt.GetComponent<VerticalLayoutGroup>().childAlignment=TextAnchor.UpperCenter;
        var preparation=prompt.gameObject.AddComponent<UiPreparationView>();
        preparation.heading=UiFactory.Text(prompt,"Heading","Get ready",26,true); preparation.heading.color=Theme.lamplight;
        preparation.count=UiFactory.Text(prompt,"Countdown","3",88,true);
        preparation.hint=UiFactory.Text(prompt,"Hint","Resume your hold",24); preparation.hint.color=Theme.agedPaper;
        foreach(var label in new[]{preparation.heading,preparation.count,preparation.hint})
        { label.alignment=TextAlignmentOptions.Center; label.GetComponent<UiText>().menuText=false; }
        Save(prompt.gameObject,Ui+"PreparationPanel.prefab");
        Save(UiFactory.Button(null,"PrimaryButton","Continue",true).gameObject,"Assets/UI/Prefabs/PrimaryButton.prefab");
        Save(UiFactory.Button(null,"SecondaryButton","Back").gameObject,"Assets/UI/Prefabs/SecondaryButton.prefab");
        Save(UiFactory.Slider(null,"Slider").gameObject,"Assets/UI/Prefabs/Slider.prefab");
        var row=UiFactory.Row(null,"ListRow"); UiFactory.Text(row,"Label","Label"); UiFactory.Text(row,"Value","Value"); Save(row.gameObject,"Assets/UI/Prefabs/ListRow.prefab");
        var status=UiFactory.Text(null,"Status","Pending",24); Save(status.gameObject,"Assets/UI/Prefabs/Status.prefab");
        var badge=UiFactory.Row(null,"NightStateBadges");
        foreach(var word in new[]{"Cleared","Available","Locked","Pending"}) UiFactory.Text(badge,word,word,24);
        Save(badge.gameObject,"Assets/Artwork/Prefabs/NightStateBadges.prefab");
    }
    public static void MigrateCurrentScene()
    {
        var scene=SceneManager.GetActiveScene(); bool gameplay=scene.name=="GameScene" || scene.name=="Night2Scene" || scene.name=="Night3Scene";
        bool title=scene.name=="TitleScene";
        if (gameplay)
        {
            var playerVisual=UnityEngine.Object.FindFirstObjectByType<PlayerVisualScript>();
            // World-space phone counters are rebuilt independently of the screen-space root.
            if(playerVisual!=null) foreach(var phoneCanvas in playerVisual.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.DestroyImmediate(phoneCanvas.gameObject);
        }
        var root=scene.GetRootGameObjects().Select(x=>x.GetComponent<Canvas>()).FirstOrDefault(x=>x!=null && x.renderMode!=RenderMode.WorldSpace);
        if(root==null) root=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
        foreach(var oldCanvas in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Canvas>(true)).Where(x=>x!=root && x.renderMode!=RenderMode.WorldSpace).ToArray())
            if(oldCanvas!=null) UnityEngine.Object.DestroyImmediate(oldCanvas.gameObject);
        root.name="Canvas"; root.renderMode=RenderMode.ScreenSpaceOverlay; root.sortingOrder=100;
        // Remove old view trees and their independent scalers, including inactive prefab instances.
        UiFactory.Clear(root.transform);
        foreach(var component in root.GetComponents<MonoBehaviour>())
            if(component is GameUiBinder || component is MetaMenuController || component is ShadowFlashlightHud || component is UiRoot) UnityEngine.Object.DestroyImmediate(component);
        var scaler=Ensure<CanvasScaler>(root.gameObject); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1280,720); scaler.matchWidthOrHeight=.5f;
        Ensure<GraphicRaycaster>(root.gameObject);
        if(!gameplay)
        {
            var backdrop=Picture(root.transform,"Bedroom",Art(title ? "Bedroom/bedroom-base-v02" : scene.name=="WinScene" ? "Bedroom/bedroom-dawn-v01" : "Bedroom/bedroom-base-v02"),-1);
            UiFactory.Stretch(backdrop.rectTransform);
            // Scene prototype renderers must not compete with the composed backdrop.
            foreach(var renderer in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SpriteRenderer>(true))) renderer.enabled=false;
        }
        var safe=UiFactory.Rect(root.transform,"SafeArea"); UiFactory.Stretch(safe);
        Ensure<UiRoot>(root.gameObject).safeArea=safe;
        var guidance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Ui+"Guidance.prefab"),safe);
        var help=guidance.GetComponent<NightBriefingPresenter>();
        help.gameArt=GameTracks.Select(name=>Art("Minigames/"+name)).ToArray();
        if(title || gameplay)
        {
            var views=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Ui+(gameplay ? "GameplayMetaViews" : "MetaViews")+".prefab"),safe);
            var meta=Ensure<MetaMenuController>(root.gameObject); meta.view=views.GetComponent<MetaMenuView>(); meta.guidance=help;
        }
        if(gameplay)
        {
            var binder=Ensure<GameUiBinder>(root.gameObject); binder.guidance=help;
            var blackout=UiFactory.Fill(root.transform,"ClosedEyes",Color.black); blackout.sprite=null; UiFactory.Stretch(blackout.rectTransform); blackout.gameObject.SetActive(false); binder.eyesOcclusion=blackout.gameObject;
            var pause= (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Artwork/Prefabs/Pause.prefab"),safe);
            binder.pause=pause.GetComponent<UiPageView>(); pause.SetActive(false);
            // Builder-time discovery is serialized; runtime never searches names.
            binder.settingsAction=pause.GetComponentsInChildren<Button>(true).First(x=>x.name=="Settings");
            binder.helpAction=pause.GetComponentsInChildren<Button>(true).First(x=>x.name=="Help");
            binder.retryAction=pause.GetComponentsInChildren<Button>(true).First(x=>x.name=="Retry");
            var briefing=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Ui+"NightBriefing.prefab"),safe);
            help.briefing=briefing.GetComponent<UiPageView>(); briefing.SetActive(false);
            var preparation=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Ui+"PreparationPanel.prefab"),safe);
            binder.preparation=preparation.GetComponent<UiPreparationView>(); preparation.SetActive(false);
            binder.pauseAction=UiFactory.Button(safe,"PauseHud","Pause");
            var rect=binder.pauseAction.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=new Vector2(0,1); rect.pivot=new Vector2(0,1); rect.anchoredPosition=new Vector2(24,-24); rect.sizeDelta=new Vector2(144,88);
            ConfigureGameplay(root.gameObject,safe);
            blackout.transform.SetSiblingIndex(Mathf.Max(0, safe.GetSiblingIndex()));
            if (root.GetComponent<MetaMenuController>() != null) root.GetComponent<MetaMenuController>().view.transform.SetAsLastSibling();
            pause.transform.SetAsLastSibling(); briefing.transform.SetAsLastSibling();
            binder.preparation.transform.SetAsLastSibling(); binder.pauseAction.transform.SetAsLastSibling();
        }
        else if(!title)
        {
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Ui+"ResultShell.prefab"),safe);
            instance.GetComponent<RunResultPresenter>().guidance=help;
        }
        // Help is the topmost authored layer; open it over briefing/pause/settings.
        guidance.transform.SetAsLastSibling();
        foreach(var canvas in root.GetComponentsInChildren<Canvas>(true).Where(x=>x!=root).ToArray())
        {
            var childScaler=canvas.GetComponent<CanvasScaler>(); if(childScaler!=null) UnityEngine.Object.DestroyImmediate(childScaler);
            var raycaster=canvas.GetComponent<GraphicRaycaster>(); if(raycaster!=null) UnityEngine.Object.DestroyImmediate(raycaster);
        }
        var cameraData=Camera.main.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        if(cameraData!=null) cameraData.renderPostProcessing=false;
        foreach(var volume in UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsInactive.Include,FindObjectsSortMode.None)) volume.enabled=false;
        UiScreenComposer.Compose(root.gameObject);
        EditorSceneManager.MarkSceneDirty(scene);
    }
    private static void ConfigureGameplay(GameObject canvas,RectTransform safe)
    {
        var visual=UnityEngine.Object.FindFirstObjectByType<PlayerVisualScript>();
        var screen=visual.transform.Find("Screen"); var bg=screen.Find("GameBg").GetComponent<SpriteRenderer>();
        var surface=Ensure<PhoneScreenSurface>(screen.gameObject);
        // Glass measured in the original Phone sprite's local coordinates, excluding bezel/art margins.
        surface.center=new Vector2(-.45f,2.1f); surface.size=new Vector2(23.3f,9.9f); surface.cornerRadius=.12f;
        bg.transform.localPosition=surface.center;
        bg.transform.localScale=new Vector3(surface.size.x/bg.sprite.bounds.size.x,surface.size.y/bg.sprite.bounds.size.y,1);
        SetRef(visual,"phoneSurface",surface);
        if(visual.GetComponent<Animator>()!=null) visual.GetComponent<Animator>().enabled=false;
        visual.transform.localPosition=visual.hiddenPosition; visual.transform.localRotation=Quaternion.identity;
        var maskObject=screen.Find("PhoneMask"); if(maskObject==null) maskObject=new GameObject("PhoneMask").transform;
        maskObject.SetParent(screen,false); maskObject.localPosition=surface.center;
        var mask=Ensure<SpriteMask>(maskObject.gameObject); mask.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Icons/phone-mask.png");
        maskObject.localScale=new Vector3(surface.size.x/mask.sprite.bounds.size.x,surface.size.y/mask.sprite.bounds.size.y,1);
        mask.isCustomRangeActive=true; mask.backSortingOrder=59; mask.frontSortingOrder=70;
        foreach(var renderer in screen.GetComponentsInChildren<SpriteRenderer>(true))
        {
            renderer.sortingLayerName="Default";
            renderer.sortingOrder=renderer.name=="GameBg" ? 60 : renderer.name=="HealthBar" ? 69 : renderer.name.Contains("Track") ? 61 : renderer.name.Contains("Guides") ? 62 : 65;
            renderer.maskInteraction=SpriteMaskInteraction.VisibleInsideMask;
        }
        visual.GetComponent<SpriteRenderer>().sortingLayerName="Default";
        visual.GetComponent<SpriteRenderer>().sortingOrder=71;
        visual.GetComponent<SpriteRenderer>().color=new Color(.65f,.61f,.54f,1);
        var off=visual.transform.Find("ScreenOff"); if(off!=null) { off.GetComponent<SpriteRenderer>().sortingLayerName="Default"; off.GetComponent<SpriteRenderer>().sortingOrder=60; }
        screen.Find("Game").GetComponent<SpriteRenderer>().enabled=false;
        var health=screen.Find("HealthBar").GetComponent<SpriteRenderer>();
        bool fight=sceneNight()==1;
        if(!fight)
        {
            health.enabled=false;
            foreach(string name in new[]{"Rabbit","Panda","Impact"}) { var child=screen.Find(name); if(child!=null) UnityEngine.Object.DestroyImmediate(child.gameObject); }
            var feedback=visual.GetComponent<FightPandaFeedback>(); if(feedback!=null) UnityEngine.Object.DestroyImmediate(feedback);
        }
        if(fight)
        {
            bg.sprite=Art("Minigames/fight-arena-v01"); bg.transform.localScale=new Vector3(surface.size.x/bg.sprite.bounds.size.x,surface.size.y/bg.sprite.bounds.size.y,1);
            screen.Find("Game").GetComponent<SpriteRenderer>().enabled=false;
            CreatePhoneSprite(screen,"Rabbit",Art("Minigames/rabbit-idle-v01"),surface.center+new Vector2(-surface.size.x*.22f,-surface.size.y*.08f),surface.size.y*.6f,65);
            CreatePhoneSprite(screen,"Panda",Art("Minigames/panda-grounded-v01"),surface.center+new Vector2(surface.size.x*.22f,-surface.size.y*.08f),surface.size.y*.6f,65);
            CreatePhoneSprite(screen,"Impact",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Icons/impact.png"),surface.center+new Vector2(surface.size.x*.1f,0),surface.size.y*.25f,68);
            var feedback=Ensure<FightPandaFeedback>(visual.gameObject);
            feedback.rabbit=screen.Find("Rabbit").GetComponent<SpriteRenderer>(); feedback.panda=screen.Find("Panda").GetComponent<SpriteRenderer>();
            feedback.idle=Art("Minigames/rabbit-idle-v01"); feedback.strike=Art("Minigames/rabbit-strike-v01");
            feedback.normal=Art("Minigames/panda-grounded-v01"); feedback.hurt=Art("Minigames/panda-hurt-v01"); feedback.impact=screen.Find("Impact").GetComponent<SpriteRenderer>(); feedback.impact.enabled=false;
        }
        ConfigurePhoneGame(screen,surface);
        // Phone games are flat ink artwork; room lights must not wash the paper and obstacles out.
        foreach(var renderer in screen.GetComponentsInChildren<SpriteRenderer>(true)) renderer.sharedMaterial=bg.sharedMaterial;
        // World-space counters share the authored glass transform, never the room HUD.
        var existing=screen.Find("PhoneHeader"); if(existing!=null) UnityEngine.Object.DestroyImmediate(existing.gameObject);
        var header=new GameObject("PhoneHeader",typeof(RectTransform),typeof(Canvas)); header.transform.SetParent(screen,false);
        var headerCanvas=header.GetComponent<Canvas>(); headerCanvas.renderMode=RenderMode.WorldSpace; headerCanvas.sortingOrder=69;
        var headerRect=header.GetComponent<RectTransform>(); headerRect.sizeDelta=new Vector2(560,56);
        headerRect.localScale=Vector3.one*(surface.size.x/600); headerRect.localPosition=new Vector3(surface.center.x,surface.center.y+surface.size.y*.31f,0);
        var paper=UiFactory.Fill(header.transform,"Paper",Theme.paper); paper.sprite=null; UiFactory.Stretch(paper.rectTransform);
        var counter=UiFactory.Text(header.transform,"Counter","Panda / 60 HP",26); counter.color=Theme.ink; counter.GetComponent<UiText>().menuText=false;
        UiFactory.Stretch(counter.rectTransform); counter.rectTransform.anchorMax=new Vector2(.65f,1); counter.rectTransform.offsetMin=new Vector2(16,0); counter.rectTransform.offsetMax=new Vector2(-8,0); counter.alignment=TextAlignmentOptions.MidlineLeft;
        var readiness=UiFactory.Text(header.transform,"Readiness","Ready",24); readiness.color=Theme.ink; readiness.GetComponent<UiText>().menuText=false;
        UiFactory.Stretch(readiness.rectTransform); readiness.rectTransform.anchorMin=new Vector2(.65f,0); readiness.rectTransform.offsetMin=new Vector2(0,0); readiness.rectTransform.offsetMax=new Vector2(-16,0); readiness.alignment=TextAlignmentOptions.MidlineRight;
        // The phone has its own physical scale; disable menu density metrics on world text.
        counter.GetComponent<UiText>().enabled=false; readiness.GetComponent<UiText>().enabled=false;
        if(fight)
        {
            health.transform.localScale=new Vector3(surface.size.x*.35f,.12f,1);
            health.transform.localPosition=new Vector3(surface.center.x-surface.size.x*.27f,surface.center.y+surface.size.y*.20f,0);
            health.color=Theme.error; health.enabled=true;
        }
        var hud=Ensure<NightHudPresenter>(canvas); hud.counter=counter; hud.readiness=readiness; hud.health=fight ? health : null;
        if(sceneNight()==3)
        {
            var flashlight=UiFactory.Button(safe,"FlashlightHud","Light"); flashlight.gameObject.AddComponent<FlashlightButton>();
            var rect=flashlight.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=new Vector2(1,1); rect.pivot=new Vector2(1,1); rect.anchoredPosition=new Vector2(-24,-24); rect.sizeDelta=new Vector2(260,88);
            flashlight.GetComponent<Image>().color=new Color(.07f,.067f,.059f,.94f);
            var icon=UiFactory.Fill(flashlight.transform,"FlashlightIcon",Theme.lamplight); icon.sprite=Art("UI/flashlight-v01"); icon.preserveAspect=true;
            icon.rectTransform.anchorMin=icon.rectTransform.anchorMax=new Vector2(0,.5f); icon.rectTransform.anchoredPosition=new Vector2(26,0); icon.rectTransform.sizeDelta=new Vector2(28,28);
            flashlight.GetComponentInChildren<TMP_Text>().rectTransform.offsetMin=new Vector2(46,4);
            hud.flashlightLabel=flashlight.GetComponentInChildren<TMP_Text>();
            SetRef(Ensure<ShadowFlashlightHud>(canvas),"flashlightButton",flashlight.gameObject); flashlight.gameObject.SetActive(false);
        }
        // Remove duplicate phone-light bindings introduced by the original builder.
        foreach(var renderer in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            var bindings=renderer.GetComponents<PhoneLightBinding>();
            for(int i=1;i<bindings.Length;i++) UnityEngine.Object.DestroyImmediate(bindings[i]);
        }
        var audio=UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>();
        if(audio!=null)
        {
            audio.normalMusic=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/Normal.wav"); audio.motherMusic=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/Mother.wav");
            audio.fatherMusic=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/Father.wav"); audio.shadowMusic=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/Shadow.wav");
        }
        Ensure<GameplayViewport>(Camera.main.gameObject);
        var parent=UnityEngine.Object.FindFirstObjectByType<ParentVisualScript>(); if(parent!=null) foreach(var renderer in parent.GetComponentsInChildren<SpriteRenderer>(true)) renderer.enabled=false;
        var presentation=Ensure<ThreatPresentation>(UnityEngine.Object.FindFirstObjectByType<ThreatDirector>().gameObject);
        var actor=GameObject.Find("ThreatActor"); if(actor==null) actor=new GameObject("ThreatActor",typeof(SpriteRenderer));
        presentation.target=actor.GetComponent<SpriteRenderer>(); presentation.target.sortingOrder=10; presentation.target.enabled=false;
        actor.transform.position=new Vector3(6.5f,.1f,0); actor.transform.localScale=Vector3.one*.3f;
        presentation.mother=Art("Encounters/mother-idle-b-v01"); presentation.father=Art("Encounters/father-inspect-v02");
        presentation.fatherDeparture=Art("Encounters/father-fake-departure-v01"); presentation.fatherRecheck=Art("Encounters/father-recheck-v01"); presentation.shadow=Art("Encounters/shadow-active-v02");
        presentation.motherDefeat=Art("Encounters/mother-jumpscare-v01"); presentation.fatherDefeat=Art("Encounters/father-jumpscare-v01"); presentation.shadowDefeat=Art("Encounters/shadow-jumpscare-v01");
        var manager=UnityEngine.Object.FindFirstObjectByType<NightController>(); SetRef(manager,"tutorialUI",null);
        Ensure<LifecycleGuard>(manager.gameObject);
        var defeat=Ensure<DefeatPresentation>(canvas);
        var overlay=Page(safe,"DefeatSequence","Caught","",false); overlay.description.gameObject.SetActive(false); overlay.status.gameObject.SetActive(false);
        defeat.heading=overlay.title; defeat.overlay=overlay.gameObject; defeat.variants=new GameObject[5];
        for(int i=0;i<5;i++)
        {
            defeat.variants[i]=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Artwork/Prefabs/Results/"+ResultNames[i+3]+".prefab"),overlay.content);
            defeat.variants[i].SetActive(false);
        }
        overlay.gameObject.SetActive(false);
        // Full-viewport occlusion is provided by the UI; old moving eyelid sprites cannot cover Pause.
        var eyes=UnityEngine.Object.FindFirstObjectByType<CameraManagerScript>();
        if(eyes!=null) foreach(var renderer in eyes.GetComponentsInChildren<SpriteRenderer>(true)) renderer.enabled=false;
    }
    private static void ConfigurePhoneGame(Transform screen,PhoneScreenSurface surface)
    {
        Vector2 center=surface.center,size=surface.size;
        foreach(string name in new[]{"JumpTrack","LaneTrack","LaneGuides"})
        {
            var child=screen.Find(name); if(child==null) continue;
            var sprite=child.GetComponent<SpriteRenderer>().sprite;
            child.localPosition=center; child.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);
        }
        if(sceneNight()==2)
        {
            var panda=screen.Find("JumpPanda"); var rock=screen.Find("JumpObstacle");
            Vector3 ground=new Vector3(center.x-size.x*.22f,center.y-size.y*.22f,0);
            Vector3 start=new Vector3(center.x+size.x*.44f,ground.y-size.y*.07f,0);
            Vector3 end=new Vector3(ground.x,start.y,0);
            panda.localPosition=ground; panda.localScale=Vector3.one*(size.y*.3f/panda.GetComponent<SpriteRenderer>().sprite.bounds.size.y);
            rock.localPosition=start; rock.localScale=Vector3.one*(size.y*.16f/rock.GetComponent<SpriteRenderer>().sprite.bounds.size.y);
            var data=new SerializedObject(UnityEngine.Object.FindFirstObjectByType<JumpingPandaHost>());
            data.FindProperty("pandaGroundPosition").vector3Value=ground; data.FindProperty("pandaAirPosition").vector3Value=ground+Vector3.up*size.y*.24f;
            data.FindProperty("obstacleStartPosition").vector3Value=start; data.FindProperty("obstacleEndPosition").vector3Value=end;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        if(sceneNight()==3)
        {
            var panda=screen.Find("LanePanda"); var rock=screen.Find("LaneObstacle");
            float y=center.y-size.y*.22f;
            var data=new SerializedObject(UnityEngine.Object.FindFirstObjectByType<LaneRunnerHost>());
            var positions=data.FindProperty("lanePositions"); positions.arraySize=3;
            for(int i=0;i<3;i++) positions.GetArrayElementAtIndex(i).vector3Value=new Vector3(center.x+(i-1)*size.x*.25f,y,0);
            data.FindProperty("obstacleStartY").floatValue=center.y+size.y*.5f; data.FindProperty("obstacleEndY").floatValue=y;
            panda.localPosition=new Vector3(center.x,y,0); panda.localScale=Vector3.one*(size.y*.3f/panda.GetComponent<SpriteRenderer>().sprite.bounds.size.y);
            rock.localScale=Vector3.one*(size.y*.16f/rock.GetComponent<SpriteRenderer>().sprite.bounds.size.y);
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
    private static int sceneNight() => SceneManager.GetActiveScene().name=="Night2Scene" ? 2 : SceneManager.GetActiveScene().name=="Night3Scene" ? 3 : 1;
    private static void CreatePhoneSprite(Transform parent,string name,Sprite sprite,Vector2 position,float height,int order)
    {
        var child=parent.Find(name); if(child==null) child=new GameObject(name).transform; child.SetParent(parent,false);
        var renderer=Ensure<SpriteRenderer>(child.gameObject); renderer.sprite=sprite; renderer.sortingOrder=order; renderer.maskInteraction=SpriteMaskInteraction.VisibleInsideMask;
        child.localPosition=position; child.localScale=Vector3.one*(height/sprite.bounds.size.y);
    }
}
