// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetCurrentResolution
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Application)]
[HutongGames.PlayMaker.Tooltip("Get the current resolution")]
public class GetCurrentResolution : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("The current resolution width")]
  [UIHint(UIHint.Variable)]
  public FsmFloat width;
  [HutongGames.PlayMaker.Tooltip("The current resolution height")]
  [UIHint(UIHint.Variable)]
  public FsmFloat height;
  [HutongGames.PlayMaker.Tooltip("The current resolution refrehs rate")]
  [UIHint(UIHint.Variable)]
  public FsmFloat refreshRate;
  [HutongGames.PlayMaker.Tooltip("The current resolution ( width, height, refreshRate )")]
  [UIHint(UIHint.Variable)]
  public FsmVector3 currentResolution;

  public override void Reset()
  {
    this.width = (FsmFloat) null;
    this.height = (FsmFloat) null;
    this.refreshRate = (FsmFloat) null;
    this.currentResolution = (FsmVector3) null;
  }

  public override void OnEnter()
  {
    this.width.Value = (float) Screen.currentResolution.width;
    this.height.Value = (float) Screen.currentResolution.height;
    this.refreshRate.Value = (float) Screen.currentResolution.refreshRate;
    FsmVector3 currentResolution1 = this.currentResolution;
    Resolution currentResolution2 = Screen.currentResolution;
    double width = (double) currentResolution2.width;
    currentResolution2 = Screen.currentResolution;
    double height = (double) currentResolution2.height;
    currentResolution2 = Screen.currentResolution;
    double refreshRate = (double) currentResolution2.refreshRate;
    Vector3 vector3 = new Vector3((float) width, (float) height, (float) refreshRate);
    currentResolution1.Value = vector3;
    this.Finish();
  }
}
