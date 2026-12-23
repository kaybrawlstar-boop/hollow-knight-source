// Decompiled with JetBrains decompiler
// Type: Modding.Menu.StaticContent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding.Menu.Config;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>A helper class for creating static content.</summary>
public static class StaticContent
{
  /// <summary>Creates a sized static panel with no other properties.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the panel in.</param>
  /// <param name="name">The name of the panel game object.</param>
  /// <param name="size">The size of the panel.</param>
  /// <param name="obj">The newly created panel.</param>
  /// <returns></returns>
  public static ContentArea AddStaticPanel(
    this ContentArea content,
    string name,
    RelVector2 size,
    out GameObject obj)
  {
    GameObject target = new GameObject(name);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
    target.transform.SetParent(content.ContentObject.transform, false);
    RectTransform rt = target.AddComponent<RectTransform>();
    size.GetBaseTransformData().Apply(rt);
    content.Layout.ModifyNext(rt);
    target.AddComponent<CanvasRenderer>();
    obj = target;
    return content;
  }

  /// <summary>Creates a text panel.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the text panel in.</param>
  /// <param name="name">The name of the text panel game object.</param>
  /// <param name="size">The size of the text panel.</param>
  /// <param name="config">The configuration options for the text panel.</param>
  /// <returns></returns>
  public static ContentArea AddTextPanel(
    this ContentArea content,
    string name,
    RelVector2 size,
    TextPanelConfig config)
  {
    return content.AddTextPanel(name, size, config, out Text _);
  }

  /// <summary>Creates a text panel.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the text panel in.</param>
  /// <param name="name">The name of the text panel game object.</param>
  /// <param name="size">The size of the text panel.</param>
  /// <param name="config">The configuration options for the text panel.</param>
  /// <param name="text">The <c>Text</c> component on the created text panel.</param>
  /// <returns></returns>
  public static ContentArea AddTextPanel(
    this ContentArea content,
    string name,
    RelVector2 size,
    TextPanelConfig config,
    out Text text)
  {
    GameObject gameObject;
    content.AddStaticPanel(name, size, out gameObject);
    text = gameObject.AddComponent<Text>();
    text.text = config.Text;
    text.fontSize = config.Size;
    Text text1 = text;
    Font font;
    switch (config.Font)
    {
      case TextPanelConfig.TextFont.TrajanRegular:
        font = MenuResources.TrajanRegular;
        break;
      case TextPanelConfig.TextFont.TrajanBold:
        font = MenuResources.TrajanBold;
        break;
      case TextPanelConfig.TextFont.Perpetua:
        font = MenuResources.Perpetua;
        break;
      case TextPanelConfig.TextFont.NotoSerifCJKSCRegular:
        font = MenuResources.NotoSerifCJKSCRegular;
        break;
      default:
        font = MenuResources.TrajanRegular;
        break;
    }
    text1.font = font;
    text.supportRichText = true;
    text.alignment = config.Anchor;
    return content;
  }

  /// <summary>Creates an image panel.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the text panel in.</param>
  /// <param name="name">The name of the image panel game object.</param>
  /// <param name="size">The size of the image panel.</param>
  /// <param name="image">The image to render.</param>
  /// <returns></returns>
  public static ContentArea AddImagePanel(
    this ContentArea content,
    string name,
    RelVector2 size,
    Sprite image)
  {
    return content.AddImagePanel(name, size, image, out Image _);
  }

  /// <summary>Creates an image panel.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the text panel in.</param>
  /// <param name="name">The name of the image panel game object.</param>
  /// <param name="size">The size of the image panel.</param>
  /// <param name="sprite">The image to render.</param>
  /// <param name="image">The <c>Image</c> component on the created image panel.</param>
  /// <returns></returns>
  public static ContentArea AddImagePanel(
    this ContentArea content,
    string name,
    RelVector2 size,
    Sprite sprite,
    out Image image)
  {
    GameObject gameObject;
    content.AddStaticPanel(name, size, out gameObject);
    image = gameObject.AddComponent<Image>();
    image.sprite = sprite;
    image.preserveAspect = true;
    return content;
  }

  /// <summary>Creates a single item wrapper.</summary>
  /// <remarks>
  /// This wrapper will have no size so all parent relative sizes will break.
  /// </remarks>
  /// <param name="content">The <c>ContentArea</c> to put the wrapper in.</param>
  /// <param name="name">The name of the wrapper game object.</param>
  /// <param name="action">The action that will get called to add the inner object.</param>
  /// <returns></returns>
  public static ContentArea AddWrappedItem(
    this ContentArea content,
    string name,
    Action<ContentArea> action)
  {
    return content.AddWrappedItem(name, action, out GameObject _);
  }

  /// <summary>Creates a single item wrapper.</summary>
  /// <remarks>
  /// This wrapper will have no size so all parent relative sizes will break.
  /// </remarks>
  /// <param name="content">The <c>ContentArea</c> to put the wrapper in.</param>
  /// <param name="name">The name of the wrapper game object.</param>
  /// <param name="action">The action that will get called to add the inner object.</param>
  /// <param name="wrapper">The newly created wrapper.</param>
  /// <returns></returns>
  public static ContentArea AddWrappedItem(
    this ContentArea content,
    string name,
    Action<ContentArea> action,
    out GameObject wrapper)
  {
    wrapper = new GameObject(name);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) wrapper);
    wrapper.transform.SetParent(content.ContentObject.transform, false);
    RectTransform rt = wrapper.AddComponent<RectTransform>();
    rt.sizeDelta = new Vector2(0.0f, 0.0f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.anchorMin = new Vector2(0.5f, 0.5f);
    rt.anchorMax = new Vector2(0.5f, 0.5f);
    content.Layout.ModifyNext(rt);
    wrapper.AddComponent<CanvasRenderer>();
    action(new ContentArea(wrapper, (IContentLayout) new SingleContentLayout(new Vector2(0.5f, 0.5f)), content.NavGraph));
    return content;
  }
}
