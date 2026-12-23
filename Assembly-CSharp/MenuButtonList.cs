// Decompiled with JetBrains decompiler
// Type: MenuButtonList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using Modding;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
public class MenuButtonList : MonoBehaviour
{
  [SerializeField]
  private MenuButtonList.Entry[] entries;
  [SerializeField]
  private bool isTopLevelMenu;
  [SerializeField]
  private bool skipDisabled;
  private MenuSelectable lastSelected;
  private List<Selectable> activeSelectables;
  private static List<MenuButtonList> menuButtonLists = new List<MenuButtonList>();
  private bool started;

  private void Awake()
  {
    MenuScreen component = this.GetComponent<MenuScreen>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.defaultHighlight = (Selectable) null;
  }

  protected void Start()
  {
    MenuButtonList.menuButtonLists.Add(this);
    this.activeSelectables = new List<Selectable>();
    for (int index = 0; index < this.entries.Length; ++index)
    {
      MenuButtonList.Entry entry = this.entries[index];
      Selectable selectable = entry.Selectable;
      MenuButtonListCondition condition = entry.Condition;
      if ((UnityEngine.Object) condition == (UnityEngine.Object) null || condition.IsFulfilled())
      {
        if (!this.skipDisabled)
        {
          selectable.gameObject.SetActive(true);
          if (entry.AlsoAffectParent)
          {
            selectable.transform.parent.gameObject.SetActive(true);
            selectable.interactable = true;
          }
        }
        if (!this.skipDisabled || selectable.gameObject.activeInHierarchy && selectable.interactable)
          this.activeSelectables.Add(selectable);
      }
      else
      {
        selectable.gameObject.SetActive(false);
        if (entry.AlsoAffectParent)
        {
          selectable.transform.parent.gameObject.SetActive(false);
          selectable.interactable = false;
        }
      }
    }
    for (int index = 0; index < this.activeSelectables.Count; ++index)
    {
      Selectable activeSelectable1 = this.activeSelectables[index];
      Selectable activeSelectable2 = this.activeSelectables[(index + this.activeSelectables.Count - 1) % this.activeSelectables.Count];
      Selectable activeSelectable3 = this.activeSelectables[(index + 1) % this.activeSelectables.Count];
      Navigation navigation = activeSelectable1.navigation;
      if (navigation.mode == Navigation.Mode.Explicit)
      {
        navigation.selectOnUp = activeSelectable2;
        navigation.selectOnDown = activeSelectable3;
        activeSelectable1.navigation = navigation;
      }
      if (this.isTopLevelMenu)
      {
        CancelAction cancelAction = !Platform.Current.WillDisplayQuitButton ? CancelAction.DoNothing : CancelAction.GoToExitPrompt;
        MenuButton menuButton = activeSelectable1 as MenuButton;
        if ((UnityEngine.Object) menuButton != (UnityEngine.Object) null)
          menuButton.cancelAction = cancelAction;
      }
    }
    foreach (MenuSelectable activeSelectable in this.activeSelectables)
    {
      MenuSelectable menuSelectable = activeSelectable;
      menuSelectable.OnSelected += (MenuSelectable.OnSelectedEvent) (self =>
      {
        if (!this.isTopLevelMenu && !((UnityEngine.Object) menuSelectable != (UnityEngine.Object) this.activeSelectables[this.activeSelectables.Count - 1]))
          return;
        this.lastSelected = self;
      });
    }
    this.DoSelect();
    this.started = true;
  }

  private void OnEnable()
  {
    if (!this.started)
      return;
    this.DoSelect();
  }

  private void DoSelect()
  {
    if ((bool) (UnityEngine.Object) this.lastSelected)
    {
      this.StartCoroutine((IEnumerator) this.SelectDelayed((Selectable) this.lastSelected));
    }
    else
    {
      if (this.activeSelectables == null || this.activeSelectables.Count <= 0)
        return;
      this.StartCoroutine((IEnumerator) this.SelectDelayed(this.activeSelectables[0].GetFirstInteractable()));
    }
  }

  private void OnDestroy() => MenuButtonList.menuButtonLists.Remove(this);

  private IEnumerator SelectDelayed(Selectable selectable)
  {
    while (!selectable.gameObject.activeInHierarchy)
      yield return (object) null;
    if (selectable is MenuSelectable)
      ((MenuSelectable) selectable).DontPlaySelectSound = true;
    selectable.Select();
    if (selectable is MenuSelectable)
      ((MenuSelectable) selectable).DontPlaySelectSound = false;
    foreach (Animator componentsInChild in selectable.GetComponentsInChildren<Animator>())
    {
      if (componentsInChild.HasParameter("hide"))
        componentsInChild.ResetTrigger("hide");
      if (componentsInChild.HasParameter("show"))
        componentsInChild.SetTrigger("show");
    }
  }

  public void ClearLastSelected() => this.lastSelected = (MenuSelectable) null;

  public static void ClearAllLastSelected()
  {
    foreach (MenuButtonList menuButtonList in MenuButtonList.menuButtonLists)
      menuButtonList.ClearLastSelected();
  }

  public void AddSelectable(Selectable sel)
  {
    if (this.entries == null)
      return;
    this.AddSelectable(sel, this.entries.Length);
  }

  public void AddSelectableEnd(Selectable sel, int controlButtons)
  {
    this.AddSelectable(sel, this.entries.Length - controlButtons);
  }

  public void AddSelectable(Selectable sel, int index)
  {
    if ((UnityEngine.Object) sel == (UnityEngine.Object) null || this.entries == null || index < 0 || index > this.entries.Length)
      return;
    MenuButtonList.Entry[] entryArray = new MenuButtonList.Entry[this.entries.Length + 1];
    for (int index1 = 0; index1 < index; ++index1)
      entryArray[index1] = this.entries[index1];
    MenuButtonList.Entry entry = new MenuButtonList.Entry();
    ReflectionHelper.SetField<MenuButtonList.Entry, Selectable>(entry, "selectable", sel);
    entryArray[index] = entry;
    for (int index2 = index + 1; index2 < entryArray.Length; ++index2)
      entryArray[index2] = this.entries[index2 - 1];
    this.entries = entryArray;
  }

  public void ClearSelectables() => this.entries = new MenuButtonList.Entry[0];

  public void RecalculateNavigation()
  {
    MenuButtonList.menuButtonLists.Remove(this);
    this.Start();
  }

  [Serializable]
  private class Entry
  {
    [SerializeField]
    [FormerlySerializedAs("button")]
    private Selectable selectable;
    [SerializeField]
    private MenuButtonListCondition condition;
    [SerializeField]
    private bool alsoAffectParent;

    public Selectable Selectable => this.selectable;

    public MenuButtonListCondition Condition => this.condition;

    public bool AlsoAffectParent => this.alsoAffectParent;
  }
}
