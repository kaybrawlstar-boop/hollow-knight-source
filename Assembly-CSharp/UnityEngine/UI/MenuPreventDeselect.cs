// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuPreventDeselect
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

public class MenuPreventDeselect : 
  MonoBehaviour,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler,
  ICancelHandler
{
  [Header("On Cancel")]
  public CancelAction cancelAction;
  [Header("Fleurs")]
  public Animator leftCursor;
  public Animator rightCursor;
  private MenuAudioController uiAudioPlayer;
  private GameObject prevSelectedObject;
  private bool dontPlaySelectSound;
  private bool deselectWasForced;

  private void Start() => this.HookUpAudioPlayer();

  public void OnSelect(BaseEventData eventData)
  {
    if ((UnityEngine.Object) this.leftCursor != (UnityEngine.Object) null)
    {
      this.leftCursor.SetTrigger("show");
      this.leftCursor.ResetTrigger("hide");
    }
    if ((UnityEngine.Object) this.rightCursor != (UnityEngine.Object) null)
    {
      this.rightCursor.SetTrigger("show");
      this.rightCursor.ResetTrigger("hide");
    }
    if (!this.dontPlaySelectSound)
      this.uiAudioPlayer.PlaySelect();
    else
      this.dontPlaySelectSound = false;
  }

  public void OnDeselect(BaseEventData eventData)
  {
    this.StartCoroutine((IEnumerator) this.ValidateDeselect());
  }

  public void OnCancel(BaseEventData eventData)
  {
    if (this.cancelAction == CancelAction.GoToExtrasMenu && this.customCancelAction != null)
    {
      this.ForceDeselect();
      this.customCancelAction(this);
      this.uiAudioPlayer.PlayCancel();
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
      this.deselectWasForced = false;
    }
    else
    {
      this.deselectWasForced = false;
      this.dontPlaySelectSound = true;
      EventSystem.current.SetSelectedGameObject(this.prevSelectedObject);
    }
  }

  protected void HookUpAudioPlayer() => this.uiAudioPlayer = UIManager.instance.uiAudioPlayer;

  public void ForceDeselect()
  {
    if (!((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null))
      return;
    this.deselectWasForced = true;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
  }

  public void SimulateSubmit()
  {
    this.ForceDeselect();
    UIManager.instance.uiAudioPlayer.PlaySubmit();
  }

  public Action<MenuPreventDeselect> customCancelAction { get; set; }

  public sealed void orig_OnCancel(BaseEventData eventData)
  {
    bool flag = true;
    if (this.cancelAction != CancelAction.DoNothing)
      this.ForceDeselect();
    if (this.cancelAction == CancelAction.DoNothing)
      flag = false;
    else if (this.cancelAction == CancelAction.GoToMainMenu)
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
    else if (this.cancelAction == CancelAction.GoToExplicitSwitchUser)
      UIManager.instance.UIGoToEngageMenu();
    else if (this.cancelAction == CancelAction.ReturnToProfileMenu)
    {
      UIManager.instance.UIReturnToProfileMenu();
    }
    else
    {
      Debug.LogError((object) "CancelAction not implemented for this control");
      flag = false;
    }
    if (!flag)
      return;
    this.uiAudioPlayer.PlayCancel();
  }
}
