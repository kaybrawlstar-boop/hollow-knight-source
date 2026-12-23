// Decompiled with JetBrains decompiler
// Type: Modding.Menu.ScrollPaneContent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using Modding.Menu.Components;
using Modding.Menu.Config;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// A helper class for creating scrollbars and their associated content panes.
/// </summary>
public static class ScrollPaneContent
{
  /// <summary>
  /// Creates a scrollable window.<br />
  /// The scrolling content will be the same width as the parent.
  /// </summary>
  /// <param name="content">The <c>ContentArea</c> to put the scrollable window in.</param>
  /// <param name="config">The configuration options for the scrollbar.</param>
  /// <param name="contentHeight">The height of the scroll window.</param>
  /// <param name="layout">The layout to apply to the added content.</param>
  /// <param name="action">The action that will get called to add the content.</param>
  /// <returns></returns>
  public static ContentArea AddScrollPaneContent(
    this ContentArea content,
    ScrollbarConfig config,
    RelLength contentHeight,
    IContentLayout layout,
    Action<ContentArea> action)
  {
    return content.AddScrollPaneContent(config, contentHeight, layout, action, out GameObject _, out Scrollbar _);
  }

  /// <summary>
  /// Creates a scrollable window.<br />
  /// The scrolling content will be the same width as the parent.
  /// </summary>
  /// <param name="content">The <c>ContentArea</c> to put the scrollable window in.</param>
  /// <param name="config">The configuration options for the scrollbar.</param>
  /// <param name="contentHeight">The height of the scroll window.</param>
  /// <param name="layout">The layout to apply to the added content.</param>
  /// <param name="action">The action that will get called to add the content.</param>
  /// <param name="scrollContent">The created scrollable window game object.</param>
  /// <param name="scroll">The <c>Scrollbar</c> component on the created scrollbar.</param>
  /// <returns></returns>
  public static ContentArea AddScrollPaneContent(
    this ContentArea content,
    ScrollbarConfig config,
    RelLength contentHeight,
    IContentLayout layout,
    Action<ContentArea> action,
    out GameObject scrollContent,
    out Scrollbar scroll)
  {
    GameObject target1 = new GameObject("ScrollMask");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target1);
    target1.transform.SetParent(content.ContentObject.transform, false);
    RectTransform scrollMaskRt = target1.AddComponent<RectTransform>();
    scrollMaskRt.sizeDelta = new Vector2(0.0f, 0.0f);
    scrollMaskRt.pivot = new Vector2(0.5f, 0.5f);
    scrollMaskRt.anchorMin = new Vector2(0.0f, 0.0f);
    scrollMaskRt.anchorMax = new Vector2(1f, 1f);
    scrollMaskRt.anchoredPosition = new Vector2(0.0f, 0.0f);
    target1.AddComponent<CanvasRenderer>();
    target1.AddComponent<Mask>().showMaskGraphic = false;
    target1.AddComponent<Image>().raycastTarget = true;
    GameObject target2 = new GameObject("ScrollingPane");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target2);
    target2.transform.SetParent(target1.transform, false);
    RectTransform scrollPaneRt = target2.AddComponent<RectTransform>();
    RectTransformData.FromSizeAndPos(new RelVector2(new RelLength(0.0f, 1f), contentHeight), new AnchoredPosition(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f))).Apply(scrollPaneRt);
    content.AddScrollbar(config, out scroll);
    ScrollRect scrollRect = target1.AddComponent<ScrollRect>();
    scrollRect.viewport = scrollMaskRt;
    scrollRect.content = scrollPaneRt;
    scrollRect.scrollSensitivity = 20f;
    scrollRect.horizontal = false;
    scrollRect.movementType = ScrollRect.MovementType.Clamped;
    scrollRect.verticalScrollbar = scroll;
    scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
    target2.AddComponent<CanvasRenderer>();
    action(new ContentArea(target2, layout, (INavigationGraph) new ScrollPaneContent.ScrollMovingNavGraph()
    {
      Inner = content.NavGraph,
      Scrollbar = scroll,
      ScrollPaneTransform = scrollPaneRt,
      SelectionPadding = (config.SelectionPadding ?? (Func<RectTransform, (float, float)>) (_ => (-120f, 120f)))
    }));
    scroll.onValueChanged = ScrollPaneContent.CreateScrollEvent((Action<float>) (f => scrollPaneRt.anchoredPosition = new Vector2(0.0f, Mathf.Max(0.0f, (scrollPaneRt.sizeDelta.y - scrollMaskRt.rect.height) * f))));
    scrollContent = target1;
    return content;
  }

  /// <summary>Creates a scrollbar.</summary>
  /// <param name="content">The <c>ContentArea</c> to put the scrollbar in.</param>
  /// <param name="config">The configuration options for the scrollbar.</param>
  /// <param name="scroll">The <c>Scrollbar</c> component on the created scrollbar.</param>
  /// <returns></returns>
  public static ContentArea AddScrollbar(
    this ContentArea content,
    ScrollbarConfig config,
    out Scrollbar scroll)
  {
    GameObject target1 = new GameObject("Scrollbar");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target1);
    target1.transform.SetParent(content.ContentObject.transform, false);
    RectTransform rt = target1.AddComponent<RectTransform>();
    rt.sizeDelta = new Vector2(38f, 906f);
    config.Position.Reposition(rt);
    target1.AddComponent<CanvasRenderer>();
    Scrollbar scrollbar = target1.AddComponent<Scrollbar>();
    scrollbar.direction = Scrollbar.Direction.BottomToTop;
    scrollbar.numberOfSteps = 0;
    scrollbar.navigation = config.Navigation;
    scrollbar.size = 0.1f;
    MenuPreventDeselect menuPreventDeselect = target1.AddComponent<MenuPreventDeselect>();
    menuPreventDeselect.cancelAction = CancelAction.GoToExtrasMenu;
    menuPreventDeselect.customCancelAction = config.CancelAction;
    GameObject target2 = new GameObject("Sliding Area");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target2);
    target2.transform.SetParent(target1.transform, false);
    RectTransform rectTransform1 = target2.AddComponent<RectTransform>();
    rectTransform1.sizeDelta = new Vector2(-20f, -20f);
    rectTransform1.pivot = new Vector2(0.5f, 0.0f);
    rectTransform1.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform1.anchorMax = new Vector2(1f, 1f);
    rectTransform1.anchoredPosition = new Vector2(0.0f, 0.0f);
    GameObject target3 = new GameObject("Handle");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target3);
    target3.transform.SetParent(target2.transform, false);
    RectTransform rectTransform2 = target3.AddComponent<RectTransform>();
    rectTransform2.sizeDelta = new Vector2(76f, 0.0f);
    rectTransform2.pivot = new Vector2(0.5f, 0.5f);
    rectTransform2.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform2.anchorMax = new Vector2(1f, 1f);
    rectTransform2.anchoredPosition = new Vector2(-1f, 0.0f);
    target3.AddComponent<CanvasRenderer>();
    scrollbar.handleRect = rectTransform2;
    GameObject target4 = new GameObject("TopFleur");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target4);
    target4.transform.SetParent(target3.transform, false);
    RectTransform rectTransform3 = target4.AddComponent<RectTransform>();
    rectTransform3.sizeDelta = new Vector2(37.8f, 68.5f);
    rectTransform3.pivot = new Vector2(0.5f, 0.8f);
    rectTransform3.anchorMin = new Vector2(0.5f, 1f);
    rectTransform3.anchorMax = new Vector2(0.5f, 1f);
    rectTransform3.anchoredPosition = new Vector2(0.8f, 0.0f);
    rectTransform3.localScale = new Vector3(2f, 2f, 1f);
    target4.AddComponent<CanvasRenderer>();
    target4.AddComponent<Image>().sprite = MenuResources.ScrollbarHandleSprite;
    target4.AddComponent<ScrollBarHandle>().scrollBar = scrollbar;
    GameObject target5 = new GameObject("Background");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target5);
    target5.transform.SetParent(target1.transform, false);
    RectTransform rectTransform4 = target5.AddComponent<RectTransform>();
    rectTransform4.sizeDelta = new Vector2(5f, 906f);
    rectTransform4.pivot = new Vector2(0.5f, 0.5f);
    rectTransform4.anchorMin = new Vector2(0.5f, 0.5f);
    rectTransform4.anchorMax = new Vector2(0.5f, 0.5f);
    rectTransform4.anchoredPosition = new Vector2(0.0f, 0.0f);
    target5.AddComponent<CanvasRenderer>();
    target5.AddComponent<Image>().sprite = MenuResources.ScrollbarBackgroundSprite;
    scroll = scrollbar;
    return content;
  }

  private static Scrollbar.ScrollEvent CreateScrollEvent(Action<float> action)
  {
    Scrollbar.ScrollEvent scrollEvent = new Scrollbar.ScrollEvent();
    scrollEvent.AddListener(new UnityAction<float>(action.Invoke));
    return scrollEvent;
  }

  private struct ScrollMovingNavGraph : INavigationGraph
  {
    public INavigationGraph Inner;
    public RectTransform ScrollPaneTransform;
    public Scrollbar Scrollbar;

    public Func<RectTransform, (float, float)> SelectionPadding { get; set; }

    public void AddNavigationNode(Selectable selectable)
    {
      ScrollPaneSelector scrollPaneSelector = selectable.gameObject.GetComponent<ScrollPaneSelector>();
      if ((UnityEngine.Object) scrollPaneSelector == (UnityEngine.Object) null)
        scrollPaneSelector = selectable.gameObject.AddComponent<ScrollPaneSelector>();
      scrollPaneSelector.Scrollbar = this.Scrollbar;
      scrollPaneSelector.PaneRect = this.ScrollPaneTransform;
      scrollPaneSelector.MaskRect = (RectTransform) this.ScrollPaneTransform.parent;
      scrollPaneSelector.SelectionPadding = this.SelectionPadding;
      this.Inner.AddNavigationNode(selectable);
    }

    public Selectable BuildNavigation() => this.Inner.BuildNavigation();
  }
}
