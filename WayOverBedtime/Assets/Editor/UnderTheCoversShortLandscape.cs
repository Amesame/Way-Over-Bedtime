using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using WayOverBedtime.Data;

public static partial class UnderTheCoversExpansion
{
    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author short landscape pages")]
    public static void AuthorShortLandscape()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        foreach (var prefab in new[] { "MetaViews", "GameplayMetaViews" })
            Edit(Runtime + prefab + ".prefab", root =>
            {
                var view = root.GetComponent<MetaMenuView>();
                ShortSettings(view);
                if (view.home == null) return;
                ShortHome(view);
                ShortJournals(view);
                var chapters = new ShortPage(view.chooseNight);
                foreach (var best in view.chapterBests)
                    chapters.Enlarged(best, new Rect(.39f,.748f,.60f,.25f));
                chapters.Save();
            });

        Edit(Runtime + "Guidance.prefab", root =>
        {
            var guide = root.GetComponent<NightBriefingPresenter>();
            var help = new ShortPage(guide.help);
            help.Enlarged(guide.pageCounter,new Rect(.34f,.015f,.32f,.97f));
            help.Enlarged(guide.musicExamples[1],new Rect(.285f,.68f,.35f,.31f));
            help.Enlarged(guide.musicExamples[2],new Rect(.65f,.68f,.35f,.31f));
            help.Save();
        });
        Edit(Runtime + "ResultShell.prefab", root =>
        {
            var result = root.GetComponent<RunResultPresenter>();
            var page = result.view;
            var layout = new ShortPage(page);
            layout.Enlarged(Descendant(page,"Header"),new Rect(.035f,.012f,.91f,.18f));
            layout.Enlarged(page.kicker,new Rect(0,0,.30f,1));
            layout.Enlarged(page.title,new Rect(.294f,0,.706f,1));
            layout.Enlarged(page.content,new Rect(.052f,.184f,.57f,.580f));
            layout.Enlarged(result.scorePaper.transform,new Rect(.014f,.004f,.64f,.771f));
            layout.Enlarged(page.primary.transform.parent,new Rect(.01f,.801f,.98f,.19f));
            layout.Enlarged(page.primary,new Rect(.005f,0,.254f,1));
            layout.Enlarged(result.choose,new Rect(.268f,0,.178f,1));
            foreach (var action in new[]{result.help,result.replay})
                layout.Enlarged(action,new Rect(.457f,0,.265f,1));
            foreach (var action in new[]{result.retrySave,result.submit})
                layout.Enlarged(action,new Rect(.732f,0,.264f,1));
            layout.Save();
        });
        AssetDatabase.SaveAssets();
    }

    // Every override has a normal and enlarged base rule. Re-entering a taller
    // viewport or opening the keyboard restores the original serialized anchors.
    private sealed class ShortPage
    {
        private readonly UiAdaptivePage adaptive;
        private readonly List<UiAdaptivePage.Region> overrides = new List<UiAdaptivePage.Region>();
        public ShortPage(UiPageView page) { adaptive = page.GetComponent<UiAdaptivePage>(); }
        public void Save() { adaptive.shortLandscape = overrides.ToArray(); }

        private static Vector4 Anchors(Rect box) => new Vector4(box.x,1-box.yMax,box.width,box.height);

        private void Add(Component target, Rect? normal, Rect enlarged)
        {
            var rect = (RectTransform)target.transform;
            int index = Array.FindLastIndex(adaptive.regions, item => item.rect == rect);
            if (index < 0)
            {
                var span = rect.anchorMax - rect.anchorMin;
                var anchor = new Vector4(rect.anchorMin.x,rect.anchorMin.y,span.x,span.y);
                index = adaptive.regions.Length;
                Array.Resize(ref adaptive.regions,index + 1);
                adaptive.regions[index] = new UiAdaptivePage.Region { rect=rect, normal=anchor, large=anchor };
            }
            var region = adaptive.regions[index];
            if (normal.HasValue) region.normal = Anchors(normal.Value);
            region.large = Anchors(enlarged);
            overrides.Add(region);
        }

        public void Place(Component target, Rect normal, Rect? enlarged = null) => Add(target,normal,enlarged ?? normal);
        public void Enlarged(Component target, Rect enlarged) => Add(target,null,enlarged);
    }

    private static void ShortHome(MetaMenuView view)
    {
        var page = view.home;
        var layout = new ShortPage(page);
        layout.Place(Descendant(page,"IllustratedTitle"),new Rect(.07f,.008f,.39f,.31f),new Rect(.055f,0,.38f,.195f));
        layout.Place(view.play,new Rect(.086f,.318f,.325f,.16f),new Rect(.065f,.195f,.49f,.166f));
        layout.Place(view.choose,new Rect(.106f,.503f,.286f,.148f),new Rect(.08f,.37f,.43f,.165f));
        layout.Place(Descendant(page,"SoundRequirement"),new Rect(.192f,.659f,.38f,.112f),new Rect(.129f,.531f,.56f,.15f));
        layout.Place(Descendant(page,"AudioRequired"),new Rect(.15f,.677f,.036f,.064f),new Rect(.071f,.552f,.046f,.084f));
        var links = new[] {view.recordsAction,view.leaderboardAction,view.settingsAction,view.helpAction};
        for (int i=0;i<links.Length;i++)
            layout.Enlarged(links[i],new Rect(.06f + i%2*.48f,.663f + i/2*.17f,.45f,.165f));
        layout.Save();
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author sound mix")]
    public static void AuthorSoundMix()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        foreach (var prefab in new[] { "MetaViews", "GameplayMetaViews" })
            Edit(Runtime + prefab + ".prefab", root => ShortSettings(root.GetComponent<MetaMenuView>()));
        AssetDatabase.SaveAssets();
    }

    private static void SoundMix(MetaMenuView view, UiSectionTabs tabs, ShortPage layout)
    {
        var page = view.settings;
        if (tabs.sections.Length == 2)
        {
            var mix = new GameObject("SoundMix", typeof(RectTransform));
            mix.transform.SetParent(tabs.sections[0].transform.parent, false);
            UnderTheCoversSlice.Box((RectTransform)mix.transform, new Rect(0,0,1,1));
            var tab = UnityEngine.Object.Instantiate(tabs.buttons[1], tabs.transform, false);
            tab.name = "MixTab";
            tab.GetComponentInChildren<TMP_Text>(true).text = "Mix";
            Array.Resize(ref tabs.buttons, 3);
            Array.Resize(ref tabs.sections, 3);
            Array.Resize(ref tabs.paperTabs, 3);
            tabs.buttons[2] = tab;
            tabs.paperTabs[2] = tab.GetComponent<PaperControl>();
            tabs.sections[2] = mix;
            var defaults = PreferencesData.DefaultSoundMix();
            view.mixSliders = new Slider[defaults.Length];
            view.mixValues = new TMP_Text[defaults.Length];
            var caption = Descendant(page, "MusicValueCaption").GetComponent<TMP_Text>();
            for (int i = 0; i < defaults.Length; i++)
            {
                string name = ((MixChannel)i).ToString();
                var label = UnityEngine.Object.Instantiate(caption, mix.transform, false);
                label.name = name + "Caption";
                label.text = name;
                var value = UnityEngine.Object.Instantiate(view.musicValue, mix.transform, false);
                value.name = name + "Value";
                value.text = Mathf.RoundToInt(defaults[i] * 100) + "%";
                view.mixValues[i] = value;
                var slider = UnityEngine.Object.Instantiate(view.music, mix.transform, false);
                slider.name = name + "Slider";
                slider.SetValueWithoutNotify(defaults[i]);
                view.mixSliders[i] = slider;
            }
            mix.SetActive(false);
        }
        if (view.mixPreview == null)
        {
            view.mixPreview = tabs.sections[2].AddComponent<AudioSource>();
            view.mixPreview.playOnAwake = false;
            view.mixClips = new[] {
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ReClaimed.mp3"),
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/Mother.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/Father.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/UI/Audio/Shadow.wav")
            };
        }
        // Keep Display's existing tab index for saved routes and authoring tools.
        var tabOrder = new[] { tabs.buttons[0], tabs.buttons[2], tabs.buttons[1] };
        for (int i = 0; i < tabOrder.Length; i++)
        {
            tabOrder[i].transform.SetSiblingIndex(i);
            UnderTheCoversSlice.Box((RectTransform)tabOrder[i].transform, new Rect(i / 3f,0,.327f,1));
        }
        PlaceRegion(page, tabs, new Rect(.239f,.215f,.554f,.11f), new Rect(.208f,.207f,.604f,.131f));
        layout.Place(tabs, new Rect(.443f,.044f,.416f,.16f), new Rect(.408f,.038f,.487f,.166f));
        for (int i = 0; i < view.mixSliders.Length; i++)
        {
            float x = i % 2 == 0 ? .193f : .53f;
            float y = .355f + i / 2 * .209f;
            float shortY = .223f + i / 2 * .314f;
            var label = Descendant(tabs.sections[2].transform, ((MixChannel)i) + "Caption");
            void Position(Component part, Rect normal, Rect compact)
            {
                PlaceRegion(page, part, normal);
                layout.Place(part, compact);
            }
            view.mixValues[i].textWrappingMode = TextWrappingModes.NoWrap;
            Position(label, new Rect(x,y-.01f,.185f,.13f), new Rect(x,shortY,.185f,.152f));
            Position(view.mixValues[i], new Rect(x+.16f,y-.01f,.149f,.13f), new Rect(x+.16f,shortY,.149f,.152f));
            Position(view.mixSliders[i], new Rect(x,y+.108f,.309f,.1f), new Rect(x,shortY+.151f,.309f,.13f));
        }
    }

    private static void ShortSettings(MetaMenuView view)
    {
        var page = view.settings;
        var layout = new ShortPage(page);
        var tabs = page.GetComponentInChildren<UiSectionTabs>(true);
        layout.Place(page.title,new Rect(.175f,.035f,.25f,.17f));
        SoundMix(view, tabs, layout);
        layout.Place(Descendant(page,"PencilRule"),new Rect(.23f,.211f,.59f,.012f));
        layout.Place(page.back,new Rect(.022f,.824f,.182f,.173f));
        layout.Place(page.status,new Rect(.28f,.826f,.55f,.17f));
        void Slider(Component control,TMP_Text value,float y)
        {
            layout.Place(Descendant(page,value.name+"Caption"),new Rect(.29f,y,.36f,.153f));
            layout.Place(value,new Rect(.65f,y,.15f,.153f));
            layout.Place(control,new Rect(.295f,y+.151f,.50f,.118f));
        }
        Slider(view.music,view.musicValue,.235f);
        Slider(view.effects,view.effectsValue,.54f);
        Slider(view.textScale,view.textScaleValue,.191f);
        layout.Place(Descendant(page,"MusicMark"),new Rect(.207f,.244f,.065f,.13f));
        layout.Place(Descendant(page,"EffectsMark"),new Rect(.207f,.553f,.065f,.13f));
        layout.Place(view.reducedMotion,new Rect(.23f,.493f,.58f,.165f));
        layout.Place(view.reducedFlash,new Rect(.23f,.669f,.58f,.165f));
        layout.Save();
    }

    private static void ShortJournals(MetaMenuView view)
    {
        ShortPage Spread(UiPageView page)
        {
            var layout = new ShortPage(page);
            var tabs = page.GetComponentInChildren<UiSectionTabs>(true);
            layout.Enlarged(Descendant(page,"Header"),new Rect(.012f,.005f,.24f,.174f));
            layout.Enlarged(tabs,new Rect(.253f,.005f,.744f,.174f));
            foreach (var tab in tabs.buttons)
            {
                layout.Enlarged(Descendant(tab,"TabStock"),new Rect(.018f,0,.964f,1));
                layout.Enlarged(Descendant(tab,"SelectedPaper"),new Rect(.018f,0,.964f,1));
            }
            layout.Enlarged(Descendant(page,"HandRuledHeader"),new Rect(.04f,.187f,.92f,.006f));
            layout.Enlarged(page.content,new Rect(.028f,.21f,.944f,.578f));
            return layout;
        }
        var records = Spread(view.records);
        foreach (var entry in view.campaignViews)
        {
            records.Enlarged(Descendant(entry,"NightNumber"),new Rect(.24f,0,.74f,.28f));
            records.Enlarged(entry.chapterTitle,new Rect(.24f,.29f,.75f,.32f));
            records.Enlarged(entry.stateIcon,new Rect(.20f,.65f,.042f,.24f));
            records.Enlarged(entry.state,new Rect(.25f,.63f,.32f,.33f));
            records.Enlarged(entry.best,new Rect(.59f,.63f,.40f,.33f));
        }
        records.Enlarged(view.records.GetComponentInChildren<UiEntryPager>(true),new Rect(.25f,1.05f,.75f,.308f));
        for (int i=0;i<view.badgeStamps.Length;i++)
        {
            var card = view.badgeStamps[i].transform.parent;
            records.Enlarged(card,new Rect(.005f,.27f + i*.36f,.99f,.35f));
            records.Enlarged(Descendant(card,"BadgeTitle"),new Rect(.12f,0,.27f,1));
            records.Enlarged(view.badgeStates[i],new Rect(.40f,0,.60f,1));
        }
        records.Enlarged(view.achievements,new Rect(.01f,0,.98f,.27f));
        records.Save();
        var board = Spread(view.leaderboard);
        var sections = view.boardTabs.buttons;
        board.Enlarged(sections[0],new Rect(0,0,.30f,.98f));
        board.Enlarged(sections[1],new Rect(.307f,0,.30f,.98f));
        board.Enlarged(sections[2],new Rect(.614f,0,.386f,.98f));
        board.Enlarged(view.nickname,new Rect(0,.56f,.565f,.395f));
        board.Enlarged(view.register,new Rect(.58f,.56f,.42f,.395f));
        board.Enlarged(view.deleteGuest,new Rect(.015f,.56f,.64f,.395f));
        foreach (var action in new[] {view.refresh,view.submit})
            board.Enlarged(action,new Rect(.65f,1.05f,.35f,.308f));
        board.Save();
    }
}
