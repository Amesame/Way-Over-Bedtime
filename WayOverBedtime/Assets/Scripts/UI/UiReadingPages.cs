using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Paginate long briefing copy using the actual requested font and available region.</summary>
public sealed class UiReadingPages : MonoBehaviour
{
    public TMP_Text[] sources;
    public TMP_Text display,position;
    public Button previous,next;
    private string content;
    private string[] lastSources;
    private Vector2 size;
    private float font;
    private int page;
    private readonly List<string> pages=new List<string>();
    private void Awake() { previous.onClick.AddListener(()=>Show(page-1)); next.onClick.AddListener(()=>Show(page+1)); }
    private void LateUpdate()
    {
        if(lastSources==null) lastSources=new string[sources.Length];
        bool changed=false;
        for(int i=0;i<sources.Length;i++) if(lastSources[i]!=sources[i].text) { lastSources[i]=sources[i].text; changed=true; }
        var margins = display.margin;
        var readingArea = display.rectTransform.rect.size - new Vector2(margins.x + margins.z, margins.y + margins.w);
        if(!changed && content!=null && size==readingArea && Mathf.Approximately(font,display.fontSize)) return;
        string value=string.Join("\n\n",lastSources);
        content=value; size=readingArea; font=display.fontSize; pages.Clear();
        string current="";
        foreach(string word in value.Split(' '))
        {
            string candidate=current.Length==0 ? word : current+" "+word;
            if(current.Length>0 && display.GetPreferredValues(candidate,size.x,10000).y>size.y)
            { pages.Add(current); current=word; } else current=candidate;
        }
        if(current.Length>0) pages.Add(current);
        if(pages.Count==0) pages.Add(""); Show(Mathf.Min(page,pages.Count-1));
    }
    private void Show(int index)
    {
        page=Mathf.Clamp(index,0,Mathf.Max(0,pages.Count-1));
        display.text=pages.Count==0 ? "" : pages[page]; position.text=(page+1)+" / "+pages.Count;
        previous.interactable=page>0; next.interactable=page<pages.Count-1;
    }
}
