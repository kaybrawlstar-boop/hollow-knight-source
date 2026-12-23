// Decompiled with JetBrains decompiler
// Type: Modding.Menu.KeybindContent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using Modding.Menu.Config;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>A helper class for creating keybind mapping buttons.</summary>
public static class KeybindContent
{
  /// <summary>Creates a keybind menu item.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the keybind item in.</param>
  /// <param name="name">The name of the keybind game object.</param>
  /// <param name="action">The <c>PlayerAction</c> to associate with this keybind.</param>
  /// <param name="config">The configuration options for the keybind item.</param>
  /// <returns></returns>
  public static ContentArea AddKeybind(
    this ContentArea content,
    string name,
    PlayerAction action,
    KeybindConfig config)
  {
    return content.AddKeybind(name, action, config, out MappableKey _);
  }

  /// <summary>Creates a keybind menu item.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the keybind item in.</param>
  /// <param name="name">The name of the keybind game object.</param>
  /// <param name="action">The <c>PlayerAction</c> to associate with this keybind.</param>
  /// <param name="config">The configuration options for the keybind item.</param>
  /// <param name="mappableKey">The <c>MappablKey</c> component on the created keybind item.</param>
  /// <returns></returns>
  public static ContentArea AddKeybind(
    this ContentArea content,
    string name,
    PlayerAction action,
    KeybindConfig config,
    out MappableKey mappableKey)
  {
    KeybindStyle keybindStyle = config.Style ?? KeybindStyle.VanillaStyle;
    GameObject target1 = new GameObject(name ?? "");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target1);
    target1.transform.SetParent(content.ContentObject.transform, false);
    target1.AddComponent<CanvasRenderer>();
    RectTransform rt = target1.AddComponent<RectTransform>();
    new RelVector2(new Vector2(650f, 100f)).GetBaseTransformData().Apply(rt);
    content.Layout.ModifyNext(rt);
    MappableKey mapKey = target1.AddComponent<MappableKey>();
    mapKey.InitCustomActions(action.Owner, action);
    MenuSelectable menuSelectable = (MenuSelectable) mapKey;
    menuSelectable.cancelAction = CancelAction.GoToExtrasMenu;
    menuSelectable.customCancelAction = (Action<MenuSelectable>) (_ =>
    {
      mapKey.AbortRebind();
      Action<MappableKey> cancelAction = config.CancelAction;
      if (cancelAction == null)
        return;
      cancelAction(mapKey);
    });
    content.NavGraph.AddNavigationNode((Selectable) mapKey);
    GameObject target2 = new GameObject("Text");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target2);
    target2.transform.SetParent(target1.transform, false);
    target2.AddComponent<CanvasRenderer>();
    RectTransform rectTransform1 = target2.AddComponent<RectTransform>();
    rectTransform1.sizeDelta = new Vector2(0.0f, 0.0f);
    rectTransform1.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform1.anchorMax = new Vector2(1f, 1f);
    rectTransform1.anchoredPosition = new Vector2(0.0f, 0.0f);
    rectTransform1.pivot = new Vector2(0.5f, 0.5f);
    Text text1 = target2.AddComponent<Text>();
    text1.font = MenuResources.TrajanBold;
    text1.fontSize = keybindStyle.LabelTextSize;
    text1.resizeTextMaxSize = keybindStyle.LabelTextSize;
    text1.alignment = TextAnchor.MiddleLeft;
    text1.text = config.Label;
    text1.supportRichText = true;
    text1.verticalOverflow = VerticalWrapMode.Overflow;
    text1.horizontalOverflow = HorizontalWrapMode.Overflow;
    target2.AddComponent<FixVerticalAlign>();
    GameObject target3 = new GameObject("CursorLeft");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target3);
    target3.transform.SetParent(target1.transform, false);
    target3.AddComponent<CanvasRenderer>();
    RectTransform rectTransform2 = target3.AddComponent<RectTransform>();
    rectTransform2.sizeDelta = new Vector2(154f, 112f);
    rectTransform2.pivot = new Vector2(0.5f, 0.5f);
    rectTransform2.anchorMin = new Vector2(0.0f, 0.5f);
    rectTransform2.anchorMax = new Vector2(0.0f, 0.5f);
    rectTransform2.anchoredPosition = new Vector2(-52f, 0.0f);
    rectTransform2.localScale = new Vector3(0.4f, 0.4f, 0.4f);
    Animator animator1 = target3.AddComponent<Animator>();
    animator1.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator1.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator1.applyRootMotion = false;
    target3.AddComponent<Image>();
    mapKey.leftCursor = animator1;
    GameObject target4 = new GameObject("CursorRight");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target4);
    target4.transform.SetParent(target1.transform, false);
    target4.AddComponent<CanvasRenderer>();
    RectTransform rectTransform3 = target4.AddComponent<RectTransform>();
    rectTransform3.sizeDelta = new Vector2(154f, 112f);
    rectTransform3.pivot = new Vector2(0.5f, 0.5f);
    rectTransform3.anchorMin = new Vector2(1f, 0.5f);
    rectTransform3.anchorMax = new Vector2(1f, 0.5f);
    rectTransform3.anchoredPosition = new Vector2(52f, 0.0f);
    rectTransform3.localScale = new Vector3(-0.4f, 0.4f, 0.4f);
    Animator animator2 = target4.AddComponent<Animator>();
    animator2.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator2.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator2.applyRootMotion = false;
    target4.AddComponent<Image>();
    mapKey.rightCursor = animator2;
    GameObject target5 = new GameObject("Keymap");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target5);
    target5.transform.SetParent(target1.transform, false);
    target5.AddComponent<CanvasRenderer>();
    RectTransform rectTransform4 = target5.AddComponent<RectTransform>();
    rectTransform4.sizeDelta = new Vector2(145.8f, 82.4f);
    rectTransform4.anchorMin = new Vector2(1f, 0.5f);
    rectTransform4.anchorMax = new Vector2(1f, 0.5f);
    rectTransform4.anchoredPosition = new Vector2(0.0f, 0.0f);
    rectTransform4.pivot = new Vector2(1f, 0.5f);
    Image image = target5.AddComponent<Image>();
    image.preserveAspect = true;
    mapKey.keymapSprite = image;
    GameObject target6 = new GameObject("Text");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target6);
    target6.transform.SetParent(target5.transform, false);
    target6.AddComponent<CanvasRenderer>();
    RectTransform rectTransform5 = target6.AddComponent<RectTransform>();
    rectTransform5.sizeDelta = new Vector2(65f, 60f);
    rectTransform5.anchorMin = new Vector2(0.5f, 0.5f);
    rectTransform5.anchorMin = new Vector2(0.5f, 0.5f);
    rectTransform5.anchoredPosition = new Vector2(32f, 0.0f);
    rectTransform5.pivot = new Vector2(0.5f, 0.5f);
    Text text2 = target6.AddComponent<Text>();
    text2.font = MenuResources.Perpetua;
    mapKey.keymapText = text2;
    target6.AddComponent<FixVerticalAlign>().labelFixType = FixVerticalAlign.LabelFixType.KeyMap;
    mapKey.GetBinding();
    mapKey.ShowCurrentBinding();
    mappableKey = mapKey;
    return content;
  }

  /// <summary>Creates a buttonBind menu item.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the buttonBind item in.</param>
  /// <param name="name">The name of the buttonBind game object.</param>
  /// <param name="action">The <c>PlayerAction</c> to associate with this buttonBind.</param>
  /// <param name="config">The configuration options for the buttonBind item.</param>
  /// <param name="mappableControllerButton">The <c>MappableControllerButton</c> component on the created buttonBind item.</param>
  /// <returns></returns>
  public static ContentArea AddButtonBind(
    this ContentArea content,
    string name,
    PlayerAction action,
    ButtonBindConfig config,
    out MappableControllerButton mappableControllerButton)
  {
    KeybindStyle keybindStyle = config.Style ?? KeybindStyle.VanillaStyle;
    GameObject target1 = new GameObject(name ?? "");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target1);
    target1.transform.SetParent(content.ContentObject.transform, false);
    target1.AddComponent<CanvasRenderer>();
    RectTransform rt = target1.AddComponent<RectTransform>();
    new RelVector2(new Vector2(650f, 100f)).GetBaseTransformData().Apply(rt);
    content.Layout.ModifyNext(rt);
    MappableControllerButton mapButton = target1.AddComponent<MappableControllerButton>();
    mapButton.InitCustomActions(action.Owner, action);
    MenuSelectable menuSelectable = (MenuSelectable) mapButton;
    menuSelectable.cancelAction = CancelAction.GoToExtrasMenu;
    menuSelectable.customCancelAction = (Action<MenuSelectable>) (_ =>
    {
      mapButton.AbortRebind();
      Action<MappableControllerButton> cancelAction = config.CancelAction;
      if (cancelAction == null)
        return;
      cancelAction(mapButton);
    });
    content.NavGraph.AddNavigationNode((Selectable) mapButton);
    GameObject target2 = new GameObject("Text");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target2);
    target2.transform.SetParent(target1.transform, false);
    target2.AddComponent<CanvasRenderer>();
    RectTransform rectTransform1 = target2.AddComponent<RectTransform>();
    rectTransform1.sizeDelta = new Vector2(0.0f, 0.0f);
    rectTransform1.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform1.anchorMax = new Vector2(1f, 1f);
    rectTransform1.anchoredPosition = new Vector2(0.0f, 0.0f);
    rectTransform1.pivot = new Vector2(0.5f, 0.5f);
    Text text1 = target2.AddComponent<Text>();
    text1.font = MenuResources.TrajanBold;
    text1.fontSize = keybindStyle.LabelTextSize;
    text1.resizeTextMaxSize = keybindStyle.LabelTextSize;
    text1.alignment = TextAnchor.MiddleLeft;
    text1.text = config.Label;
    text1.supportRichText = true;
    text1.verticalOverflow = VerticalWrapMode.Overflow;
    text1.horizontalOverflow = HorizontalWrapMode.Overflow;
    target2.AddComponent<FixVerticalAlign>();
    GameObject target3 = new GameObject("CursorLeft");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target3);
    target3.transform.SetParent(target1.transform, false);
    target3.AddComponent<CanvasRenderer>();
    RectTransform rectTransform2 = target3.AddComponent<RectTransform>();
    rectTransform2.sizeDelta = new Vector2(154f, 112f);
    rectTransform2.pivot = new Vector2(0.5f, 0.5f);
    rectTransform2.anchorMin = new Vector2(0.0f, 0.5f);
    rectTransform2.anchorMax = new Vector2(0.0f, 0.5f);
    rectTransform2.anchoredPosition = new Vector2(-52f, 0.0f);
    rectTransform2.localScale = new Vector3(0.4f, 0.4f, 0.4f);
    Animator animator1 = target3.AddComponent<Animator>();
    animator1.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator1.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator1.applyRootMotion = false;
    target3.AddComponent<Image>();
    mapButton.leftCursor = animator1;
    GameObject target4 = new GameObject("CursorRight");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target4);
    target4.transform.SetParent(target1.transform, false);
    target4.AddComponent<CanvasRenderer>();
    RectTransform rectTransform3 = target4.AddComponent<RectTransform>();
    rectTransform3.sizeDelta = new Vector2(154f, 112f);
    rectTransform3.pivot = new Vector2(0.5f, 0.5f);
    rectTransform3.anchorMin = new Vector2(1f, 0.5f);
    rectTransform3.anchorMax = new Vector2(1f, 0.5f);
    rectTransform3.anchoredPosition = new Vector2(52f, 0.0f);
    rectTransform3.localScale = new Vector3(-0.4f, 0.4f, 0.4f);
    Animator animator2 = target4.AddComponent<Animator>();
    animator2.runtimeAnimatorController = MenuResources.MenuCursorAnimator;
    animator2.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator2.applyRootMotion = false;
    target4.AddComponent<Image>();
    mapButton.rightCursor = animator2;
    GameObject target5 = new GameObject("Keymap");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target5);
    target5.transform.SetParent(target1.transform, false);
    target5.AddComponent<CanvasRenderer>();
    RectTransform rectTransform4 = target5.AddComponent<RectTransform>();
    rectTransform4.sizeDelta = new Vector2(145.8f, 82.4f);
    rectTransform4.anchorMin = new Vector2(1f, 0.5f);
    rectTransform4.anchorMax = new Vector2(1f, 0.5f);
    rectTransform4.anchoredPosition = new Vector2(0.0f, 0.0f);
    rectTransform4.pivot = new Vector2(1f, 0.5f);
    Image image = target5.AddComponent<Image>();
    image.preserveAspect = true;
    mapButton.buttonmapSprite = image;
    GameObject target6 = new GameObject("Text");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target6);
    target6.transform.SetParent(target5.transform, false);
    target6.AddComponent<CanvasRenderer>();
    RectTransform rectTransform5 = target6.AddComponent<RectTransform>();
    rectTransform5.sizeDelta = new Vector2(85f, 60f);
    rectTransform5.anchorMin = new Vector2(0.0f, 0.5f);
    rectTransform5.anchorMax = new Vector2(1f, 0.5f);
    rectTransform5.anchoredPosition = new Vector2(32f, 0.0f);
    rectTransform5.pivot = new Vector2(0.5f, 0.5f);
    Text text2 = target6.AddComponent<Text>();
    text2.font = MenuResources.Perpetua;
    text2.fontSize = 35;
    mapButton.buttonmapText = text2;
    target6.AddComponent<FixVerticalAlign>().labelFixType = FixVerticalAlign.LabelFixType.KeyMap;
    GameObject target7 = new GameObject("throbber");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target7);
    target7.transform.SetParent(target5.transform, false);
    mapButton.listeningThrobber = target7.AddComponent<Throbber>();
    ReflectionHelper.SetField<Throbber, Sprite[]>(mapButton.listeningThrobber, "sprites", new Sprite[0]);
    mapButton.GetBindingPublic();
    mapButton.ShowCurrentBinding();
    mappableControllerButton = mapButton;
    return content;
  }
}
