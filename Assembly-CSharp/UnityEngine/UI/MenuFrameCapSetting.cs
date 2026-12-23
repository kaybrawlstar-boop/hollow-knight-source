// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuFrameCapSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HKMenu;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuFrameCapSetting : 
  MenuOptionHorizontal,
  IMoveHandler,
  IEventSystemHandler,
  IMenuOptionListSetting,
  IPointerClickHandler
{
  private int[] frameCapValues = new int[8]
  {
    -1,
    30,
    50,
    60,
    72,
    100,
    120,
    144 /*0x90*/
  };
  private int tfrOff = -1;
  private GameSettings gs;
  public FixVerticalAlign textAligner;

  public void OnEnable() => this.RefreshControls();

  public new void OnMove(AxisEventData move)
  {
    if (this.MoveOption(move.moveDir))
      this.UpdateFrameCapSetting();
    else
      base.OnMove(move);
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    this.PointerClickCheckArrows(eventData);
    this.UpdateFrameCapSetting();
  }

  public void RefreshControls()
  {
    this.RefreshCurrentIndex();
    this.PushUpdateOptionList();
    if (this.selectedOptionIndex == 0)
    {
      this.optionText.text = Language.Language.Get("MOH_OFF", "MainMenu");
      this.textAligner.AlignText();
    }
    else
      this.UpdateText();
  }

  public void DisableFrameCapSetting()
  {
    this.SetOptionTo(0);
    this.UpdateFrameCapSetting();
  }

  public void ApplyValueFromGameSettings()
  {
    Application.targetFrameRate = GameManager.instance.gameSettings.targetFrameRate;
    this.RefreshControls();
  }

  private void UpdateFrameCapSetting()
  {
    if (this.selectedOptionIndex == 0)
    {
      this.optionText.text = Language.Language.Get("MOH_OFF", "MainMenu");
      this.textAligner.AlignText();
    }
    else
      UIManager.instance.DisableVsyncSetting();
    GameManager.instance.gameSettings.targetFrameRate = this.frameCapValues[this.selectedOptionIndex];
    Application.targetFrameRate = this.frameCapValues[this.selectedOptionIndex];
  }

  public void RefreshCurrentIndex()
  {
    bool flag = false;
    for (int index = 0; index < this.frameCapValues.Length; ++index)
    {
      if (Application.targetFrameRate == this.frameCapValues[index])
      {
        this.selectedOptionIndex = index;
        flag = true;
      }
    }
    if (flag)
      return;
    Debug.LogError((object) ("Couldn't match current Target Frame Rate setting - " + Application.targetFrameRate.ToString()));
  }

  public void PushUpdateOptionList()
  {
    string[] optionList = new string[this.frameCapValues.Length];
    for (int index = 0; index < this.frameCapValues.Length; ++index)
      optionList[index] = this.frameCapValues[index].ToString();
    this.SetOptionList(optionList);
  }
}
