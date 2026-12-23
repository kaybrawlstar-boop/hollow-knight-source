// Decompiled with JetBrains decompiler
// Type: Modding.CanvasUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Modding;

/// <summary>
///     Utility with helpful functions for drawing canvas elements on screen.
/// </summary>
[PublicAPI]
public static class CanvasUtil
{
  private static Font _trajanBold;
  private static Font _trajanNormal;
  private static readonly Dictionary<string, Font> Fonts = new Dictionary<string, Font>();

  /// <summary>Access to the TrajanBold Font</summary>
  public static Font TrajanBold
  {
    get
    {
      if (!(bool) (UnityEngine.Object) CanvasUtil._trajanBold)
        CanvasUtil.CreateFonts();
      return CanvasUtil._trajanBold;
    }
  }

  /// <summary>Access to the TrajanNormal Font</summary>
  public static Font TrajanNormal
  {
    get
    {
      if (!(bool) (UnityEngine.Object) CanvasUtil._trajanNormal)
        CanvasUtil.CreateFonts();
      return CanvasUtil._trajanNormal;
    }
  }

  /// <summary>Fetches the Trajan fonts to be cached and used.</summary>
  private static void CreateFonts()
  {
    foreach (Font font in UnityEngine.Resources.FindObjectsOfTypeAll<Font>())
    {
      if ((UnityEngine.Object) font != (UnityEngine.Object) null && font.name == "TrajanPro-Bold")
        CanvasUtil._trajanBold = font;
      if ((UnityEngine.Object) font != (UnityEngine.Object) null && font.name == "TrajanPro-Regular")
        CanvasUtil._trajanNormal = font;
    }
  }

  /// <summary>Fetches the cached font if it exists.</summary>
  /// <param name="fontName"></param>
  /// <returns>Font if found, null if not.</returns>
  public static Font GetFont(string fontName)
  {
    if (CanvasUtil.Fonts.ContainsKey(fontName))
      return CanvasUtil.Fonts[fontName];
    foreach (Font font in UnityEngine.Resources.FindObjectsOfTypeAll<Font>())
    {
      if ((UnityEngine.Object) font != (UnityEngine.Object) null && font.name == fontName)
      {
        CanvasUtil.Fonts.Add(fontName, font);
        break;
      }
    }
    return !CanvasUtil.Fonts.ContainsKey(fontName) ? (Font) null : CanvasUtil.Fonts[fontName];
  }

  /// <summary>Creates a 1px * 1px sprite of a single color.</summary>
  /// <param name="data">Optional value to control the single null sprite</param>
  /// <returns></returns>
  public static Sprite NullSprite(byte[] data = null)
  {
    Texture2D texture = new Texture2D(1, 1);
    if (data == null)
      data = new byte[4];
    texture.LoadRawTextureData(data);
    texture.Apply();
    return Sprite.Create(texture, new Rect(0.0f, 0.0f, 1f, 1f), Vector2.zero);
  }

  /// <summary>
  ///     Creates a sprite from a sub-section of the given texture.
  /// </summary>
  /// <param name="data">Sprite texture data</param>
  /// <param name="x">X location of the sprite within the texture.</param>
  /// <param name="y">Y Locaiton of the sprite within the texture.</param>
  /// <param name="width">Width of sprite</param>
  /// <param name="height">Height of sprite</param>
  /// <returns></returns>
  public static Sprite CreateSprite(byte[] data, int x, int y, int width, int height)
  {
    Texture2D texture2D = new Texture2D(1, 1);
    texture2D.LoadImage(data);
    texture2D.anisoLevel = 0;
    return Sprite.Create(texture2D, new Rect((float) x, (float) y, (float) width, (float) height), Vector2.zero);
  }

  /// <summary>Creates a base panel for other panels to use.</summary>
  /// <param name="parent">Parent Game Object under which this panel will be held</param>
  /// <param name="rd">Rectangle data for this panel</param>
  /// <returns></returns>
  public static GameObject CreateBasePanel(GameObject parent, CanvasUtil.RectData rd)
  {
    GameObject go = new GameObject();
    if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
    {
      go.transform.SetParent(parent.transform);
      go.transform.localScale = new Vector3(1f, 1f, 1f);
    }
    go.AddComponent<CanvasRenderer>();
    CanvasUtil.AddRectTransform(go, rd);
    return go;
  }

  /// <summary>
  ///     Transforms the RectData into a RectTransform for the GameObject.
  /// </summary>
  /// <param name="go">GameObject to which this rectdata should be put into.</param>
  /// <param name="rd">Rectangle Data</param>
  public static void AddRectTransform(GameObject go, CanvasUtil.RectData rd)
  {
    RectTransform rectTransform = go.AddComponent<RectTransform>();
    rectTransform.anchorMax = rd.AnchorMax;
    rectTransform.anchorMin = rd.AnchorMin;
    rectTransform.pivot = rd.AnchorPivot;
    rectTransform.sizeDelta = rd.RectSizeDelta;
    rectTransform.anchoredPosition = rd.AnchorPosition;
  }

  /// <summary>
  ///     Creates a Canvas Element that is scaled to the parent's size.
  /// </summary>
  /// <param name="renderMode">Render Mode to Use</param>
  /// <param name="referencePixelsPerUnit"></param>
  /// <returns></returns>
  public static GameObject CreateCanvas(RenderMode renderMode, int referencePixelsPerUnit)
  {
    GameObject canvas = CanvasUtil.CreateCanvas(renderMode);
    canvas.GetComponent<CanvasScaler>().referencePixelsPerUnit = (float) referencePixelsPerUnit;
    return canvas;
  }

  /// <summary>Creates a Canvas Element.</summary>
  /// <param name="renderMode">RenderMode to Use</param>
  /// <param name="size">Size of the Canvas</param>
  /// <returns></returns>
  public static GameObject CreateCanvas(RenderMode renderMode, Vector2 size)
  {
    GameObject canvas = CanvasUtil.CreateCanvas(renderMode);
    canvas.GetComponent<CanvasScaler>().referenceResolution = size;
    return canvas;
  }

  private static GameObject CreateCanvas(RenderMode renderMode)
  {
    GameObject canvas = new GameObject();
    canvas.AddComponent<Canvas>().renderMode = renderMode;
    canvas.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
    canvas.AddComponent<GraphicRaycaster>();
    canvas.AddComponent<CanvasGroup>();
    return canvas;
  }

  /// <summary>Creates a Text Object</summary>
  /// <param name="parent">The GameObject that this text will be put into.</param>
  /// <param name="text">The text that will be shown with this object</param>
  /// <param name="fontSize">The text's font size.</param>
  /// <param name="textAnchor">The location within the rectData where the text anchor should be.</param>
  /// <param name="rectData">Rectangle Data to describe the Text Panel.</param>
  /// <param name="font">The Font to use</param>
  /// <returns></returns>
  public static GameObject CreateTextPanel(
    GameObject parent,
    string text,
    int fontSize,
    TextAnchor textAnchor,
    CanvasUtil.RectData rectData,
    Font font)
  {
    GameObject basePanel = CanvasUtil.CreateBasePanel(parent, rectData);
    Text text1 = basePanel.AddComponent<Text>();
    text1.font = font;
    text1.text = text;
    text1.supportRichText = true;
    text1.fontSize = fontSize;
    text1.alignment = textAnchor;
    return basePanel;
  }

  /// <summary>Creates a Text Object</summary>
  /// <param name="parent">The GameObject that this text will be put into.</param>
  /// <param name="text">The text that will be shown with this object</param>
  /// <param name="fontSize">The text's font size.</param>
  /// <param name="textAnchor">The location within the rectData where the text anchor should be.</param>
  /// <param name="rectData">Rectangle Data to describe the Text Panel.</param>
  /// <param name="bold">If True, TrajanBold will be the font used, else TrajanNormal</param>
  /// <returns></returns>
  public static GameObject CreateTextPanel(
    GameObject parent,
    string text,
    int fontSize,
    TextAnchor textAnchor,
    CanvasUtil.RectData rectData,
    bool bold = true)
  {
    return CanvasUtil.CreateTextPanel(parent, text, fontSize, textAnchor, rectData, bold ? CanvasUtil.TrajanBold : CanvasUtil.TrajanNormal);
  }

  /// <summary>Creates an Image Panel</summary>
  /// <param name="parent">The Parent GameObject for this image.</param>
  /// <param name="sprite">The Image/Sprite to use</param>
  /// <param name="rectData">The rectangle description for this sprite to inhabit</param>
  /// <returns></returns>
  public static GameObject CreateImagePanel(
    GameObject parent,
    Sprite sprite,
    CanvasUtil.RectData rectData)
  {
    GameObject basePanel = CanvasUtil.CreateBasePanel(parent, rectData);
    Image image = basePanel.AddComponent<Image>();
    image.sprite = sprite;
    image.preserveAspect = true;
    image.useSpriteMesh = true;
    return basePanel;
  }

  /// <summary>Creates a Button</summary>
  /// <param name="parent">The Parent GameObject for this Button</param>
  /// <param name="action">Action to take when butotn is clicked</param>
  /// <param name="id">Id passed to the action</param>
  /// <param name="spr">Sprite to use for the button</param>
  /// <param name="text">Text for the button</param>
  /// <param name="fontSize">Size of the Text</param>
  /// <param name="textAnchor">Where to Anchor the text within the button</param>
  /// <param name="rectData">The rectangle description for this button</param>
  /// <param name="bold">If Set, uses Trajan-Bold, else Trajan for the font</param>
  /// <param name="extraSprites">
  ///     Size 3 array of other sprite states for the button.  0 = Highlighted Sprite, 1 = Pressed
  ///     Sprited, 2 = Disabled Sprite
  /// </param>
  /// <returns></returns>
  public static GameObject CreateButton(
    GameObject parent,
    Action<int> action,
    int id,
    Sprite spr,
    string text,
    int fontSize,
    TextAnchor textAnchor,
    CanvasUtil.RectData rectData,
    bool bold = true,
    params Sprite[] extraSprites)
  {
    GameObject basePanel = CanvasUtil.CreateBasePanel(parent, rectData);
    CanvasUtil.CreateTextPanel(basePanel, text, fontSize, textAnchor, rectData, bold);
    Image image = basePanel.AddComponent<Image>();
    image.sprite = spr;
    Button button = basePanel.AddComponent<Button>();
    button.targetGraphic = (Graphic) image;
    button.onClick.AddListener((UnityAction) (() => action(id)));
    if (extraSprites.Length == 3)
    {
      button.transition = Selectable.Transition.SpriteSwap;
      button.targetGraphic = (Graphic) image;
      SpriteState spriteState = new SpriteState()
      {
        highlightedSprite = extraSprites[0],
        pressedSprite = extraSprites[1],
        disabledSprite = extraSprites[2]
      };
      button.spriteState = spriteState;
      return basePanel;
    }
    button.transition = Selectable.Transition.None;
    return basePanel;
  }

  /// <summary>Creates a checkbox</summary>
  /// <param name="parent">The Parent GameObject for this Checkbox</param>
  /// <param name="action">Action to take when butotn is clicked</param>
  /// <param name="boxBgSprite">Sprite to use for the background of the box</param>
  /// <param name="boxFgSprite">Sprite to use for the foreground of the box</param>
  /// <param name="text">Text for the Checkbox</param>
  /// <param name="fontSize">Size of the Text</param>
  /// <param name="textAnchor">Where to Anchor the text within the checkbox</param>
  /// <param name="rectData">The rectangle description for this checkbox</param>
  /// <param name="bold">If Set, uses Trajan-Bold, else Trajan for the font</param>
  /// <param name="isOn">Determines if the initial state of the checkbox is checked or not</param>
  /// <returns></returns>
  public static GameObject CreateToggle(
    GameObject parent,
    Action<bool> action,
    Sprite boxBgSprite,
    Sprite boxFgSprite,
    string text,
    int fontSize,
    TextAnchor textAnchor,
    CanvasUtil.RectData rectData,
    bool bold = true,
    bool isOn = false)
  {
    GameObject basePanel = CanvasUtil.CreateBasePanel(parent, rectData);
    GameObject imagePanel1 = CanvasUtil.CreateImagePanel(basePanel, boxBgSprite, rectData);
    GameObject imagePanel2 = CanvasUtil.CreateImagePanel(imagePanel1, boxFgSprite, rectData);
    Toggle toggle = basePanel.AddComponent<Toggle>();
    toggle.isOn = isOn;
    toggle.targetGraphic = (Graphic) imagePanel1.GetComponent<Image>();
    toggle.graphic = (Graphic) imagePanel2.GetComponent<Image>();
    toggle.transition = Selectable.Transition.ColorTint;
    ColorBlock colorBlock = new ColorBlock()
    {
      normalColor = new Color(1f, 1f, 1f, 1f),
      highlightedColor = new Color(1f, 1f, 1f, 1f),
      pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f),
      disabledColor = new Color(0.8f, 0.8f, 0.8f, 0.5f),
      fadeDuration = 0.1f
    };
    toggle.colors = colorBlock;
    toggle.onValueChanged.AddListener((UnityAction<bool>) (b => action(b)));
    ToggleGroup component = parent.GetComponent<ToggleGroup>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return basePanel;
    toggle.group = component;
    return basePanel;
  }

  /// <summary>
  ///     Allows for a radio button style group of toggles where only 1 can be toggled at once.
  /// </summary>
  /// <returns></returns>
  public static GameObject CreateToggleGroup()
  {
    GameObject go = new GameObject();
    CanvasUtil.AddRectTransform(go, new CanvasUtil.RectData(new Vector2(0.0f, 0.0f), new Vector2(0.0f, 0.0f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f)));
    go.AddComponent<ToggleGroup>();
    return go;
  }

  /// <summary>
  ///     Hides everything in this object and children objects that goes outside this objects rect
  /// </summary>
  /// <param name="parent">Parent Object for this Panel</param>
  /// <param name="rectData">Describes the panel's rectangle</param>
  /// <returns></returns>
  public static GameObject CreateRectMask2DPanel(GameObject parent, CanvasUtil.RectData rectData)
  {
    GameObject basePanel = CanvasUtil.CreateBasePanel(parent, rectData);
    basePanel.AddComponent<RectMask2D>();
    return basePanel;
  }

  /// <summary>Fades the Canvas Group In When it is &lt; 1f</summary>
  /// <param name="cg"></param>
  /// <returns></returns>
  public static IEnumerator FadeInCanvasGroup(CanvasGroup cg)
  {
    float loopFailsafe = 0.0f;
    cg.alpha = 0.0f;
    cg.gameObject.SetActive(true);
    while ((double) cg.alpha < 1.0)
    {
      cg.alpha += Time.unscaledDeltaTime * 3.2f;
      loopFailsafe += Time.unscaledDeltaTime;
      if ((double) cg.alpha >= 0.949999988079071)
      {
        cg.alpha = 1f;
        break;
      }
      if ((double) loopFailsafe < 2.0)
        yield return (object) null;
      else
        break;
    }
    cg.alpha = 1f;
    cg.interactable = true;
    cg.gameObject.SetActive(true);
    yield return (object) null;
  }

  /// <summary>Fades the Canvas Group Out When it is &gt; .05f</summary>
  /// <param name="cg"></param>
  /// <returns></returns>
  public static IEnumerator FadeOutCanvasGroup(CanvasGroup cg)
  {
    float loopFailsafe = 0.0f;
    cg.interactable = false;
    while ((double) cg.alpha > 0.05000000074505806)
    {
      cg.alpha -= Time.unscaledDeltaTime * 3.2f;
      loopFailsafe += Time.unscaledDeltaTime;
      if ((double) cg.alpha > 0.05000000074505806 && (double) loopFailsafe < 2.0)
        yield return (object) null;
      else
        break;
    }
    cg.alpha = 0.0f;
    cg.gameObject.SetActive(false);
    yield return (object) null;
  }

  /// <summary>Rectangle Helper Class</summary>
  public class RectData
  {
    /// <summary>Describes on of the X,Y Positions of the Element</summary>
    public Vector2 AnchorMax;
    /// <summary>Describes on of the X,Y Positions of the Element</summary>
    public Vector2 AnchorMin;
    /// <summary>
    /// </summary>
    public Vector2 AnchorPivot;
    /// <summary>
    ///     Relative Offset Postion where Element is anchored as compared to Min / Max
    /// </summary>
    public Vector2 AnchorPosition;
    /// <summary>
    ///     Difference in size of the rectangle as compared to it's parent.
    /// </summary>
    public Vector2 RectSizeDelta;

    /// <inheritdoc />
    /// <summary>
    ///     Describes a Rectangle's relative size, shape, and relative position to it's parent.
    /// </summary>
    /// <param name="sizeDelta">
    ///     sizeDelta is size of the difference of the anchors multiplied by screen size so
    ///     the sizeDelta width is actually = ((anchorMax.x-anchorMin.x)*screenWidth) + sizeDelta.x
    ///     so assuming a streched horizontally rectTransform on a 1920 screen, this would be
    ///     ((1-0)*1920)+sizeDelta.x
    ///     1920 + sizeDelta.x
    ///     so if you wanted a 100pixel wide box in the center of the screen you'd do -1820, height as 1920+-1820 = 100
    ///     and if you wanted a fullscreen wide box, its just 0 because 1920+0 = 1920
    ///     the same applies for height
    /// </param>
    /// <param name="anchorPosition">Relative Offset Postion where Element is anchored as compared to Min / Max</param>
    public RectData(Vector2 sizeDelta, Vector2 anchorPosition)
      : this(sizeDelta, anchorPosition, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f))
    {
    }

    /// <inheritdoc />
    /// <summary>
    ///     Describes a Rectangle's relative size, shape, and relative position to it's parent.
    /// </summary>
    /// <param name="sizeDelta">
    ///     sizeDelta is size of the difference of the anchors multiplied by screen size so
    ///     the sizeDelta width is actually = ((anchorMax.x-anchorMin.x)*screenWidth) + sizeDelta.x
    ///     so assuming a streched horizontally rectTransform on a 1920 screen, this would be
    ///     ((1-0)*1920)+sizeDelta.x
    ///     1920 + sizeDelta.x
    ///     so if you wanted a 100pixel wide box in the center of the screen you'd do -1820, height as 1920+-1820 = 100
    ///     and if you wanted a fullscreen wide box, its just 0 because 1920+0 = 1920
    ///     the same applies for height
    /// </param>
    /// <param name="anchorPosition">Relative Offset Postion where Element is anchored as compared to Min / Max</param>
    /// <param name="min">
    ///     Describes 1 corner of the rectangle
    ///     0,0 = bottom left
    ///     0,1 = top left
    ///     1,0 = bottom right
    ///     1,1 = top right
    /// </param>
    /// <param name="max">
    ///     Describes 1 corner of the rectangle
    ///     0,0 = bottom left
    ///     0,1 = top left
    ///     1,0 = bottom right
    ///     1,1 = top right
    /// </param>
    public RectData(Vector2 sizeDelta, Vector2 anchorPosition, Vector2 min, Vector2 max)
      : this(sizeDelta, anchorPosition, min, max, new Vector2(0.5f, 0.5f))
    {
    }

    /// <summary>
    ///     Describes a Rectangle's relative size, shape, and relative position to it's parent.
    /// </summary>
    /// <param name="sizeDelta">
    ///     sizeDelta is size of the difference of the anchors multiplied by screen size so
    ///     the sizeDelta width is actually = ((anchorMax.x-anchorMin.x)*screenWidth) + sizeDelta.x
    ///     so assuming a streched horizontally rectTransform on a 1920 screen, this would be
    ///     ((1-0)*1920)+sizeDelta.x
    ///     1920 + sizeDelta.x
    ///     so if you wanted a 100pixel wide box in the center of the screen you'd do -1820, height as 1920+-1820 = 100
    ///     and if you wanted a fullscreen wide box, its just 0 because 1920+0 = 1920
    ///     the same applies for height
    /// </param>
    /// <param name="anchorPosition">Relative Offset Postion where Element is anchored as compared to Min / Max</param>
    /// <param name="min">
    ///     Describes 1 corner of the rectangle
    ///     0,0 = bottom left
    ///     0,1 = top left
    ///     1,0 = bottom right
    ///     1,1 = top right
    /// </param>
    /// <param name="max">
    ///     Describes 1 corner of the rectangle
    ///     0,0 = bottom left
    ///     0,1 = top left
    ///     1,0 = bottom right
    ///     1,1 = top right
    /// </param>
    /// <param name="pivot">Controls the location to use to rotate the rectangle if necessary.</param>
    public RectData(
      Vector2 sizeDelta,
      Vector2 anchorPosition,
      Vector2 min,
      Vector2 max,
      Vector2 pivot)
    {
      this.RectSizeDelta = sizeDelta;
      this.AnchorPosition = anchorPosition;
      this.AnchorMin = min;
      this.AnchorMax = max;
      this.AnchorPivot = pivot;
    }
  }
}
