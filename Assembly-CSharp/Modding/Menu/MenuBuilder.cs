// Decompiled with JetBrains decompiler
// Type: Modding.Menu.MenuBuilder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding.Menu.Components;
using Modding.Menu.Config;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding.Menu;

/// <summary>A builder style class for creating in-game menus.</summary>
public class MenuBuilder
{
  /// <summary>The root game object of the menu.</summary>
  public GameObject MenuObject { get; set; }

  /// <summary>
  /// The <c>MenuScreen</c> component on <c>menuObject</c>.
  /// </summary>
  public MenuScreen Screen { get; set; }

  /// <summary>
  /// The current default navigation graph that gets used for <c>AddContent</c> and <c>AddControls</c> calls.
  /// </summary>
  public INavigationGraph DefaultNavGraph { get; private set; } = (INavigationGraph) new NullNavigationGraph();

  /// <summary>
  /// An event that gets called at the start of <c>Build</c>.
  /// </summary>
  public event Action<MenuBuilder> OnBuild;

  /// <summary>
  /// Creates a new <c>MenuBuilder</c> on the UIManager instance canvas.
  /// </summary>
  /// <param name="name">The name of the root menu.</param>
  public MenuBuilder(string name)
    : this(UIManager.instance.UICanvas.gameObject, name)
  {
  }

  /// <summary>
  /// Creates a new <c>MenuBuilder</c> on a canvas.
  /// </summary>
  /// <param name="canvas">The canvas to make the root menu on.</param>
  /// <param name="name">The name of the root menu.</param>
  public MenuBuilder(GameObject canvas, string name)
  {
    this.MenuObject = new GameObject(name);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.MenuObject);
    this.MenuObject.transform.SetParent(canvas.transform, false);
    this.MenuObject.SetActive(false);
    this.Screen = this.MenuObject.AddComponent<MenuScreen>();
    this.MenuObject.AddComponent<CanvasRenderer>();
    RectTransform rectTransform = this.MenuObject.AddComponent<RectTransform>();
    rectTransform.sizeDelta = new Vector2(0.0f, 463f);
    rectTransform.pivot = new Vector2(0.5f, 0.5f);
    rectTransform.anchorMin = new Vector2(0.0f, 0.0f);
    rectTransform.anchorMax = new Vector2(1f, 1f);
    rectTransform.anchoredPosition = new Vector2(0.0f, 0.0f);
    rectTransform.localScale = new Vector3(0.7f, 0.7f, 1f);
    this.MenuObject.AddComponent<CanvasGroup>();
  }

  /// <summary>
  /// Builds the menu, calling any <c>OnBuild</c> events and returning the screen.
  /// </summary>
  /// <returns></returns>
  public MenuScreen Build()
  {
    Action<MenuBuilder> onBuild = this.OnBuild;
    if (onBuild != null)
      onBuild(this);
    Selectable selectable = this.DefaultNavGraph?.BuildNavigation();
    if (selectable != null)
      this.MenuObject.AddComponent<AutoSelector>().Start = selectable;
    return this.Screen;
  }

  /// <summary>
  /// Adds "content" to the menu in a certain layout. <br />
  /// If <c>CreateContentPane</c> has not been called yet, this method will immeddiately return.
  /// </summary>
  /// <param name="layout">The layout of the added content</param>
  /// <param name="navgraph">The navigation graph to place the selectables in.</param>
  /// <param name="action">The action that will get called to add the content</param>
  /// <returns></returns>
  public MenuBuilder AddContent(
    IContentLayout layout,
    INavigationGraph navgraph,
    Action<ContentArea> action)
  {
    if ((UnityEngine.Object) this.Screen.content == (UnityEngine.Object) null)
      return this;
    action(new ContentArea(this.Screen.content.gameObject, layout, navgraph));
    return this;
  }

  /// <summary>
  /// Adds "content" to the menu in a certain layout with the default navigation graph.<br />
  /// If <c>CreateContentPane</c> has not been called yet, this method will immeddiately return.
  /// </summary>
  /// <param name="layout">The layout of the added content</param>
  /// <param name="action">The action that will get called to add the content</param>
  /// <returns></returns>
  public MenuBuilder AddContent(IContentLayout layout, Action<ContentArea> action)
  {
    return this.AddContent(layout, this.DefaultNavGraph, action);
  }

  /// <summary>
  /// Adds "content" to the control pane in a certain layout.<br />
  /// If <c>CreateControlPane</c> has not been called yet, this method will immeddiately return.
  /// </summary>
  /// <param name="layout">The layout to apply to the added content.</param>
  /// <param name="navgraph">The navigation graph to place the selectables in.</param>
  /// <param name="action">The action that will get called to add the content.</param>
  /// <returns></returns>
  public MenuBuilder AddControls(
    IContentLayout layout,
    INavigationGraph navgraph,
    Action<ContentArea> action)
  {
    if ((UnityEngine.Object) this.Screen.controls == (UnityEngine.Object) null)
      return this;
    action(new ContentArea(this.Screen.controls.gameObject, layout, navgraph));
    return this;
  }

  /// <summary>
  /// Adds "content" to the control pane in a certain layout with the default navigation graph.<br />
  /// If <c>CreateControlPane</c> has not been called yet, this method will immeddiately return.
  /// </summary>
  /// <param name="layout">The layout to apply to the added content.</param>
  /// <param name="action">The action that will get called to add the content.</param>
  /// <returns></returns>
  public MenuBuilder AddControls(IContentLayout layout, Action<ContentArea> action)
  {
    return this.AddControls(layout, this.DefaultNavGraph, action);
  }

  /// <summary>Adds a title and top fleur to the menu.</summary>
  /// <param name="title">The title to render on the menu.</param>
  /// <param name="style">The styling of the title.</param>
  /// <returns></returns>
  public MenuBuilder CreateTitle(string title, MenuTitleStyle style)
  {
    GameObject target1 = new GameObject("Title");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target1);
    target1.transform.SetParent(this.MenuObject.transform, false);
    target1.AddComponent<CanvasRenderer>();
    RectTransform rectTransform = target1.AddComponent<RectTransform>();
    rectTransform.sizeDelta = new Vector2(0.0f, 107f);
    rectTransform.anchorMin = new Vector2(0.0f, 0.5f);
    rectTransform.anchorMax = new Vector2(1f, 0.5f);
    style.Pos.Reposition(rectTransform);
    this.Screen.title = target1.AddComponent<CanvasGroup>();
    target1.AddComponent<ZeroAlphaOnStart>();
    Text text = target1.AddComponent<Text>();
    text.font = MenuResources.TrajanBold;
    text.fontSize = style.TextSize;
    text.resizeTextMaxSize = style.TextSize;
    text.alignment = TextAnchor.MiddleCenter;
    text.text = title;
    text.supportRichText = true;
    text.verticalOverflow = VerticalWrapMode.Overflow;
    text.horizontalOverflow = HorizontalWrapMode.Overflow;
    GameObject target2 = new GameObject("TopFleur");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target2);
    target2.transform.SetParent(this.MenuObject.transform, false);
    target2.AddComponent<CanvasRenderer>();
    RectTransform rt = target2.AddComponent<RectTransform>();
    rt.sizeDelta = new Vector2(1087f, 98f);
    AnchoredPosition.FromSiblingAnchor(new Vector2(0.5f, 0.5f), (RectTransformData) rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.0f, -102.5f)).Reposition(rt);
    Animator animator = target2.AddComponent<Animator>();
    animator.runtimeAnimatorController = MenuResources.MenuTopFleurAnimator;
    animator.updateMode = AnimatorUpdateMode.UnscaledTime;
    animator.applyRootMotion = false;
    this.Screen.topFleur = animator;
    target2.AddComponent<Image>();
    return this;
  }

  /// <summary>
  /// Creates the content canvas group to hold the majority of items in the menu.
  /// </summary>
  /// <param name="style">The rect describing the size and position of the content pane.</param>
  /// <returns></returns>
  public MenuBuilder CreateContentPane(RectTransformData style)
  {
    GameObject target = new GameObject("Content");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
    target.transform.SetParent(this.MenuObject.transform, false);
    style.Apply(target.AddComponent<RectTransform>());
    this.Screen.content = target.AddComponent<CanvasGroup>();
    target.AddComponent<CanvasRenderer>();
    target.AddComponent<ZeroAlphaOnStart>();
    return this;
  }

  /// <summary>
  /// Creates the control canvas group to hold the buttons at the bottom of the menu.
  /// </summary>
  /// <param name="style">The rect describing the size and position of the control pane.</param>
  /// <returns></returns>
  public MenuBuilder CreateControlPane(RectTransformData style)
  {
    GameObject target = new GameObject("Control");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
    target.transform.SetParent(this.MenuObject.transform, false);
    style.Apply(target.AddComponent<RectTransform>());
    this.Screen.controls = target.AddComponent<CanvasGroup>();
    target.AddComponent<CanvasRenderer>();
    target.AddComponent<ZeroAlphaOnStart>();
    return this;
  }

  /// <summary>
  /// Sets the default navigation graph to use for <c>AddContent</c> and <c>AddControls</c> calls.
  /// </summary>
  /// <param name="navGraph">The default navigation graph to set.</param>
  /// <returns></returns>
  public MenuBuilder SetDefaultNavGraph(INavigationGraph navGraph)
  {
    this.DefaultNavGraph = (INavigationGraph) ((object) navGraph ?? (object) new NullNavigationGraph());
    return this;
  }
}
