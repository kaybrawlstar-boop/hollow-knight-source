// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuSelectable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuSelectable : 
  Selectable,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler,
  ICancelHandler,
  IPointerExitHandler
{
  [Header("On Cancel")]
  public CancelAction cancelAction;
  [Header("Fleurs")]
  public Animator leftCursor;
  public Animator rightCursor;
  [Header("Highlight")]
  public Animator selectHighlight;
  public bool playSubmitSound = true;
  [Header("Description Text")]
  public Animator descriptionText;
  protected MenuAudioController uiAudioPlayer;
  protected GameObject prevSelectedObject;
  protected bool dontPlaySelectSound;
  protected bool deselectWasForced;
  private MenuButtonList parentList;

  public event MenuSelectable.OnSelectedEvent OnSelected;

  public bool DontPlaySelectSound
  {
    get => this.dontPlaySelectSound;
    set => this.dontPlaySelectSound = value;
  }

  private new void Awake()
  {
    this.transition = Selectable.Transition.None;
    if (this.navigation.mode == Navigation.Mode.Explicit)
      return;
    this.navigation = new Navigation()
    {
      mode = Navigation.Mode.Explicit
    };
  }

  private new void Start() => this.HookUpAudioPlayer();

  public new void OnSelect(BaseEventData eventData)
  {
    if (!this.interactable)
      return;
    if (this.OnSelected != null)
      this.OnSelected(this);
    if ((UnityEngine.Object) this.leftCursor != (UnityEngine.Object) null)
    {
      this.leftCursor.ResetTrigger("hide");
      this.leftCursor.SetTrigger("show");
    }
    if ((UnityEngine.Object) this.rightCursor != (UnityEngine.Object) null)
    {
      this.rightCursor.ResetTrigger("hide");
      this.rightCursor.SetTrigger("show");
    }
    if ((UnityEngine.Object) this.selectHighlight != (UnityEngine.Object) null)
    {
      this.selectHighlight.ResetTrigger("hide");
      this.selectHighlight.SetTrigger("show");
    }
    if ((UnityEngine.Object) this.descriptionText != (UnityEngine.Object) null)
    {
      this.descriptionText.ResetTrigger("hide");
      this.descriptionText.SetTrigger("show");
    }
    if (!this.DontPlaySelectSound)
    {
      try
      {
        this.uiAudioPlayer.PlaySelect();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"{this.name} doesn't have a select sound specified. {ex?.ToString()}");
      }
    }
    else
      this.dontPlaySelectSound = false;
  }

  public new void OnDeselect(BaseEventData eventData)
  {
    this.StartCoroutine((IEnumerator) this.ValidateDeselect());
  }

  public void ForceDeselect()
  {
    if (!((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null))
      return;
    this.deselectWasForced = true;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
  }

  public void OnCancel(BaseEventData eventData)
  {
    if (this.cancelAction == CancelAction.GoToExtrasMenu && this.customCancelAction != null)
    {
      this.ForceDeselect();
      this.customCancelAction(this);
      this.PlayCancelSound();
    }
    else
      this.orig_OnCancel(eventData);
  }

  private IEnumerator ValidateDeselect()
  {
    this.prevSelectedObject = EventSystem.current.currentSelectedGameObject;
    yield return (object) new WaitForEndOfFrame();
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.leftCursor != (UnityEngine.Object) null)
      {
        this.leftCursor.ResetTrigger("show");
        this.leftCursor.SetTrigger("hide");
      }
      if ((UnityEngine.Object) this.rightCursor != (UnityEngine.Object) null)
      {
        this.rightCursor.ResetTrigger("show");
        this.rightCursor.SetTrigger("hide");
      }
      if ((UnityEngine.Object) this.selectHighlight != (UnityEngine.Object) null)
      {
        this.selectHighlight.ResetTrigger("show");
        this.selectHighlight.SetTrigger("hide");
      }
      if ((UnityEngine.Object) this.descriptionText != (UnityEngine.Object) null)
      {
        this.descriptionText.ResetTrigger("show");
        this.descriptionText.SetTrigger("hide");
      }
      this.deselectWasForced = false;
    }
    else if (this.deselectWasForced)
    {
      if ((UnityEngine.Object) this.leftCursor != (UnityEngine.Object) null)
      {
        this.leftCursor.ResetTrigger("show");
        this.leftCursor.SetTrigger("hide");
      }
      if ((UnityEngine.Object) this.rightCursor != (UnityEngine.Object) null)
      {
        this.rightCursor.ResetTrigger("show");
        this.rightCursor.SetTrigger("hide");
      }
      if ((UnityEngine.Object) this.selectHighlight != (UnityEngine.Object) null)
      {
        this.selectHighlight.ResetTrigger("show");
        this.selectHighlight.SetTrigger("hide");
      }
      if ((UnityEngine.Object) this.descriptionText != (UnityEngine.Object) null)
      {
        this.descriptionText.ResetTrigger("show");
        this.descriptionText.SetTrigger("hide");
      }
      this.deselectWasForced = false;
    }
    else
    {
      this.deselectWasForced = false;
      this.dontPlaySelectSound = true;
      EventSystem.current.SetSelectedGameObject(this.prevSelectedObject);
    }
  }

  protected void HookUpAudioPlayer()
  {
    if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Pre_Menu_Intro")
      this.uiAudioPlayer = UnityEngine.Object.FindObjectOfType<MenuAudioController>();
    else
      this.uiAudioPlayer = UIManager.instance.uiAudioPlayer;
  }

  protected void PlaySubmitSound()
  {
    if (!this.playSubmitSound)
      return;
    this.uiAudioPlayer.PlaySubmit();
  }

  protected void PlayCancelSound() => this.uiAudioPlayer.PlayCancel();

  protected void PlaySelectSound() => this.uiAudioPlayer.PlaySelect();

  public Action<MenuSelectable> customCancelAction { get; set; }

  public sealed void orig_OnCancel(BaseEventData eventData)
  {
    if (this.cancelAction != CancelAction.DoNothing)
      this.ForceDeselect();
    if (!(bool) (UnityEngine.Object) this.parentList)
      this.parentList = this.GetComponentInParent<MenuButtonList>();
    if ((bool) (UnityEngine.Object) this.parentList)
      this.parentList.ClearLastSelected();
    if (this.cancelAction != CancelAction.DoNothing)
    {
      if (this.cancelAction == CancelAction.GoToMainMenu)
        UIManager.instance.UIGoToMainMenu();
      else if (this.cancelAction == CancelAction.GoToOptionsMenu)
        UIManager.instance.UIGoToOptionsMenu();
      else if (this.cancelAction == CancelAction.GoToVideoMenu)
        UIManager.instance.UIGoToVideoMenu();
      else if (this.cancelAction == CancelAction.GoToPauseMenu)
        UIManager.instance.UIGoToPauseMenu();
      else if (this.cancelAction == CancelAction.LeaveOptionsMenu)
        UIManager.instance.UILeaveOptionsMenu();
      else if (this.cancelAction == CancelAction.GoToExitPrompt)
        UIManager.instance.UIShowQuitGamePrompt();
      else if (this.cancelAction == CancelAction.GoToProfileMenu)
        UIManager.instance.UIGoToProfileMenu();
      else if (this.cancelAction == CancelAction.GoToControllerMenu)
        UIManager.instance.UIGoToControllerMenu();
      else if (this.cancelAction == CancelAction.ApplyRemapGamepadSettings)
        UIManager.instance.ApplyRemapGamepadMenuSettings();
      else if (this.cancelAction == CancelAction.ApplyAudioSettings)
        UIManager.instance.ApplyAudioMenuSettings();
      else if (this.cancelAction == CancelAction.ApplyVideoSettings)
        UIManager.instance.ApplyVideoMenuSettings();
      else if (this.cancelAction == CancelAction.ApplyGameSettings)
        UIManager.instance.ApplyGameMenuSettings();
      else if (this.cancelAction == CancelAction.ApplyKeyboardSettings)
        UIManager.instance.ApplyKeyboardMenuSettings();
      else if (this.cancelAction == CancelAction.ApplyControllerSettings)
        UIManager.instance.ApplyControllerMenuSettings();
      else if (this.cancelAction == CancelAction.GoToExtrasMenu)
      {
        if ((bool) (UnityEngine.Object) ContentPackDetailsUI.Instance)
          ContentPackDetailsUI.Instance.UndoMenuStyle();
        UIManager.instance.UIGoToExtrasMenu();
      }
      else if (this.cancelAction == CancelAction.GoToExplicitSwitchUser)
        UIManager.instance.UIGoToEngageMenu();
      else if (this.cancelAction == CancelAction.ReturnToProfileMenu)
        UIManager.instance.UIReturnToProfileMenu();
      else
        Debug.LogError((object) "CancelAction not implemented for this control");
    }
    if (this.cancelAction == CancelAction.DoNothing)
      return;
    this.PlayCancelSound();
  }

  public delegate void OnSelectedEvent(MenuSelectable self);
}
