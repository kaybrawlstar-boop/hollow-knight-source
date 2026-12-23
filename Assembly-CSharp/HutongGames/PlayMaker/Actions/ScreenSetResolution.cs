// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ScreenSetResolution
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Application)]
[HutongGames.PlayMaker.Tooltip("Set the resolution")]
public class ScreenSetResolution : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("Full Screen mode")]
  public FsmBool fullScreen;
  [HutongGames.PlayMaker.Tooltip("The resolution width")]
  public FsmInt width;
  [HutongGames.PlayMaker.Tooltip("The resolution height")]
  public FsmInt height;
  [HutongGames.PlayMaker.Tooltip("The current resolution refresh rate")]
  [UIHint(UIHint.Variable)]
  public FsmInt preferedRefreshRate;
  [HutongGames.PlayMaker.Tooltip("The current resolution ( width, height, refreshRate )")]
  [UIHint(UIHint.Variable)]
  public FsmVector3 orResolution;

  public override void Reset()
  {
    this.width = (FsmInt) null;
    this.height = (FsmInt) null;
    this.preferedRefreshRate = new FsmInt();
    this.preferedRefreshRate.UseVariable = true;
    this.orResolution = (FsmVector3) null;
    this.fullScreen = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (!this.orResolution.IsNone)
    {
      if (this.preferedRefreshRate.IsNone)
        Screen.SetResolution((int) this.orResolution.Value.x, (int) this.orResolution.Value.y, this.fullScreen.Value);
      else
        Screen.SetResolution((int) this.orResolution.Value.x, (int) this.orResolution.Value.y, this.fullScreen.Value, (int) this.orResolution.Value.z);
    }
    else if (this.preferedRefreshRate.IsNone)
      Screen.SetResolution(this.width.Value, this.height.Value, this.fullScreen.Value);
    else
      Screen.SetResolution(this.width.Value, this.height.Value, this.fullScreen.Value, this.preferedRefreshRate.Value);
    this.Finish();
  }
}
