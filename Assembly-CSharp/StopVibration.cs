// Decompiled with JetBrains decompiler
// Type: StopVibration
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight")]
public class StopVibration : FsmStateAction
{
  private FsmString fsmTag;

  public override void Reset()
  {
    base.Reset();
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.fsmTag = fsmString;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    if (this.fsmTag == null || this.fsmTag.IsNone || string.IsNullOrEmpty(this.fsmTag.Value))
      VibrationManager.StopAllVibration();
    else
      VibrationManager.GetMixer()?.StopAllEmissionsWithTag(this.fsmTag.Value);
    this.Finish();
  }
}
