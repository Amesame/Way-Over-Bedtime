using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Fit the whole briefing first, then paginate paragraphs within the remaining reading area.</summary>
public sealed class UiReadingPages : MonoBehaviour
{
    public TMP_Text[] sources;
    public TMP_Text display, position;
    public Button previous, next;
    private readonly List<string> pages = new List<string>();
    private string[] lastSources;
    private Vector2 size;
    private float font;
    private int page;
    private float pagedBottom;

    private void Awake()
    {
        pagedBottom = display.rectTransform.anchorMin.y;
        previous.onClick.AddListener(() => Show(page - 1));
        next.onClick.AddListener(() => Show(page + 1));
    }

    private void LateUpdate()
    {
        bool changed = lastSources == null;
        if (changed) lastSources = new string[sources.Length];
        for (int i = 0; i < sources.Length; i++)
        {
            if (lastSources[i] == sources[i].text) continue;
            lastSources[i] = sources[i].text;
            changed = true;
        }
        var rect = display.rectTransform;
        var parent = (RectTransform)rect.parent;
        var area = new Vector2(rect.rect.width - display.margin.x - display.margin.z,
            parent.rect.height * rect.anchorMax.y + rect.sizeDelta.y - display.margin.y - display.margin.w);
        if (area.x <= 0 || area.y <= 0) return;
        if (!changed && size == area && Mathf.Approximately(font, display.fontSize)) return;
        size = area;
        font = display.fontSize;
        pages.Clear();
        string full = string.Join("\n", lastSources);
        bool fits = Fits(full, area.y);
        rect.anchorMin = new Vector2(rect.anchorMin.x, fits ? 0 : pagedBottom);
        if (fits) pages.Add(full);
        else
        {
            float height = area.y - parent.rect.height * pagedBottom;
            string current = "";
            foreach (string paragraph in full.Split('\n'))
            {
                string separator = "\n";
                string sentence = "";
                foreach (string word in paragraph.Split(' '))
                {
                    if (word.Length == 0) continue;
                    sentence = Join(sentence, " ", word);
                    if (".!?".IndexOf(word[word.Length - 1]) < 0) continue;
                    AppendPassage(ref current, sentence, separator, height);
                    sentence = "";
                    separator = " ";
                }
                if (sentence.Length > 0) AppendPassage(ref current, sentence, separator, height);
            }
            pages.Add(current);
        }
        bool paginated = pages.Count > 1;
        previous.gameObject.SetActive(paginated);
        next.gameObject.SetActive(paginated);
        position.gameObject.SetActive(paginated);
        Show(changed ? 0 : page);
    }

    private static string Join(string left, string separator, string right) =>
        left.Length == 0 ? right : left + separator + right;

    private void AppendPassage(ref string current, string passage, string separator, float height)
    {
        string combined = Join(current, separator, passage);
        if (Fits(combined, height))
        {
            current = combined;
            return;
        }
        if (current.Length > 0 && Fits(passage, height))
        {
            pages.Add(current);
            current = passage;
            return;
        }
        // A sentence taller than the available page can still be read a few words at a time.
        foreach (string word in passage.Split(' '))
        {
            combined = Join(current, separator, word);
            if (current.Length > 0 && !Fits(combined, height))
            {
                pages.Add(current);
                current = word;
            }
            else current = combined;
            separator = " ";
        }
    }

    private bool Fits(string text, float height) => display.GetPreferredValues(text, size.x, 10000).y <= height;

    private void Show(int index)
    {
        page = Mathf.Clamp(index, 0, pages.Count - 1);
        display.text = pages[page];
        position.text = (page + 1) + " / " + pages.Count;
        PaperControl.SetPageAvailable(previous, page > 0);
        PaperControl.SetPageAvailable(next, page + 1 < pages.Count);
    }
}
