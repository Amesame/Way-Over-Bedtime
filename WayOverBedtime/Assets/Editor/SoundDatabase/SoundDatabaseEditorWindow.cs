using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using WayOverBedtime.Audio;

namespace WayOverBedtime.EditorTools
{
    public sealed class SoundDatabaseEditorWindow : EditorWindow
    {
        private const string UxmlPath = "Assets/Editor/SoundDatabase/SoundDatabaseEditorWindow.uxml";
        private const string HiddenClass = "hidden";
        private const string TabActiveClass = "category-tab-active";
        private const string DropHintActiveClass = "drop-hint-active";

        private SoundDatabase database;
        private SoundEntry selectedEntry;
        private SoundCategory? activeCategoryFilter;
        private string searchQuery = string.Empty;
        private readonly List<SoundEntry> filteredEntries = new List<SoundEntry>();
        private bool suppressCallbacks;

        private ObjectField databaseField;
        private Button syncDefaultsButton;
        private Button addSoundButton;
        private Button createDatabaseButton;

        private Button tabAll;
        private Button tabSfx;
        private Button tabMusic;
        private Button tabAmbience;
        private Button tabPhone;
        private ToolbarSearchField searchField;
        private Label countLabel;

        private VisualElement emptyDatabaseState;
        private TwoPaneSplitView splitView;
        private VisualElement leftPane;
        private ListView soundList;
        private Label dropHint;

        private VisualElement noSelectionState;
        private ScrollView detailsScroll;
        private Label detailsCategoryBadge;
        private Label detailsTitle;
        private Button duplicateButton;
        private Button deleteButton;

        private TextField idField;
        private Label idWarning;
        private TextField displayNameField;
        private EnumField categoryField;

        private ObjectField clipField;
        private Label clipMetaLabel;
        private Button playPreviewButton;
        private Button stopPreviewButton;

        private Slider volumeSlider;
        private Label volumeValueLabel;
        private Slider pitchSlider;
        private Label pitchValueLabel;
        private Toggle loopToggle;
        private Toggle randomizePitchToggle;
        private VisualElement pitchVarianceRow;
        private Slider pitchVarianceSlider;
        private Label pitchVarianceValueLabel;

        private Label usageSnippetLabel;
        private Button copySnippetButton;

        private GameObject previewHost;
        private AudioSource previewSource;

        [MenuItem("Tools/Way Over Bedtime/Sound Database Editor")]
        [MenuItem("Window/Audio/Sound Database Editor")]
        public static void OpenWindow()
        {
            SoundDatabaseEditorWindow window = GetWindow<SoundDatabaseEditorWindow>();
            window.titleContent = new GUIContent("Sound Database");
            window.minSize = new Vector2(680f, 440f);
            window.Show();
        }

        public static void OpenWindow(SoundDatabase targetDatabase)
        {
            SoundDatabaseEditorWindow window = GetWindow<SoundDatabaseEditorWindow>();
            window.titleContent = new GUIContent("Sound Database");
            window.minSize = new Vector2(680f, 440f);
            if (targetDatabase != null)
            {
                window.SetDatabase(targetDatabase);
            }
            window.Show();
        }

        private void OnEnable()
        {
            Undo.undoRedoPerformed += HandleUndoRedo;
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= HandleUndoRedo;
            DestroyPreviewHost();
        }

        public void CreateGUI()
        {
            VisualTreeAsset visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            if (visualTree == null)
            {
                rootVisualElement.Add(new Label($"Missing UXML asset at {UxmlPath}"));
                return;
            }

            visualTree.CloneTree(rootVisualElement);
            BindElements();
            RegisterCallbacks();

            if (database == null)
            {
                database = SoundDatabaseAssetUtility.LoadOrFindDefault();
            }

            suppressCallbacks = true;
            databaseField.value = database;
            suppressCallbacks = false;

            RefreshAll();
        }

        private void BindElements()
        {
            VisualElement root = rootVisualElement;

            databaseField = root.Q<ObjectField>("databaseField");
            databaseField.objectType = typeof(SoundDatabase);
            databaseField.allowSceneObjects = false;

            syncDefaultsButton = root.Q<Button>("syncDefaultsButton");
            addSoundButton = root.Q<Button>("addSoundButton");
            createDatabaseButton = root.Q<Button>("createDatabaseButton");

            tabAll = root.Q<Button>("tabAll");
            tabSfx = root.Q<Button>("tabSfx");
            tabMusic = root.Q<Button>("tabMusic");
            tabAmbience = root.Q<Button>("tabAmbience");
            tabPhone = root.Q<Button>("tabPhone");
            searchField = root.Q<ToolbarSearchField>("searchField");
            countLabel = root.Q<Label>("countLabel");

            emptyDatabaseState = root.Q<VisualElement>("emptyDatabaseState");
            splitView = root.Q<TwoPaneSplitView>("splitView");
            leftPane = root.Q<VisualElement>("leftPane");
            soundList = root.Q<ListView>("soundList");
            dropHint = root.Q<Label>("dropHint");

            noSelectionState = root.Q<VisualElement>("noSelectionState");
            detailsScroll = root.Q<ScrollView>("detailsScroll");
            detailsCategoryBadge = root.Q<Label>("detailsCategoryBadge");
            detailsTitle = root.Q<Label>("detailsTitle");
            duplicateButton = root.Q<Button>("duplicateButton");
            deleteButton = root.Q<Button>("deleteButton");

            idField = root.Q<TextField>("idField");
            idWarning = root.Q<Label>("idWarning");
            displayNameField = root.Q<TextField>("displayNameField");
            categoryField = root.Q<EnumField>("categoryField");
            categoryField.Init(SoundCategory.Sfx);

            clipField = root.Q<ObjectField>("clipField");
            clipField.objectType = typeof(AudioClip);
            clipField.allowSceneObjects = false;
            clipMetaLabel = root.Q<Label>("clipMetaLabel");
            playPreviewButton = root.Q<Button>("playPreviewButton");
            stopPreviewButton = root.Q<Button>("stopPreviewButton");

            volumeSlider = root.Q<Slider>("volumeSlider");
            volumeValueLabel = root.Q<Label>("volumeValueLabel");
            pitchSlider = root.Q<Slider>("pitchSlider");
            pitchValueLabel = root.Q<Label>("pitchValueLabel");
            loopToggle = root.Q<Toggle>("loopToggle");
            randomizePitchToggle = root.Q<Toggle>("randomizePitchToggle");
            pitchVarianceRow = root.Q<VisualElement>("pitchVarianceRow");
            pitchVarianceSlider = root.Q<Slider>("pitchVarianceSlider");
            pitchVarianceValueLabel = root.Q<Label>("pitchVarianceValueLabel");

            usageSnippetLabel = root.Q<Label>("usageSnippetLabel");
            copySnippetButton = root.Q<Button>("copySnippetButton");

            ConfigureListView();
        }

        private void ConfigureListView()
        {
            soundList.selectionType = SelectionType.Single;
            soundList.fixedItemHeight = 42f;
            soundList.itemsSource = filteredEntries;

            soundList.makeItem = () =>
            {
                VisualElement row = new VisualElement();
                row.AddToClassList("sound-row");

                Label badge = new Label();
                badge.name = "rowBadge";
                badge.AddToClassList("category-badge");
                row.Add(badge);

                VisualElement info = new VisualElement();
                info.AddToClassList("sound-row-info");

                Label title = new Label();
                title.name = "rowTitle";
                title.AddToClassList("sound-row-title");
                info.Add(title);

                Label subtitle = new Label();
                subtitle.name = "rowSubtitle";
                subtitle.AddToClassList("sound-row-subtitle");
                info.Add(subtitle);

                row.Add(info);

                Button previewBtn = new Button();
                previewBtn.name = "rowPreviewButton";
                previewBtn.text = "\u25B6";
                previewBtn.tooltip = "Preview sound";
                previewBtn.AddToClassList("row-preview-button");
                previewBtn.clicked += () =>
                {
                    if (previewBtn.userData is SoundEntry entry)
                    {
                        PlayPreview(entry);
                    }
                };
                row.Add(previewBtn);

                return row;
            };

            soundList.bindItem = (element, index) =>
            {
                if (index < 0 || index >= filteredEntries.Count)
                {
                    return;
                }

                SoundEntry entry = filteredEntries[index];
                Label badge = element.Q<Label>("rowBadge");
                Label title = element.Q<Label>("rowTitle");
                Label subtitle = element.Q<Label>("rowSubtitle");
                Button previewBtn = element.Q<Button>("rowPreviewButton");

                ApplyCategoryBadge(badge, entry.category);
                title.text = entry.EffectiveDisplayName;

                bool hasClip = entry.clip != null;
                subtitle.text = hasClip ? $"{entry.id}  \u2022  {entry.clip.name}" : $"{entry.id}  \u2022  Missing Clip";
                subtitle.EnableInClassList("sound-row-missing", !hasClip);

                previewBtn.SetEnabled(hasClip);
                previewBtn.userData = entry;
            };

            soundList.selectionChanged += items =>
            {
                if (suppressCallbacks)
                {
                    return;
                }

                SoundEntry next = null;
                foreach (object item in items)
                {
                    next = item as SoundEntry;
                    break;
                }

                selectedEntry = next;
                RefreshDetails();
            };
        }

        private void RegisterCallbacks()
        {
            databaseField.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks)
                {
                    return;
                }

                SetDatabase(evt.newValue as SoundDatabase);
            });

            createDatabaseButton.clicked += () =>
            {
                SoundDatabase created = SoundDatabaseAssetUtility.CreateOrLoadDefaultDatabase();
                SetDatabase(created);
            };

            syncDefaultsButton.clicked += () =>
            {
                if (database == null)
                {
                    SoundDatabase created = SoundDatabaseAssetUtility.CreateOrLoadDefaultDatabase();
                    SetDatabase(created);
                    return;
                }

                int added = SoundDatabaseAssetUtility.SyncBuiltInDefaults(database);
                RefreshAll();
                ShowNotification(new GUIContent(added > 0 ? $"Added {added} built-in sound(s)." : "All built-in sounds are already present."));
            };

            addSoundButton.clicked += HandleAddSound;

            tabAll.clicked += () => SetCategoryFilter(null);
            tabSfx.clicked += () => SetCategoryFilter(SoundCategory.Sfx);
            tabMusic.clicked += () => SetCategoryFilter(SoundCategory.Music);
            tabAmbience.clicked += () => SetCategoryFilter(SoundCategory.Ambience);
            tabPhone.clicked += () => SetCategoryFilter(SoundCategory.Phone);

            searchField.RegisterValueChangedCallback(evt =>
            {
                searchQuery = evt.newValue ?? string.Empty;
                RefreshList();
            });

            duplicateButton.clicked += HandleDuplicateSelected;
            deleteButton.clicked += HandleDeleteSelected;

            idField.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Edit Sound ID");
                selectedEntry.id = evt.newValue ?? string.Empty;
                database.RebuildLookup();
                UpdateIdValidation();
                UpdateUsageSnippet();
                soundList.RefreshItems();
            });

            displayNameField.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Edit Sound Display Name");
                selectedEntry.displayName = evt.newValue ?? string.Empty;
                detailsTitle.text = selectedEntry.EffectiveDisplayName;
                soundList.RefreshItems();
            });

            categoryField.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Change Sound Category");
                selectedEntry.category = (SoundCategory)evt.newValue;
                ApplyCategoryBadge(detailsCategoryBadge, selectedEntry.category);
                UpdateTabLabels();
                UpdateUsageSnippet();
                RefreshList();
            });

            clipField.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Assign Audio Clip");
                selectedEntry.clip = evt.newValue as AudioClip;
                UpdateClipMeta();
                soundList.RefreshItems();
            });

            playPreviewButton.clicked += () => PlayPreview(selectedEntry);
            stopPreviewButton.clicked += StopPreview;

            volumeSlider.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Adjust Sound Volume");
                selectedEntry.volume = evt.newValue;
                volumeValueLabel.text = $"{Mathf.RoundToInt(evt.newValue * 100f)}%";
                if (previewSource != null && previewSource.isPlaying && previewSource.clip == selectedEntry.clip)
                {
                    previewSource.volume = selectedEntry.volume;
                }
            });

            pitchSlider.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Adjust Sound Pitch");
                selectedEntry.pitch = evt.newValue;
                pitchValueLabel.text = evt.newValue.ToString("0.00");
                if (previewSource != null && previewSource.isPlaying && previewSource.clip == selectedEntry.clip)
                {
                    previewSource.pitch = selectedEntry.pitch;
                }
            });

            loopToggle.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Toggle Sound Loop");
                selectedEntry.loop = evt.newValue;
                if (previewSource != null && previewSource.isPlaying && previewSource.clip == selectedEntry.clip)
                {
                    previewSource.loop = selectedEntry.loop;
                }
            });

            randomizePitchToggle.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Toggle Randomize Pitch");
                selectedEntry.randomizePitch = evt.newValue;
                pitchVarianceRow.EnableInClassList(HiddenClass, !evt.newValue);
            });

            pitchVarianceSlider.RegisterValueChangedCallback(evt =>
            {
                if (suppressCallbacks || selectedEntry == null || database == null)
                {
                    return;
                }

                RecordDatabaseEdit("Adjust Pitch Variance");
                selectedEntry.pitchVariance = evt.newValue;
                pitchVarianceValueLabel.text = $"\u00B1{evt.newValue:0.00}";
            });

            copySnippetButton.clicked += () =>
            {
                if (selectedEntry == null)
                {
                    return;
                }

                EditorGUIUtility.systemCopyBuffer = usageSnippetLabel.text;
                ShowNotification(new GUIContent("Copied code snippet to clipboard."));
            };

            RegisterDragAndDrop();
        }

        private void RegisterDragAndDrop()
        {
            leftPane.RegisterCallback<DragEnterEvent>(_ =>
            {
                if (database != null && HasDraggedAudioClips())
                {
                    dropHint.AddToClassList(DropHintActiveClass);
                }
            });

            leftPane.RegisterCallback<DragLeaveEvent>(_ =>
            {
                dropHint.RemoveFromClassList(DropHintActiveClass);
            });

            leftPane.RegisterCallback<DragUpdatedEvent>(evt =>
            {
                if (database == null || !HasDraggedAudioClips())
                {
                    return;
                }

                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                dropHint.AddToClassList(DropHintActiveClass);
                evt.StopPropagation();
            });

            leftPane.RegisterCallback<DragPerformEvent>(evt =>
            {
                dropHint.RemoveFromClassList(DropHintActiveClass);
                if (database == null || !HasDraggedAudioClips())
                {
                    return;
                }

                DragAndDrop.AcceptDrag();
                SoundCategory targetCategory = activeCategoryFilter ?? SoundCategory.Sfx;
                SoundEntry lastAdded = null;
                int count = 0;

                RecordDatabaseEdit("Import AudioClips to Sound Database");
                foreach (UnityEngine.Object obj in DragAndDrop.objectReferences)
                {
                    if (obj is AudioClip clip)
                    {
                        string sanitizedId = SanitizeIdFromClipName(clip.name);
                        lastAdded = database.AddEntry(
                            id: sanitizedId,
                            category: targetCategory,
                            clip: clip,
                            displayName: clip.name,
                            randomizePitch: targetCategory == SoundCategory.Sfx);
                        count++;
                    }
                }

                if (count > 0)
                {
                    EditorUtility.SetDirty(database);
                    selectedEntry = lastAdded;
                    RefreshAll();
                    ShowNotification(new GUIContent($"Added {count} sound(s) to database."));
                }

                evt.StopPropagation();
            });
        }

        private static bool HasDraggedAudioClips()
        {
            UnityEngine.Object[] refs = DragAndDrop.objectReferences;
            if (refs == null || refs.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < refs.Length; i++)
            {
                if (refs[i] is AudioClip)
                {
                    return true;
                }
            }

            return false;
        }

        private static string SanitizeIdFromClipName(string clipName)
        {
            if (string.IsNullOrWhiteSpace(clipName))
            {
                return "NewSound";
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder(clipName.Length);
            bool capitalizeNext = true;
            for (int i = 0; i < clipName.Length; i++)
            {
                char c = clipName[i];
                if (char.IsLetterOrDigit(c))
                {
                    sb.Append(capitalizeNext ? char.ToUpperInvariant(c) : c);
                    capitalizeNext = false;
                }
                else
                {
                    capitalizeNext = true;
                }
            }

            return sb.Length > 0 ? sb.ToString() : "NewSound";
        }

        public void SetDatabase(SoundDatabase nextDatabase)
        {
            StopPreview();
            database = nextDatabase;
            selectedEntry = null;

            if (databaseField != null)
            {
                suppressCallbacks = true;
                databaseField.value = database;
                suppressCallbacks = false;
            }

            RefreshAll();
        }

        private void SetCategoryFilter(SoundCategory? category)
        {
            activeCategoryFilter = category;
            UpdateTabHighlight();
            RefreshList();
        }

        private void HandleAddSound()
        {
            if (database == null)
            {
                SoundDatabase created = SoundDatabaseAssetUtility.CreateOrLoadDefaultDatabase();
                SetDatabase(created);
            }

            SoundCategory category = activeCategoryFilter ?? SoundCategory.Sfx;
            string baseId = category == SoundCategory.Music ? "NewMusic"
                : category == SoundCategory.Ambience ? "NewAmbience"
                : category == SoundCategory.Phone ? "NewPhoneAudio"
                : "NewSfx";

            RecordDatabaseEdit("Add Sound Entry");
            SoundEntry createdEntry = database.AddEntry(
                id: baseId,
                category: category,
                clip: null,
                displayName: baseId,
                randomizePitch: category == SoundCategory.Sfx);

            selectedEntry = createdEntry;
            RefreshAll();
            idField.Focus();
        }

        private void HandleDuplicateSelected()
        {
            if (database == null || selectedEntry == null)
            {
                return;
            }

            RecordDatabaseEdit("Duplicate Sound Entry");
            SoundEntry copy = database.AddEntry(
                id: selectedEntry.id + "Copy",
                category: selectedEntry.category,
                clip: selectedEntry.clip,
                displayName: selectedEntry.EffectiveDisplayName + " Copy",
                volume: selectedEntry.volume,
                pitch: selectedEntry.pitch,
                randomizePitch: selectedEntry.randomizePitch,
                pitchVariance: selectedEntry.pitchVariance,
                loop: selectedEntry.loop);

            selectedEntry = copy;
            RefreshAll();
        }

        private void HandleDeleteSelected()
        {
            if (database == null || selectedEntry == null)
            {
                return;
            }

            StopPreview();
            int oldFilteredIndex = filteredEntries.IndexOf(selectedEntry);

            RecordDatabaseEdit("Delete Sound Entry");
            database.RemoveEntry(selectedEntry);
            selectedEntry = null;

            RefreshAll();
            if (filteredEntries.Count > 0)
            {
                int nextIndex = Mathf.Clamp(oldFilteredIndex, 0, filteredEntries.Count - 1);
                selectedEntry = filteredEntries[nextIndex];
                SelectInList(selectedEntry);
                RefreshDetails();
            }
        }

        private void HandleUndoRedo()
        {
            if (database != null)
            {
                database.RebuildLookup();
            }

            RefreshAll();
        }

        private void RecordDatabaseEdit(string label)
        {
            if (database == null)
            {
                return;
            }

            Undo.RecordObject(database, label);
            EditorUtility.SetDirty(database);
        }

        private void RefreshAll()
        {
            bool hasDatabase = database != null;
            emptyDatabaseState.EnableInClassList(HiddenClass, hasDatabase);
            splitView.EnableInClassList(HiddenClass, !hasDatabase);
            addSoundButton.SetEnabled(true);
            syncDefaultsButton.SetEnabled(true);

            UpdateTabHighlight();
            UpdateTabLabels();
            RefreshList();
            RefreshDetails();
        }

        private void UpdateTabHighlight()
        {
            tabAll.EnableInClassList(TabActiveClass, activeCategoryFilter == null);
            tabSfx.EnableInClassList(TabActiveClass, activeCategoryFilter == SoundCategory.Sfx);
            tabMusic.EnableInClassList(TabActiveClass, activeCategoryFilter == SoundCategory.Music);
            tabAmbience.EnableInClassList(TabActiveClass, activeCategoryFilter == SoundCategory.Ambience);
            tabPhone.EnableInClassList(TabActiveClass, activeCategoryFilter == SoundCategory.Phone);
        }

        private void UpdateTabLabels()
        {
            int total = 0;
            int sfx = 0;
            int music = 0;
            int ambience = 0;
            int phone = 0;

            if (database != null && database.Sounds != null)
            {
                IReadOnlyList<SoundEntry> all = database.Sounds;
                total = all.Count;
                for (int i = 0; i < all.Count; i++)
                {
                    SoundEntry entry = all[i];
                    if (entry == null) continue;
                    switch (entry.category)
                    {
                        case SoundCategory.Sfx: sfx++; break;
                        case SoundCategory.Music: music++; break;
                        case SoundCategory.Ambience: ambience++; break;
                        case SoundCategory.Phone: phone++; break;
                    }
                }
            }

            tabAll.text = $"All ({total})";
            tabSfx.text = $"SFX ({sfx})";
            tabMusic.text = $"Music ({music})";
            tabAmbience.text = $"Ambience ({ambience})";
            tabPhone.text = $"Phone ({phone})";
        }

        private void RefreshList()
        {
            filteredEntries.Clear();

            if (database != null && database.Sounds != null)
            {
                string query = searchQuery.Trim();
                bool hasQuery = !string.IsNullOrEmpty(query);
                IReadOnlyList<SoundEntry> all = database.Sounds;

                for (int i = 0; i < all.Count; i++)
                {
                    SoundEntry entry = all[i];
                    if (entry == null)
                    {
                        continue;
                    }

                    if (activeCategoryFilter.HasValue && entry.category != activeCategoryFilter.Value)
                    {
                        continue;
                    }

                    if (hasQuery && !MatchesQuery(entry, query))
                    {
                        continue;
                    }

                    filteredEntries.Add(entry);
                }
            }

            countLabel.text = filteredEntries.Count == 1 ? "1 sound" : $"{filteredEntries.Count} sounds";

            suppressCallbacks = true;
            soundList.Rebuild();
            if (selectedEntry != null && filteredEntries.Contains(selectedEntry))
            {
                SelectInList(selectedEntry);
            }
            else if (filteredEntries.Count > 0 && selectedEntry == null)
            {
                selectedEntry = filteredEntries[0];
                SelectInList(selectedEntry);
            }
            else
            {
                soundList.ClearSelection();
            }
            suppressCallbacks = false;

            RefreshDetails();
        }

        private void SelectInList(SoundEntry entry)
        {
            int idx = filteredEntries.IndexOf(entry);
            if (idx >= 0)
            {
                soundList.SetSelection(idx);
                soundList.ScrollToItem(idx);
            }
        }

        private static bool MatchesQuery(SoundEntry entry, string query)
        {
            if (!string.IsNullOrEmpty(entry.id) && entry.id.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (!string.IsNullOrEmpty(entry.displayName) && entry.displayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (entry.clip != null && entry.clip.name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            return false;
        }

        private void RefreshDetails()
        {
            bool hasSelection = database != null && selectedEntry != null && database.Sounds.Contains(selectedEntry);
            noSelectionState.EnableInClassList(HiddenClass, hasSelection);
            detailsScroll.EnableInClassList(HiddenClass, !hasSelection);

            if (!hasSelection)
            {
                return;
            }

            suppressCallbacks = true;

            ApplyCategoryBadge(detailsCategoryBadge, selectedEntry.category);
            detailsTitle.text = selectedEntry.EffectiveDisplayName;

            idField.value = selectedEntry.id ?? string.Empty;
            displayNameField.value = selectedEntry.displayName ?? string.Empty;
            categoryField.value = selectedEntry.category;
            clipField.value = selectedEntry.clip;

            volumeSlider.value = selectedEntry.volume;
            volumeValueLabel.text = $"{Mathf.RoundToInt(selectedEntry.volume * 100f)}%";

            pitchSlider.value = selectedEntry.pitch;
            pitchValueLabel.text = selectedEntry.pitch.ToString("0.00");

            loopToggle.value = selectedEntry.loop;
            randomizePitchToggle.value = selectedEntry.randomizePitch;
            pitchVarianceRow.EnableInClassList(HiddenClass, !selectedEntry.randomizePitch);

            pitchVarianceSlider.value = selectedEntry.pitchVariance;
            pitchVarianceValueLabel.text = $"\u00B1{selectedEntry.pitchVariance:0.00}";

            UpdateIdValidation();
            UpdateClipMeta();
            UpdateUsageSnippet();

            suppressCallbacks = false;
        }

        private void UpdateIdValidation()
        {
            if (selectedEntry == null || database == null)
            {
                idWarning.AddToClassList(HiddenClass);
                return;
            }

            bool empty = string.IsNullOrWhiteSpace(selectedEntry.id);
            bool duplicate = !empty && database.HasDuplicateId(selectedEntry.id, selectedEntry);

            if (empty)
            {
                idWarning.text = "Sound ID cannot be empty.";
                idWarning.RemoveFromClassList(HiddenClass);
            }
            else if (duplicate)
            {
                idWarning.text = $"Duplicate Sound ID \"{selectedEntry.id}\". IDs must be unique.";
                idWarning.RemoveFromClassList(HiddenClass);
            }
            else
            {
                idWarning.AddToClassList(HiddenClass);
            }
        }

        private void UpdateClipMeta()
        {
            if (selectedEntry == null || selectedEntry.clip == null)
            {
                clipMetaLabel.text = "No clip assigned";
                playPreviewButton.SetEnabled(false);
                return;
            }

            AudioClip clip = selectedEntry.clip;
            string channels = clip.channels == 1 ? "Mono" : clip.channels == 2 ? "Stereo" : $"{clip.channels}ch";
            clipMetaLabel.text = $"{clip.length:0.00}s  \u2022  {channels}  \u2022  {clip.frequency / 1000f:0.0} kHz";
            playPreviewButton.SetEnabled(true);
        }

        private void UpdateUsageSnippet()
        {
            if (selectedEntry == null)
            {
                return;
            }

            string id = selectedEntry.id ?? string.Empty;
            string method = selectedEntry.category switch
            {
                SoundCategory.Sfx => "PlaySFX",
                SoundCategory.Music => "PlayMusic",
                SoundCategory.Ambience => "PlayAmbience",
                SoundCategory.Phone => "PlayPhoneAudio",
                _ => "Play"
            };

            usageSnippetLabel.text = $"AudioManagerScript.Instance.{method}(\"{id}\");";
        }

        private static void ApplyCategoryBadge(Label badge, SoundCategory category)
        {
            badge.RemoveFromClassList("badge-sfx");
            badge.RemoveFromClassList("badge-music");
            badge.RemoveFromClassList("badge-ambience");
            badge.RemoveFromClassList("badge-phone");

            switch (category)
            {
                case SoundCategory.Sfx:
                    badge.text = "SFX";
                    badge.AddToClassList("badge-sfx");
                    break;
                case SoundCategory.Music:
                    badge.text = "MUSIC";
                    badge.AddToClassList("badge-music");
                    break;
                case SoundCategory.Ambience:
                    badge.text = "AMB";
                    badge.AddToClassList("badge-ambience");
                    break;
                case SoundCategory.Phone:
                    badge.text = "PHONE";
                    badge.AddToClassList("badge-phone");
                    break;
            }
        }

        private void EnsurePreviewSource()
        {
            if (previewSource != null)
            {
                return;
            }

            previewHost = new GameObject("SoundDatabasePreviewHost")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            previewSource = previewHost.AddComponent<AudioSource>();
            previewSource.playOnAwake = false;
        }

        private void PlayPreview(SoundEntry entry)
        {
            if (entry == null || entry.clip == null)
            {
                return;
            }

            EnsurePreviewSource();
            previewSource.Stop();
            previewSource.clip = entry.clip;
            previewSource.volume = Mathf.Clamp01(entry.volume);
            previewSource.pitch = entry.ResolvePitch();
            previewSource.loop = entry.loop;
            previewSource.Play();
        }

        private void StopPreview()
        {
            if (previewSource != null)
            {
                previewSource.Stop();
                previewSource.clip = null;
            }
        }

        private void DestroyPreviewHost()
        {
            StopPreview();
            if (previewHost != null)
            {
                DestroyImmediate(previewHost);
                previewHost = null;
                previewSource = null;
            }
        }
    }
}
