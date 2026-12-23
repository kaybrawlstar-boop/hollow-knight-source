// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuResolutionSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HKMenu;
using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuResolutionSetting : 
  MenuOptionHorizontal,
  ISubmitHandler,
  IEventSystemHandler,
  IMoveHandler,
  IPointerClickHandler,
  IMenuOptionListSetting
{
  private Resolution[] availableResolutions;
  private Resolution previousRes;
  private bool foundResolutionInList;
  private int currentlyActiveResIndex = -1;
  private int previousResIndex;
  [Header("Resolution Setting Specific")]
  public CanvasGroup applyButton;

  public Resolution currentRes { get; private set; }

  public Resolution screenRes { get; private set; }

  public void OnEnable()
  {
    this.RefreshControls();
    this.UpdateApplyButton();
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (this.currentlyActiveResIndex == this.selectedOptionIndex)
      return;
    this.ForceDeselect();
    this.uiAudioPlayer.PlaySubmit();
    this.ApplySettings();
  }

  public new void OnMove(AxisEventData move)
  {
    if (this.MoveOption(move.moveDir))
      this.UpdateApplyButton();
    else
      base.OnMove(move);
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    base.OnPointerClick(eventData);
    if (eventData.button != PointerEventData.InputButton.Left && eventData.button != PointerEventData.InputButton.Right)
      return;
    this.UpdateApplyButton();
  }

  public void ApplySettings()
  {
    if (this.selectedOptionIndex < 0)
      return;
    this.previousRes = this.currentRes;
    this.previousResIndex = this.currentlyActiveResIndex;
    Resolution availableResolution = this.availableResolutions[this.selectedOptionIndex];
    Screen.SetResolution(availableResolution.width, availableResolution.height, Screen.fullScreen, availableResolution.refreshRate);
    this.currentRes = availableResolution;
    this.currentlyActiveResIndex = this.selectedOptionIndex;
    this.HideApplyButton();
    UIManager.instance.UIShowResolutionPrompt(true);
  }

  public void UpdateApplyButton()
  {
    if (this.currentlyActiveResIndex == this.selectedOptionIndex)
      this.HideApplyButton();
    else
      this.ShowApplyButton();
  }

  public void ResetToDefaultResolution()
  {
    Screen.SetResolution(1920, 1080, Screen.fullScreen);
    this.currentRes = Screen.currentResolution;
    this.StartCoroutine((IEnumerator) this.RefreshOnNextFrame());
  }

  public void RefreshControls()
  {
    this.RefreshAvailableResolutions();
    this.RefreshCurrentIndex();
    this.PushUpdateOptionList();
    this.UpdateText();
  }

  public void RollbackResolution()
  {
    Screen.SetResolution(this.previousRes.width, this.previousRes.height, Screen.fullScreen);
    this.currentRes = Screen.currentResolution;
    this.StartCoroutine((IEnumerator) this.RefreshOnNextFrame());
  }

  public void RefreshCurrentIndex()
  {
    this.foundResolutionInList = false;
    for (int index = 0; index < this.availableResolutions.Length; ++index)
    {
      if (this.currentRes.Equals((object) this.availableResolutions[index]))
      {
        this.selectedOptionIndex = index;
        this.currentlyActiveResIndex = index;
        this.foundResolutionInList = true;
        break;
      }
    }
    if (this.foundResolutionInList)
      return;
    Resolution[] resolutionArray = new Resolution[this.availableResolutions.Length + 1];
    resolutionArray[0] = this.currentRes;
    for (int index = 0; index < this.availableResolutions.Length; ++index)
      resolutionArray[index + 1] = this.availableResolutions[index];
    this.availableResolutions = resolutionArray;
    this.selectedOptionIndex = 0;
    this.currentlyActiveResIndex = 0;
  }

  public void PushUpdateOptionList()
  {
    string[] optionList = new string[this.availableResolutions.Length];
    for (int index = 0; index < this.availableResolutions.Length; ++index)
      optionList[index] = this.availableResolutions[index].ToString();
    this.SetOptionList(optionList);
  }

  private void HideApplyButton()
  {
    this.applyButton.alpha = 0.0f;
    this.applyButton.interactable = false;
    this.applyButton.blocksRaycasts = false;
  }

  private void ShowApplyButton()
  {
    this.applyButton.alpha = 1f;
    this.applyButton.interactable = true;
    this.applyButton.blocksRaycasts = true;
  }

  private void RefreshAvailableResolutions()
  {
    this.screenRes = Screen.currentResolution;
    if (!Screen.fullScreen)
      this.currentRes = new Resolution()
      {
        width = Screen.width,
        height = Screen.height,
        refreshRate = this.screenRes.refreshRate
      };
    else
      this.currentRes = this.screenRes;
    this.availableResolutions = Screen.resolutions;
  }

  private IEnumerator RefreshOnNextFrame()
  {
    yield return (object) null;
    this.RefreshAvailableResolutions();
    this.RefreshCurrentIndex();
    this.PushUpdateOptionList();
    this.UpdateApplyButton();
    this.UpdateText();
  }
}
