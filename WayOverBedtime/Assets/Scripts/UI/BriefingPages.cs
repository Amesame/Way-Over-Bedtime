using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The enlarged briefing is paged by subject, not by text flow: an overview with the game plate,
/// then one page per threat with its pose, name and response. Artwork never leaves the page.
/// </summary>
public sealed class BriefingPages : MonoBehaviour
{
    public Image plate;
    public TMP_Text heading, body, position;
    public Button previous, next;
    [Header("Content")]
    public Sprite overviewPlate;
    public string game, objective, rule;
    public Sprite[] poses = System.Array.Empty<Sprite>();
    public string[] names = System.Array.Empty<string>();
    public string[] actions = System.Array.Empty<string>();

    private int page;

    private void Awake()
    {
        previous.onClick.AddListener(() => Show(page - 1));
        next.onClick.AddListener(() => Show(page + 1));
    }

    private void OnEnable() { Show(0); }

    public void Show(int index)
    {
        int count = 1 + Mathf.Min(names.Length, actions.Length);
        page = Mathf.Clamp(index, 0, count - 1);
        bool overview = page == 0;
        if (plate != null)
        {
            plate.sprite = overview ? overviewPlate : (page - 1 < poses.Length ? poses[page - 1] : null);
            plate.preserveAspect = true;
            plate.gameObject.SetActive(plate.sprite != null);
        }
        heading.text = overview ? game : names[page - 1];
        body.text = overview ? objective + "\n\n" + rule : actions[page - 1];
        position.text = (page + 1) + " / " + count;
        previous.interactable = page > 0;
        next.interactable = page < count - 1;
    }
}
