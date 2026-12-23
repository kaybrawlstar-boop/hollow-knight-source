// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuDisplaySetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HKMenu;
using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuDisplaySetting : 
  MenuOptionHorizontal,
  IMoveHandler,
  IEventSystemHandler,
  IMenuOptionListSetting,
  IPointerClickHandler
{
  private bool verboseMode;
  private Display[] availableDisplays;
  private bool dontMove;

  public void OnEnable() => this.RefreshControls();

  public new void OnMove(AxisEventData move)
  {
    if (this.MoveOption(move.moveDir))
      this.UpdateMonitorSetting();
    else
      base.OnMove(move);
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    this.PointerClickCheckArrows(eventData);
    this.UpdateMonitorSetting();
  }

  public void RefreshControls()
  {
    this.RefreshCurrentIndex();
    this.PushUpdateOptionList();
    this.UpdateText();
  }

  public void DisableMonitorSelectSetting()
  {
    this.SetOptionTo(0);
    this.UpdateMonitorSetting();
  }

  private void UpdateMonitorSetting()
  {
    Debug.Log((object) "UpdateMonitorSetting...");
    this.StartCoroutine((IEnumerator) this.TargetDisplayHack(this.selectedOptionIndex));
  }

  public void RefreshCurrentIndex()
  {
    this.availableDisplays = Display.displays;
    if (this.verboseMode)
      Debug.LogFormat("Monitor Select: There are {0} displays available.", (object) this.availableDisplays.Length);
    bool flag = false;
    for (int index = 0; index < this.availableDisplays.Length; ++index)
    {
      if (Display.main == this.availableDisplays[index])
      {
        this.selectedOptionIndex = index;
        flag = true;
      }
    }
    if (flag)
      return;
    Debug.LogError((object) "Could not find currently active display");
  }

  public void PushUpdateOptionList()
  {
    string[] optionList = new string[this.availableDisplays.Length];
    for (int index = 0; index < this.availableDisplays.Length; ++index)
      optionList[index] = (index + 1).ToString();
    this.SetOptionList(optionList);
  }

  private IEnumerator TargetDisplayHack(int targetDisplay)
  {
    this.dontMove = true;
    int screenWidth = Screen.width;
    int screenHeight = Screen.height;
    PlayerPrefs.SetInt("UnitySelectMonitor", targetDisplay);
    Screen.SetResolution(800, 600, Screen.fullScreen);
    yield return (object) null;
    Screen.SetResolution(screenWidth, screenHeight, Screen.fullScreen);
    this.dontMove = false;
  }
}
