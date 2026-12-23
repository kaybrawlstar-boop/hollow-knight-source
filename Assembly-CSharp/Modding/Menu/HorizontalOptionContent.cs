// Decompiled with JetBrains decompiler
// Type: Modding.Menu.HorizontalOptionContent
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

/// <summary>A helper class for creating horizontal menu options.</summary>
public static class HorizontalOptionContent
{
  /// <summary>Creates a horizontal option.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the option in.</param>
  /// <param name="name">The name of the option game object.</param>
  /// <param name="config">The configuration options for the horizontal option.</param>
  /// <returns></returns>
  public static ContentArea AddHorizontalOption(
    this ContentArea content,
    string name,
    HorizontalOptionConfig config)
  {
    return content.AddHorizontalOption(name, config, out MenuOptionHorizontal _);
  }

  /// <summary>Creates a horizontal option.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the option in.</param>
  /// <param name="name">The name of the option game object.</param>
  /// <param name="config">The configuration options for the horizontal option.</param>
  /// <param name="horizontalOption">The <c>MenuOptionHorizontal</c> component on the created horizontal option.</param>
  /// <returns></returns>
  public static ContentArea AddHorizontalOption(
    this ContentArea content,
    string name,
    HorizontalOptionConfig config,
    out MenuOptionHorizontal horizontalOption)
  {
    HorizontalOptionStyle horizontalOptionStyle = config.Style ?? HorizontalOptionStyle.VanillaStyle;
    GameObject target1 = new GameObject(name ?? "");
    Object.DontDestroyOnLoad((Object) target1);
    target1.transform.SetParent(content.ContentObject.transform, false);
    target1.AddComponent<CanvasRenderer>();
    RectTransform rt1 = target1.AddComponent<RectTransform>();
    horizontalOptionStyle.Size.GetBaseTransformData().Apply(rt1);
    content.Layout.ModifyNext(rt1);
    MenuOptionHorizontal optionHorizontal = target1.AddComponent<MenuOptionHorizontal>();
    optionHorizontal.optionList = config.Options;
    optionHorizontal.applySettingOn = MenuOptionHorizontal.ApplyOnType.Scroll;
    optionHorizontal.cancelAction = CancelAction.GoToExtrasMenu;
    optionHorizontal.customCancelAction = config.CancelAction;
    content.NavGraph.AddNavigationNode((Selectable) optionHorizontal);
    MenuSetting menuSetting = target1.AddComponent<MenuSetting>();
    menuSetting.settingType = MenuSetting.MenuSettingType.CustomSetting;
    menuSetting.customApplySetting = config.ApplySetting;
    menuSetting.customRefreshSetting = config.RefreshSetting;
    menuSetting.optionList = optionHorizontal;
    optionHorizontal.menuSetting = menuSetting;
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
    text1.fontSize = horizontalOptionStyle.LabelTextSize;
    text1.resizeTextMaxSize = horizontalOptionStyle.LabelTextSize;
    text1.alignment = TextAnchor.MiddleLeft;
    text1.text = config.Label;
    text1.supportRichText = true;
    text1.verticalOverflow = VerticalWrapMode.Overflow;
    text1.horizontalOverflow = HorizontalWrapMode.Overflow;
    target2.AddComponent<FixVerticalAlign>();
    GameObject target3 = new GameObject("Text");
    Object.DontDestroyOnLoad((Object) target3);
    target3.transform.SetParent(target1.transform, false);
    target3.AddComponent<CanvasRenderer>();
    RectTransform rectTransform2 = target3.AddComponent<RectTransform>();
    rectTransform2.sizeDelta = new Vector2(0.0f, 0.0f);
    rectTransform2.pivot = new Vector2(0.5f, 0.5f);
    rectTransform2.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform2.anchorMax = new Vector2(1f, 1f);
    rectTransform2.anchoredPosition = new Vector2(0.0f, 0.0f);
    Text text2 = target3.AddComponent<Text>();
    text2.font = MenuResources.TrajanRegular;
    text2.fontSize = horizontalOptionStyle.ValueTextSize;
    text2.resizeTextMaxSize = horizontalOptionStyle.ValueTextSize;
    text2.alignment = TextAnchor.MiddleRight;
    text2.text = config.Label;
    text2.supportRichText = true;
    text2.verticalOverflow = VerticalWrapMode.Overflow;
    text2.horizontalOverflow = HorizontalWrapMode.Overflow;
    target3.AddComponent<FixVerticalAlign>();
    optionHorizontal.optionText = text2;
    GameObject target4 = new GameObject("CursorLeft");
    Object.DontDestroyOnLoad((Object) target4);
    target4.transform.SetParent(target1.transform, false);
    target4.AddComponent<CanvasRenderer>();
    RectTransform rectTransform3 = target4.AddComponent<RectTransform>();
    rectTransform3.sizeDelta = new Vector2(164f, 119f);
    rectTransform3.pivot = new Vector2(0.5f, 0.5f);
    rectTransform3.anchorMin = new Vector2(0.0f, 0.5f);
    rectTransform3.anchorMax = new Vector2(0.0f, 0.5f);
    rectTransform3.anchoredPosition = new Vector2(-70f, 0.0f);
    rectTransform3.localScale = new Vector3(0.4f, 0.4f, 0.4f);
    Animator animator1 = target4.AddComponent<Animator>();
    animator1.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator1.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator1.applyRootMotion = false;
    target4.AddComponent<Image>();
    optionHorizontal.leftCursor = animator1;
    GameObject target5 = new GameObject("CursorRight");
    Object.DontDestroyOnLoad((Object) target5);
    target5.transform.SetParent(target1.transform, false);
    target5.AddComponent<CanvasRenderer>();
    RectTransform rectTransform4 = target5.AddComponent<RectTransform>();
    rectTransform4.sizeDelta = new Vector2(164f, 119f);
    rectTransform4.pivot = new Vector2(0.5f, 0.5f);
    rectTransform4.anchorMin = new Vector2(1f, 0.5f);
    rectTransform4.anchorMax = new Vector2(1f, 0.5f);
    rectTransform4.anchoredPosition = new Vector2(70f, 0.0f);
    rectTransform4.localScale = new Vector3(-0.4f, 0.4f, 0.4f);
    Animator animator2 = target5.AddComponent<Animator>();
    animator2.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator2.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator2.applyRootMotion = false;
    target5.AddComponent<Image>();
    optionHorizontal.rightCursor = animator2;
    DescriptionInfo? description = config.Description;
    if (description.HasValue)
    {
      DescriptionInfo valueOrDefault = description.GetValueOrDefault();
      DescriptionStyle descriptionStyle = valueOrDefault.Style ?? DescriptionStyle.HorizOptionSingleLineVanillaStyle;
      GameObject target6 = new GameObject("Description");
      Object.DontDestroyOnLoad((Object) target6);
      target6.transform.SetParent(target1.transform, false);
      target6.AddComponent<CanvasRenderer>();
      RectTransform rt2 = target6.AddComponent<RectTransform>();
      RectTransformData.FromSizeAndPos(descriptionStyle.Size, new AnchoredPosition(new Vector2(0.0f, 0.0f), new Vector2(0.0f, 1f), new Vector2(60f, 0.0f))).Apply(rt2);
      Animator animator3 = target6.AddComponent<Animator>();
      animator3.runtimeAnimatorController = (RuntimeAnimatorController) MenuResources.TextHideShowAnimator;
      animator3.updateMode = AnimatorUpdateMode.UnscaledTime;
      animator3.applyRootMotion = false;
      Text text3 = target6.AddComponent<Text>();
      text3.font = MenuResources.Perpetua;
      text3.fontSize = descriptionStyle.TextSize;
      text3.resizeTextMaxSize = descriptionStyle.TextSize;
      text3.alignment = descriptionStyle.TextAnchor;
      text3.text = valueOrDefault.Text;
      text3.supportRichText = true;
      text3.verticalOverflow = VerticalWrapMode.Overflow;
      text3.horizontalOverflow = HorizontalWrapMode.Wrap;
      optionHorizontal.descriptionText = animator3;
    }
    horizontalOption = optionHorizontal;
    return content;
  }
}
