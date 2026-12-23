// Decompiled with JetBrains decompiler
// Type: Modding.Menu.MenuButtonContent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using Modding.Menu.Config;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>A helper class for creating menu buttons.</summary>
public static class MenuButtonContent
{
  /// <summary>Creates a menu button.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the button in.</param>
  /// <param name="name">The name of the button game object.</param>
  /// <param name="config">The configuration options for the menu button.</param>
  /// <returns></returns>
  public static ContentArea AddMenuButton(
    this ContentArea content,
    string name,
    MenuButtonConfig config)
  {
    return content.AddMenuButton(name, config, out MenuButton _);
  }

  /// <summary>Creates a menu button.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the button in.</param>
  /// <param name="name">The name of the button game object.</param>
  /// <param name="config">The configuration options for the menu button.</param>
  /// <param name="button">The <c>MenuButton</c> component on the created menu button.</param>
  /// <returns></returns>
  public static ContentArea AddMenuButton(
    this ContentArea content,
    string name,
    MenuButtonConfig config,
    out MenuButton button)
  {
    MenuButtonStyle menuButtonStyle = config.Style ?? MenuButtonStyle.VanillaStyle;
    GameObject target1 = new GameObject(name ?? "");
    Object.DontDestroyOnLoad((Object) target1);
    target1.transform.SetParent(content.ContentObject.transform, false);
    target1.AddComponent<CanvasRenderer>();
    RectTransform rt1 = target1.AddComponent<RectTransform>();
    new RelVector2(new RelLength(0.0f, 1f), menuButtonStyle.Height).GetBaseTransformData().Apply(rt1);
    content.Layout.ModifyNext(rt1);
    MenuButton menuButton = target1.AddComponent<MenuButton>();
    menuButton.buttonType = MenuButton.MenuButtonType.CustomSubmit;
    menuButton.submitAction = config.SubmitAction;
    menuButton.cancelAction = CancelAction.GoToExtrasMenu;
    menuButton.proceed = config.Proceed;
    menuButton.customCancelAction = config.CancelAction;
    content.NavGraph.AddNavigationNode((Selectable) menuButton);
    GameObject target2 = new GameObject("Label");
    Object.DontDestroyOnLoad((Object) target2);
    target2.transform.SetParent(target1.transform, false);
    target2.AddComponent<CanvasRenderer>();
    RectTransform rectTransform1 = target2.AddComponent<RectTransform>();
    rectTransform1.sizeDelta = new Vector2(0.0f, 0.0f);
    rectTransform1.pivot = new Vector2(0.5f, 0.5f);
    rectTransform1.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform1.anchorMax = new Vector2(1f, 1f);
    rectTransform1.anchoredPosition = new Vector2(0.0f, 0.0f);
    Text text1 = target2.AddComponent<Text>();
    text1.font = MenuResources.TrajanBold;
    text1.fontSize = menuButtonStyle.TextSize;
    text1.resizeTextMaxSize = menuButtonStyle.TextSize;
    text1.alignment = TextAnchor.MiddleCenter;
    text1.text = config.Label;
    text1.supportRichText = true;
    text1.verticalOverflow = VerticalWrapMode.Overflow;
    text1.horizontalOverflow = HorizontalWrapMode.Overflow;
    target2.AddComponent<FixVerticalAlign>();
    target2.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
    GameObject target3 = new GameObject("CursorLeft");
    Object.DontDestroyOnLoad((Object) target3);
    target3.transform.SetParent(target2.transform, false);
    target3.AddComponent<CanvasRenderer>();
    RectTransform rectTransform2 = target3.AddComponent<RectTransform>();
    rectTransform2.sizeDelta = new Vector2(164f, 119f);
    rectTransform2.pivot = new Vector2(0.5f, 0.5f);
    rectTransform2.anchorMin = new Vector2(0.0f, 0.5f);
    rectTransform2.anchorMax = new Vector2(0.0f, 0.5f);
    rectTransform2.anchoredPosition = new Vector2(-65f, 0.0f);
    rectTransform2.localScale = new Vector3(0.4f, 0.4f, 0.4f);
    Animator animator1 = target3.AddComponent<Animator>();
    animator1.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator1.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator1.applyRootMotion = false;
    target3.AddComponent<Image>();
    menuButton.leftCursor = animator1;
    GameObject target4 = new GameObject("CursorRight");
    Object.DontDestroyOnLoad((Object) target4);
    target4.transform.SetParent(target2.transform, false);
    target4.AddComponent<CanvasRenderer>();
    RectTransform rectTransform3 = target4.AddComponent<RectTransform>();
    rectTransform3.sizeDelta = new Vector2(164f, 119f);
    rectTransform3.pivot = new Vector2(0.5f, 0.5f);
    rectTransform3.anchorMin = new Vector2(1f, 0.5f);
    rectTransform3.anchorMax = new Vector2(1f, 0.5f);
    rectTransform3.anchoredPosition = new Vector2(65f, 0.0f);
    rectTransform3.localScale = new Vector3(-0.4f, 0.4f, 0.4f);
    Animator animator2 = target4.AddComponent<Animator>();
    animator2.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator2.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator2.applyRootMotion = false;
    target4.AddComponent<Image>();
    menuButton.rightCursor = animator2;
    GameObject target5 = new GameObject("FlashEffect");
    Object.DontDestroyOnLoad((Object) target5);
    target5.transform.SetParent(target2.transform, false);
    target5.AddComponent<CanvasRenderer>();
    RectTransform rectTransform4 = target5.AddComponent<RectTransform>();
    rectTransform4.sizeDelta = new Vector2(0.0f, 0.0f);
    rectTransform4.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform4.anchorMax = new Vector2(1f, 1f);
    rectTransform4.anchoredPosition = new Vector2(0.0f, 0.0f);
    rectTransform4.pivot = new Vector2(0.5f, 0.5f);
    target5.AddComponent<Image>();
    Animator animator3 = target5.AddComponent<Animator>();
    animator3.runtimeAnimatorController = MenuResources.MenuButtonFlashAnimator;
    animator3.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator3.applyRootMotion = false;
    menuButton.flashEffect = animator3;
    DescriptionInfo? description = config.Description;
    if (description.HasValue)
    {
      DescriptionInfo valueOrDefault = description.GetValueOrDefault();
      DescriptionStyle descriptionStyle = valueOrDefault.Style ?? DescriptionStyle.MenuButtonSingleLineVanillaStyle;
      GameObject target6 = new GameObject("Description");
      Object.DontDestroyOnLoad((Object) target6);
      target6.transform.SetParent(target1.transform, false);
      target6.AddComponent<CanvasRenderer>();
      RectTransform rt2 = target6.AddComponent<RectTransform>();
      RectTransformData.FromSizeAndPos(descriptionStyle.Size, new AnchoredPosition(new Vector2(0.5f, 0.0f), new Vector2(0.5f, 1f))).Apply(rt2);
      Animator animator4 = target6.AddComponent<Animator>();
      animator4.runtimeAnimatorController = (RuntimeAnimatorController) MenuResources.TextHideShowAnimator;
      animator4.updateMode = AnimatorUpdateMode.UnscaledTime;
      animator4.applyRootMotion = false;
      Text text2 = target6.AddComponent<Text>();
      text2.font = MenuResources.Perpetua;
      text2.fontSize = descriptionStyle.TextSize;
      text2.resizeTextMaxSize = descriptionStyle.TextSize;
      text2.alignment = descriptionStyle.TextAnchor;
      text2.text = valueOrDefault.Text;
      text2.supportRichText = true;
      text2.verticalOverflow = VerticalWrapMode.Overflow;
      text2.horizontalOverflow = HorizontalWrapMode.Wrap;
      menuButton.descriptionText = animator4;
    }
    button = menuButton;
    return content;
  }
}
