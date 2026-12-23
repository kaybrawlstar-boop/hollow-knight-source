// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_DefaultControls
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

public static class TMP_DefaultControls
{
  private const float kWidth = 160f;
  private const float kThickHeight = 30f;
  private const float kThinHeight = 20f;
  private static Vector2 s_ThickElementSize = new Vector2(160f, 30f);
  private static Vector2 s_ThinElementSize = new Vector2(160f, 20f);
  private static Color s_DefaultSelectableColor = new Color(1f, 1f, 1f, 1f);
  private static Color s_TextColor = new Color(0.196078435f, 0.196078435f, 0.196078435f, 1f);

  private static GameObject CreateUIElementRoot(string name, Vector2 size)
  {
    GameObject uiElementRoot = new GameObject(name);
    uiElementRoot.AddComponent<RectTransform>().sizeDelta = size;
    return uiElementRoot;
  }

  private static GameObject CreateUIObject(string name, GameObject parent)
  {
    GameObject child = new GameObject(name);
    child.AddComponent<RectTransform>();
    TMP_DefaultControls.SetParentAndAlign(child, parent);
    return child;
  }

  private static void SetDefaultTextValues(TMP_Text lbl)
  {
    lbl.color = TMP_DefaultControls.s_TextColor;
    lbl.fontSize = 14f;
  }

  private static void SetDefaultColorTransitionValues(Selectable slider)
  {
    ColorBlock colors = slider.colors with
    {
      highlightedColor = new Color(0.882f, 0.882f, 0.882f),
      pressedColor = new Color(0.698f, 0.698f, 0.698f),
      disabledColor = new Color(0.521f, 0.521f, 0.521f)
    };
  }

  private static void SetParentAndAlign(GameObject child, GameObject parent)
  {
    if ((Object) parent == (Object) null)
      return;
    child.transform.SetParent(parent.transform, false);
    TMP_DefaultControls.SetLayerRecursively(child, parent.layer);
  }

  private static void SetLayerRecursively(GameObject go, int layer)
  {
    go.layer = layer;
    Transform transform = go.transform;
    for (int index = 0; index < transform.childCount; ++index)
      TMP_DefaultControls.SetLayerRecursively(transform.GetChild(index).gameObject, layer);
  }

  public static GameObject CreateScrollbar(TMP_DefaultControls.Resources resources)
  {
    GameObject uiElementRoot = TMP_DefaultControls.CreateUIElementRoot("Scrollbar", TMP_DefaultControls.s_ThinElementSize);
    GameObject uiObject1 = TMP_DefaultControls.CreateUIObject("Sliding Area", uiElementRoot);
    GameObject uiObject2 = TMP_DefaultControls.CreateUIObject("Handle", uiObject1);
    Image image1 = uiElementRoot.AddComponent<Image>();
    image1.sprite = resources.background;
    image1.type = Image.Type.Sliced;
    image1.color = TMP_DefaultControls.s_DefaultSelectableColor;
    Image image2 = uiObject2.AddComponent<Image>();
    image2.sprite = resources.standard;
    image2.type = Image.Type.Sliced;
    image2.color = TMP_DefaultControls.s_DefaultSelectableColor;
    RectTransform component1 = uiObject1.GetComponent<RectTransform>();
    component1.sizeDelta = new Vector2(-20f, -20f);
    component1.anchorMin = Vector2.zero;
    component1.anchorMax = Vector2.one;
    RectTransform component2 = uiObject2.GetComponent<RectTransform>();
    component2.sizeDelta = new Vector2(20f, 20f);
    Scrollbar slider = uiElementRoot.AddComponent<Scrollbar>();
    slider.handleRect = component2;
    slider.targetGraphic = (Graphic) image2;
    TMP_DefaultControls.SetDefaultColorTransitionValues((Selectable) slider);
    return uiElementRoot;
  }

  public static GameObject CreateInputField(TMP_DefaultControls.Resources resources)
  {
    GameObject uiElementRoot = TMP_DefaultControls.CreateUIElementRoot("TextMeshPro - InputField", TMP_DefaultControls.s_ThickElementSize);
    GameObject uiObject1 = TMP_DefaultControls.CreateUIObject("Text Area", uiElementRoot);
    GameObject uiObject2 = TMP_DefaultControls.CreateUIObject("Placeholder", uiObject1);
    GameObject uiObject3 = TMP_DefaultControls.CreateUIObject("Text", uiObject1);
    Image image = uiElementRoot.AddComponent<Image>();
    image.sprite = resources.inputField;
    image.type = Image.Type.Sliced;
    image.color = TMP_DefaultControls.s_DefaultSelectableColor;
    TMP_InputField slider = uiElementRoot.AddComponent<TMP_InputField>();
    TMP_DefaultControls.SetDefaultColorTransitionValues((Selectable) slider);
    uiObject1.AddComponent<RectMask2D>();
    RectTransform component1 = uiObject1.GetComponent<RectTransform>();
    component1.anchorMin = Vector2.zero;
    component1.anchorMax = Vector2.one;
    component1.sizeDelta = Vector2.zero;
    component1.offsetMin = new Vector2(10f, 6f);
    component1.offsetMax = new Vector2(-10f, -7f);
    TextMeshProUGUI lbl = uiObject3.AddComponent<TextMeshProUGUI>();
    lbl.text = "";
    lbl.enableWordWrapping = false;
    lbl.extraPadding = true;
    lbl.richText = true;
    TMP_DefaultControls.SetDefaultTextValues((TMP_Text) lbl);
    TextMeshProUGUI textMeshProUgui = uiObject2.AddComponent<TextMeshProUGUI>();
    textMeshProUgui.text = "Enter text...";
    textMeshProUgui.fontSize = 14f;
    textMeshProUgui.fontStyle = FontStyles.Italic;
    textMeshProUgui.enableWordWrapping = false;
    textMeshProUgui.extraPadding = true;
    Color color = lbl.color;
    color.a *= 0.5f;
    textMeshProUgui.color = color;
    RectTransform component2 = uiObject3.GetComponent<RectTransform>();
    component2.anchorMin = Vector2.zero;
    component2.anchorMax = Vector2.one;
    component2.sizeDelta = Vector2.zero;
    component2.offsetMin = new Vector2(0.0f, 0.0f);
    component2.offsetMax = new Vector2(0.0f, 0.0f);
    RectTransform component3 = uiObject2.GetComponent<RectTransform>();
    component3.anchorMin = Vector2.zero;
    component3.anchorMax = Vector2.one;
    component3.sizeDelta = Vector2.zero;
    component3.offsetMin = new Vector2(0.0f, 0.0f);
    component3.offsetMax = new Vector2(0.0f, 0.0f);
    slider.textViewport = component1;
    slider.textComponent = (TMP_Text) lbl;
    slider.placeholder = (Graphic) textMeshProUgui;
    return uiElementRoot;
  }

  public static GameObject CreateDropdown(TMP_DefaultControls.Resources resources)
  {
    GameObject uiElementRoot = TMP_DefaultControls.CreateUIElementRoot("Dropdown", TMP_DefaultControls.s_ThickElementSize);
    GameObject uiObject1 = TMP_DefaultControls.CreateUIObject("Label", uiElementRoot);
    GameObject uiObject2 = TMP_DefaultControls.CreateUIObject("Arrow", uiElementRoot);
    GameObject uiObject3 = TMP_DefaultControls.CreateUIObject("Template", uiElementRoot);
    GameObject uiObject4 = TMP_DefaultControls.CreateUIObject("Viewport", uiObject3);
    GameObject uiObject5 = TMP_DefaultControls.CreateUIObject("Content", uiObject4);
    GameObject uiObject6 = TMP_DefaultControls.CreateUIObject("Item", uiObject5);
    GameObject uiObject7 = TMP_DefaultControls.CreateUIObject("Item Background", uiObject6);
    GameObject uiObject8 = TMP_DefaultControls.CreateUIObject("Item Checkmark", uiObject6);
    GameObject uiObject9 = TMP_DefaultControls.CreateUIObject("Item Label", uiObject6);
    GameObject scrollbar = TMP_DefaultControls.CreateScrollbar(resources);
    scrollbar.name = "Scrollbar";
    TMP_DefaultControls.SetParentAndAlign(scrollbar, uiObject3);
    Scrollbar component1 = scrollbar.GetComponent<Scrollbar>();
    component1.SetDirection(Scrollbar.Direction.BottomToTop, true);
    RectTransform component2 = scrollbar.GetComponent<RectTransform>();
    component2.anchorMin = Vector2.right;
    component2.anchorMax = Vector2.one;
    component2.pivot = Vector2.one;
    component2.sizeDelta = new Vector2(component2.sizeDelta.x, 0.0f);
    TextMeshProUGUI lbl1 = uiObject9.AddComponent<TextMeshProUGUI>();
    TMP_DefaultControls.SetDefaultTextValues((TMP_Text) lbl1);
    lbl1.alignment = TextAlignmentOptions.Left;
    Image image1 = uiObject7.AddComponent<Image>();
    image1.color = (Color) new Color32((byte) 245, (byte) 245, (byte) 245, byte.MaxValue);
    Image image2 = uiObject8.AddComponent<Image>();
    image2.sprite = resources.checkmark;
    Toggle toggle = uiObject6.AddComponent<Toggle>();
    toggle.targetGraphic = (Graphic) image1;
    toggle.graphic = (Graphic) image2;
    toggle.isOn = true;
    Image image3 = uiObject3.AddComponent<Image>();
    image3.sprite = resources.standard;
    image3.type = Image.Type.Sliced;
    ScrollRect scrollRect = uiObject3.AddComponent<ScrollRect>();
    scrollRect.content = (RectTransform) uiObject5.transform;
    scrollRect.viewport = (RectTransform) uiObject4.transform;
    scrollRect.horizontal = false;
    scrollRect.movementType = ScrollRect.MovementType.Clamped;
    scrollRect.verticalScrollbar = component1;
    scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
    scrollRect.verticalScrollbarSpacing = -3f;
    uiObject4.AddComponent<Mask>().showMaskGraphic = false;
    Image image4 = uiObject4.AddComponent<Image>();
    image4.sprite = resources.mask;
    image4.type = Image.Type.Sliced;
    TextMeshProUGUI lbl2 = uiObject1.AddComponent<TextMeshProUGUI>();
    TMP_DefaultControls.SetDefaultTextValues((TMP_Text) lbl2);
    lbl2.alignment = TextAlignmentOptions.Left;
    uiObject2.AddComponent<Image>().sprite = resources.dropdown;
    Image image5 = uiElementRoot.AddComponent<Image>();
    image5.sprite = resources.standard;
    image5.color = TMP_DefaultControls.s_DefaultSelectableColor;
    image5.type = Image.Type.Sliced;
    TMP_Dropdown slider = uiElementRoot.AddComponent<TMP_Dropdown>();
    slider.targetGraphic = (Graphic) image5;
    TMP_DefaultControls.SetDefaultColorTransitionValues((Selectable) slider);
    slider.template = uiObject3.GetComponent<RectTransform>();
    slider.captionText = (TMP_Text) lbl2;
    slider.itemText = (TMP_Text) lbl1;
    lbl1.text = "Option A";
    slider.options.Add(new TMP_Dropdown.OptionData()
    {
      text = "Option A"
    });
    slider.options.Add(new TMP_Dropdown.OptionData()
    {
      text = "Option B"
    });
    slider.options.Add(new TMP_Dropdown.OptionData()
    {
      text = "Option C"
    });
    slider.RefreshShownValue();
    RectTransform component3 = uiObject1.GetComponent<RectTransform>();
    component3.anchorMin = Vector2.zero;
    component3.anchorMax = Vector2.one;
    component3.offsetMin = new Vector2(10f, 6f);
    component3.offsetMax = new Vector2(-25f, -7f);
    RectTransform component4 = uiObject2.GetComponent<RectTransform>();
    component4.anchorMin = new Vector2(1f, 0.5f);
    component4.anchorMax = new Vector2(1f, 0.5f);
    component4.sizeDelta = new Vector2(20f, 20f);
    component4.anchoredPosition = new Vector2(-15f, 0.0f);
    RectTransform component5 = uiObject3.GetComponent<RectTransform>();
    component5.anchorMin = new Vector2(0.0f, 0.0f);
    component5.anchorMax = new Vector2(1f, 0.0f);
    component5.pivot = new Vector2(0.5f, 1f);
    component5.anchoredPosition = new Vector2(0.0f, 2f);
    component5.sizeDelta = new Vector2(0.0f, 150f);
    RectTransform component6 = uiObject4.GetComponent<RectTransform>();
    component6.anchorMin = new Vector2(0.0f, 0.0f);
    component6.anchorMax = new Vector2(1f, 1f);
    component6.sizeDelta = new Vector2(-18f, 0.0f);
    component6.pivot = new Vector2(0.0f, 1f);
    RectTransform component7 = uiObject5.GetComponent<RectTransform>();
    component7.anchorMin = new Vector2(0.0f, 1f);
    component7.anchorMax = new Vector2(1f, 1f);
    component7.pivot = new Vector2(0.5f, 1f);
    component7.anchoredPosition = new Vector2(0.0f, 0.0f);
    component7.sizeDelta = new Vector2(0.0f, 28f);
    RectTransform component8 = uiObject6.GetComponent<RectTransform>();
    component8.anchorMin = new Vector2(0.0f, 0.5f);
    component8.anchorMax = new Vector2(1f, 0.5f);
    component8.sizeDelta = new Vector2(0.0f, 20f);
    RectTransform component9 = uiObject7.GetComponent<RectTransform>();
    component9.anchorMin = Vector2.zero;
    component9.anchorMax = Vector2.one;
    component9.sizeDelta = Vector2.zero;
    RectTransform component10 = uiObject8.GetComponent<RectTransform>();
    component10.anchorMin = new Vector2(0.0f, 0.5f);
    component10.anchorMax = new Vector2(0.0f, 0.5f);
    component10.sizeDelta = new Vector2(20f, 20f);
    component10.anchoredPosition = new Vector2(10f, 0.0f);
    RectTransform component11 = uiObject9.GetComponent<RectTransform>();
    component11.anchorMin = Vector2.zero;
    component11.anchorMax = Vector2.one;
    component11.offsetMin = new Vector2(20f, 1f);
    component11.offsetMax = new Vector2(-10f, -2f);
    uiObject3.SetActive(false);
    return uiElementRoot;
  }

  public struct Resources
  {
    public Sprite standard;
    public Sprite background;
    public Sprite inputField;
    public Sprite knob;
    public Sprite checkmark;
    public Sprite dropdown;
    public Sprite mask;
  }
}
