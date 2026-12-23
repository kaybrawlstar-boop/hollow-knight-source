// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_Dropdown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

[AddComponentMenu("UI/TMP Dropdown", 35)]
[RequireComponent(typeof (RectTransform))]
public class TMP_Dropdown : 
  Selectable,
  IPointerClickHandler,
  IEventSystemHandler,
  ISubmitHandler,
  ICancelHandler
{
  [SerializeField]
  private RectTransform m_Template;
  [SerializeField]
  private TMP_Text m_CaptionText;
  [SerializeField]
  private Image m_CaptionImage;
  [Space]
  [SerializeField]
  private TMP_Text m_ItemText;
  [SerializeField]
  private Image m_ItemImage;
  [Space]
  [SerializeField]
  private int m_Value;
  [Space]
  [SerializeField]
  private TMP_Dropdown.OptionDataList m_Options = new TMP_Dropdown.OptionDataList();
  [Space]
  [SerializeField]
  private TMP_Dropdown.DropdownEvent m_OnValueChanged = new TMP_Dropdown.DropdownEvent();
  private GameObject m_Dropdown;
  private GameObject m_Blocker;
  private List<TMP_Dropdown.DropdownItem> m_Items = new List<TMP_Dropdown.DropdownItem>();
  private TweenRunner<FloatTween> m_AlphaTweenRunner;
  private bool validTemplate;
  private static TMP_Dropdown.OptionData s_NoOptionData = new TMP_Dropdown.OptionData();

  public RectTransform template
  {
    get => this.m_Template;
    set
    {
      this.m_Template = value;
      this.RefreshShownValue();
    }
  }

  public TMP_Text captionText
  {
    get => this.m_CaptionText;
    set
    {
      this.m_CaptionText = value;
      this.RefreshShownValue();
    }
  }

  public Image captionImage
  {
    get => this.m_CaptionImage;
    set
    {
      this.m_CaptionImage = value;
      this.RefreshShownValue();
    }
  }

  public TMP_Text itemText
  {
    get => this.m_ItemText;
    set
    {
      this.m_ItemText = value;
      this.RefreshShownValue();
    }
  }

  public Image itemImage
  {
    get => this.m_ItemImage;
    set
    {
      this.m_ItemImage = value;
      this.RefreshShownValue();
    }
  }

  public List<TMP_Dropdown.OptionData> options
  {
    get => this.m_Options.options;
    set
    {
      this.m_Options.options = value;
      this.RefreshShownValue();
    }
  }

  public TMP_Dropdown.DropdownEvent onValueChanged
  {
    get => this.m_OnValueChanged;
    set => this.m_OnValueChanged = value;
  }

  public int value
  {
    get => this.m_Value;
    set
    {
      if (Application.isPlaying && (value == this.m_Value || this.options.Count == 0))
        return;
      this.m_Value = Mathf.Clamp(value, 0, this.options.Count - 1);
      this.RefreshShownValue();
      this.m_OnValueChanged.Invoke(this.m_Value);
    }
  }

  protected TMP_Dropdown()
  {
  }

  protected override void Awake()
  {
    this.m_AlphaTweenRunner = new TweenRunner<FloatTween>();
    this.m_AlphaTweenRunner.Init((MonoBehaviour) this);
    if ((bool) (UnityEngine.Object) this.m_CaptionImage)
      this.m_CaptionImage.enabled = (UnityEngine.Object) this.m_CaptionImage.sprite != (UnityEngine.Object) null;
    if (!(bool) (UnityEngine.Object) this.m_Template)
      return;
    this.m_Template.gameObject.SetActive(false);
  }

  public void RefreshShownValue()
  {
    TMP_Dropdown.OptionData optionData = TMP_Dropdown.s_NoOptionData;
    if (this.options.Count > 0)
      optionData = this.options[Mathf.Clamp(this.m_Value, 0, this.options.Count - 1)];
    if ((bool) (UnityEngine.Object) this.m_CaptionText)
      this.m_CaptionText.text = optionData == null || optionData.text == null ? "" : optionData.text;
    if (!(bool) (UnityEngine.Object) this.m_CaptionImage)
      return;
    this.m_CaptionImage.sprite = optionData == null ? (Sprite) null : optionData.image;
    this.m_CaptionImage.enabled = (UnityEngine.Object) this.m_CaptionImage.sprite != (UnityEngine.Object) null;
  }

  public void AddOptions(List<TMP_Dropdown.OptionData> options)
  {
    this.options.AddRange((IEnumerable<TMP_Dropdown.OptionData>) options);
    this.RefreshShownValue();
  }

  public void AddOptions(List<string> options)
  {
    for (int index = 0; index < options.Count; ++index)
      this.options.Add(new TMP_Dropdown.OptionData(options[index]));
    this.RefreshShownValue();
  }

  public void AddOptions(List<Sprite> options)
  {
    for (int index = 0; index < options.Count; ++index)
      this.options.Add(new TMP_Dropdown.OptionData(options[index]));
    this.RefreshShownValue();
  }

  public void ClearOptions()
  {
    this.options.Clear();
    this.RefreshShownValue();
  }

  private void SetupTemplate()
  {
    this.validTemplate = false;
    if (!(bool) (UnityEngine.Object) this.m_Template)
    {
      Debug.LogError((object) "The dropdown template is not assigned. The template needs to be assigned and must have a child GameObject with a Toggle component serving as the item.", (UnityEngine.Object) this);
    }
    else
    {
      GameObject gameObject = this.m_Template.gameObject;
      gameObject.SetActive(true);
      Toggle componentInChildren = this.m_Template.GetComponentInChildren<Toggle>();
      this.validTemplate = true;
      if (!(bool) (UnityEngine.Object) componentInChildren || (UnityEngine.Object) componentInChildren.transform == (UnityEngine.Object) this.template)
      {
        this.validTemplate = false;
        Debug.LogError((object) "The dropdown template is not valid. The template must have a child GameObject with a Toggle component serving as the item.", (UnityEngine.Object) this.template);
      }
      else if (!(componentInChildren.transform.parent is RectTransform))
      {
        this.validTemplate = false;
        Debug.LogError((object) "The dropdown template is not valid. The child GameObject with a Toggle component (the item) must have a RectTransform on its parent.", (UnityEngine.Object) this.template);
      }
      else if ((UnityEngine.Object) this.itemText != (UnityEngine.Object) null && !this.itemText.transform.IsChildOf(componentInChildren.transform))
      {
        this.validTemplate = false;
        Debug.LogError((object) "The dropdown template is not valid. The Item Text must be on the item GameObject or children of it.", (UnityEngine.Object) this.template);
      }
      else if ((UnityEngine.Object) this.itemImage != (UnityEngine.Object) null && !this.itemImage.transform.IsChildOf(componentInChildren.transform))
      {
        this.validTemplate = false;
        Debug.LogError((object) "The dropdown template is not valid. The Item Image must be on the item GameObject or children of it.", (UnityEngine.Object) this.template);
      }
      if (!this.validTemplate)
      {
        gameObject.SetActive(false);
      }
      else
      {
        TMP_Dropdown.DropdownItem dropdownItem = componentInChildren.gameObject.AddComponent<TMP_Dropdown.DropdownItem>();
        dropdownItem.text = this.m_ItemText;
        dropdownItem.image = this.m_ItemImage;
        dropdownItem.toggle = componentInChildren;
        dropdownItem.rectTransform = (RectTransform) componentInChildren.transform;
        Canvas orAddComponent = TMP_Dropdown.GetOrAddComponent<Canvas>(gameObject);
        orAddComponent.overrideSorting = true;
        orAddComponent.sortingOrder = 30000;
        TMP_Dropdown.GetOrAddComponent<GraphicRaycaster>(gameObject);
        TMP_Dropdown.GetOrAddComponent<CanvasGroup>(gameObject);
        gameObject.SetActive(false);
        this.validTemplate = true;
      }
    }
  }

  private static T GetOrAddComponent<T>(GameObject go) where T : Component
  {
    T orAddComponent = go.GetComponent<T>();
    if (!(bool) (UnityEngine.Object) orAddComponent)
      orAddComponent = go.AddComponent<T>();
    return orAddComponent;
  }

  public virtual void OnPointerClick(PointerEventData eventData) => this.Show();

  public virtual void OnSubmit(BaseEventData eventData) => this.Show();

  public virtual void OnCancel(BaseEventData eventData) => this.Hide();

  public void Show()
  {
    if (!this.IsActive() || !this.IsInteractable() || (UnityEngine.Object) this.m_Dropdown != (UnityEngine.Object) null)
      return;
    if (!this.validTemplate)
    {
      this.SetupTemplate();
      if (!this.validTemplate)
        return;
    }
    List<Canvas> canvasList = TMP_ListPool<Canvas>.Get();
    this.gameObject.GetComponentsInParent<Canvas>(false, (List<Canvas>) canvasList);
    if (canvasList.Count == 0)
      return;
    Canvas rootCanvas = canvasList[0];
    TMP_ListPool<Canvas>.Release(canvasList);
    this.m_Template.gameObject.SetActive(true);
    this.m_Dropdown = this.CreateDropdownList(this.m_Template.gameObject);
    this.m_Dropdown.name = "Dropdown List";
    this.m_Dropdown.SetActive(true);
    RectTransform transform1 = this.m_Dropdown.transform as RectTransform;
    transform1.SetParent(this.m_Template.transform.parent, false);
    TMP_Dropdown.DropdownItem componentInChildren = this.m_Dropdown.GetComponentInChildren<TMP_Dropdown.DropdownItem>();
    RectTransform transform2 = componentInChildren.rectTransform.parent.gameObject.transform as RectTransform;
    componentInChildren.rectTransform.gameObject.SetActive(true);
    Rect rect1 = transform2.rect;
    Rect rect2 = componentInChildren.rectTransform.rect;
    Vector2 vector2_1 = rect2.min - rect1.min + (Vector2) componentInChildren.rectTransform.localPosition;
    Vector2 vector2_2 = rect2.max - rect1.max + (Vector2) componentInChildren.rectTransform.localPosition;
    Vector2 size = rect2.size;
    this.m_Items.Clear();
    Toggle toggle = (Toggle) null;
    for (int index = 0; index < this.options.Count; ++index)
    {
      TMP_Dropdown.DropdownItem item = this.AddItem(this.options[index], this.value == index, componentInChildren, this.m_Items);
      if (!((UnityEngine.Object) item == (UnityEngine.Object) null))
      {
        item.toggle.isOn = this.value == index;
        item.toggle.onValueChanged.AddListener((UnityAction<bool>) (x => this.OnSelectItem(item.toggle)));
        if (item.toggle.isOn)
          item.toggle.Select();
        if ((UnityEngine.Object) toggle != (UnityEngine.Object) null)
        {
          Navigation navigation1 = toggle.navigation;
          Navigation navigation2 = item.toggle.navigation;
          navigation1.mode = Navigation.Mode.Explicit;
          navigation2.mode = Navigation.Mode.Explicit;
          navigation1.selectOnDown = (Selectable) item.toggle;
          navigation1.selectOnRight = (Selectable) item.toggle;
          navigation2.selectOnLeft = (Selectable) toggle;
          navigation2.selectOnUp = (Selectable) toggle;
          toggle.navigation = navigation1;
          item.toggle.navigation = navigation2;
        }
        toggle = item.toggle;
      }
    }
    Vector2 sizeDelta = transform2.sizeDelta with
    {
      y = size.y * (float) this.m_Items.Count + vector2_1.y - vector2_2.y
    };
    transform2.sizeDelta = sizeDelta;
    float num1 = transform1.rect.height - transform2.rect.height;
    if ((double) num1 > 0.0)
      transform1.sizeDelta = new Vector2(transform1.sizeDelta.x, transform1.sizeDelta.y - num1);
    Vector3[] fourCornersArray = new Vector3[4];
    transform1.GetWorldCorners(fourCornersArray);
    RectTransform transform3 = rootCanvas.transform as RectTransform;
    Rect rect3 = transform3.rect;
    for (int index1 = 0; index1 < 2; ++index1)
    {
      bool flag = false;
      for (int index2 = 0; index2 < 4; ++index2)
      {
        Vector3 vector3 = transform3.InverseTransformPoint(fourCornersArray[index2]);
        double num2 = (double) vector3[index1];
        Vector2 vector2_3 = rect3.min;
        double num3 = (double) vector2_3[index1];
        if (num2 >= num3)
        {
          double num4 = (double) vector3[index1];
          vector2_3 = rect3.max;
          double num5 = (double) vector2_3[index1];
          if (num4 <= num5)
            continue;
        }
        flag = true;
        break;
      }
      if (flag)
        RectTransformUtility.FlipLayoutOnAxis(transform1, index1, false, false);
    }
    for (int index = 0; index < this.m_Items.Count; ++index)
    {
      RectTransform rectTransform = this.m_Items[index].rectTransform;
      rectTransform.anchorMin = new Vector2(rectTransform.anchorMin.x, 0.0f);
      rectTransform.anchorMax = new Vector2(rectTransform.anchorMax.x, 0.0f);
      rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, (float) ((double) vector2_1.y + (double) size.y * (double) (this.m_Items.Count - 1 - index) + (double) size.y * (double) rectTransform.pivot.y));
      rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, size.y);
    }
    this.AlphaFadeList(0.15f, 0.0f, 1f);
    this.m_Template.gameObject.SetActive(false);
    componentInChildren.gameObject.SetActive(false);
    this.m_Blocker = this.CreateBlocker(rootCanvas);
  }

  protected virtual GameObject CreateBlocker(Canvas rootCanvas)
  {
    GameObject blocker = new GameObject("Blocker");
    RectTransform rectTransform = blocker.AddComponent<RectTransform>();
    rectTransform.SetParent(rootCanvas.transform, false);
    rectTransform.anchorMin = (Vector2) Vector3.zero;
    rectTransform.anchorMax = (Vector2) Vector3.one;
    rectTransform.sizeDelta = Vector2.zero;
    Canvas canvas = blocker.AddComponent<Canvas>();
    canvas.overrideSorting = true;
    Canvas component = this.m_Dropdown.GetComponent<Canvas>();
    canvas.sortingLayerID = component.sortingLayerID;
    canvas.sortingOrder = component.sortingOrder - 1;
    blocker.AddComponent<GraphicRaycaster>();
    blocker.AddComponent<Image>().color = Color.clear;
    blocker.AddComponent<Button>().onClick.AddListener(new UnityAction(this.Hide));
    return blocker;
  }

  protected virtual void DestroyBlocker(GameObject blocker) => UnityEngine.Object.Destroy((UnityEngine.Object) blocker);

  protected virtual GameObject CreateDropdownList(GameObject template)
  {
    return UnityEngine.Object.Instantiate<GameObject>(template);
  }

  protected virtual void DestroyDropdownList(GameObject dropdownList)
  {
    UnityEngine.Object.Destroy((UnityEngine.Object) dropdownList);
  }

  protected virtual TMP_Dropdown.DropdownItem CreateItem(TMP_Dropdown.DropdownItem itemTemplate)
  {
    return UnityEngine.Object.Instantiate<TMP_Dropdown.DropdownItem>(itemTemplate);
  }

  protected virtual void DestroyItem(TMP_Dropdown.DropdownItem item)
  {
  }

  private TMP_Dropdown.DropdownItem AddItem(
    TMP_Dropdown.OptionData data,
    bool selected,
    TMP_Dropdown.DropdownItem itemTemplate,
    List<TMP_Dropdown.DropdownItem> items)
  {
    TMP_Dropdown.DropdownItem dropdownItem = this.CreateItem(itemTemplate);
    dropdownItem.rectTransform.SetParent(itemTemplate.rectTransform.parent, false);
    dropdownItem.gameObject.SetActive(true);
    dropdownItem.gameObject.name = $"Item {items.Count.ToString()}{(data.text != null ? ": " + data.text : "")}";
    if ((UnityEngine.Object) dropdownItem.toggle != (UnityEngine.Object) null)
      dropdownItem.toggle.isOn = false;
    if ((bool) (UnityEngine.Object) dropdownItem.text)
      dropdownItem.text.text = data.text;
    if ((bool) (UnityEngine.Object) dropdownItem.image)
    {
      dropdownItem.image.sprite = data.image;
      dropdownItem.image.enabled = (UnityEngine.Object) dropdownItem.image.sprite != (UnityEngine.Object) null;
    }
    items.Add(dropdownItem);
    return dropdownItem;
  }

  private void AlphaFadeList(float duration, float alpha)
  {
    CanvasGroup component = this.m_Dropdown.GetComponent<CanvasGroup>();
    this.AlphaFadeList(duration, component.alpha, alpha);
  }

  private void AlphaFadeList(float duration, float start, float end)
  {
    if (end.Equals(start))
      return;
    FloatTween info = new FloatTween()
    {
      duration = duration,
      startValue = start,
      targetValue = end
    };
    info.AddOnChangedCallback(new UnityAction<float>(this.SetAlpha));
    info.ignoreTimeScale = true;
    this.m_AlphaTweenRunner.StartTween(info);
  }

  private void SetAlpha(float alpha)
  {
    if (!(bool) (UnityEngine.Object) this.m_Dropdown)
      return;
    this.m_Dropdown.GetComponent<CanvasGroup>().alpha = alpha;
  }

  public void Hide()
  {
    if ((UnityEngine.Object) this.m_Dropdown != (UnityEngine.Object) null)
    {
      this.AlphaFadeList(0.15f, 0.0f);
      if (this.IsActive())
        this.StartCoroutine((IEnumerator) this.DelayedDestroyDropdownList(0.15f));
    }
    if ((UnityEngine.Object) this.m_Blocker != (UnityEngine.Object) null)
      this.DestroyBlocker(this.m_Blocker);
    this.m_Blocker = (GameObject) null;
    this.Select();
  }

  private IEnumerator DelayedDestroyDropdownList(float delay)
  {
    yield return (object) new WaitForSeconds(delay);
    for (int index = 0; index < this.m_Items.Count; ++index)
    {
      if ((UnityEngine.Object) this.m_Items[index] != (UnityEngine.Object) null)
        this.DestroyItem(this.m_Items[index]);
      this.m_Items.Clear();
    }
    if ((UnityEngine.Object) this.m_Dropdown != (UnityEngine.Object) null)
      this.DestroyDropdownList(this.m_Dropdown);
    this.m_Dropdown = (GameObject) null;
  }

  private void OnSelectItem(Toggle toggle)
  {
    if (!toggle.isOn)
      toggle.isOn = true;
    int num = -1;
    Transform transform = toggle.transform;
    Transform parent = transform.parent;
    for (int index = 0; index < parent.childCount; ++index)
    {
      if ((UnityEngine.Object) parent.GetChild(index) == (UnityEngine.Object) transform)
      {
        num = index - 1;
        break;
      }
    }
    if (num < 0)
      return;
    this.value = num;
    this.Hide();
  }

  protected internal class DropdownItem : 
    MonoBehaviour,
    IPointerEnterHandler,
    IEventSystemHandler,
    ICancelHandler
  {
    [SerializeField]
    private TMP_Text m_Text;
    [SerializeField]
    private Image m_Image;
    [SerializeField]
    private RectTransform m_RectTransform;
    [SerializeField]
    private Toggle m_Toggle;

    public TMP_Text text
    {
      get => this.m_Text;
      set => this.m_Text = value;
    }

    public Image image
    {
      get => this.m_Image;
      set => this.m_Image = value;
    }

    public RectTransform rectTransform
    {
      get => this.m_RectTransform;
      set => this.m_RectTransform = value;
    }

    public Toggle toggle
    {
      get => this.m_Toggle;
      set => this.m_Toggle = value;
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
      EventSystem.current.SetSelectedGameObject(this.gameObject);
    }

    public virtual void OnCancel(BaseEventData eventData)
    {
      TMP_Dropdown componentInParent = this.GetComponentInParent<TMP_Dropdown>();
      if (!(bool) (UnityEngine.Object) componentInParent)
        return;
      componentInParent.Hide();
    }
  }

  [Serializable]
  public class OptionData
  {
    [SerializeField]
    private string m_Text;
    [SerializeField]
    private Sprite m_Image;

    public string text
    {
      get => this.m_Text;
      set => this.m_Text = value;
    }

    public Sprite image
    {
      get => this.m_Image;
      set => this.m_Image = value;
    }

    public OptionData()
    {
    }

    public OptionData(string text) => this.text = text;

    public OptionData(Sprite image) => this.image = image;

    public OptionData(string text, Sprite image)
    {
      this.text = text;
      this.image = image;
    }
  }

  [Serializable]
  public class OptionDataList
  {
    [SerializeField]
    private List<TMP_Dropdown.OptionData> m_Options;

    public List<TMP_Dropdown.OptionData> options
    {
      get => this.m_Options;
      set => this.m_Options = value;
    }

    public OptionDataList() => this.options = new List<TMP_Dropdown.OptionData>();
  }

  [Serializable]
  public class DropdownEvent : UnityEvent<int>
  {
  }
}
