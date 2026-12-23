// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FsmStateActionAdvanced
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public abstract class FsmStateActionAdvanced : FsmStateAction
{
  [ActionSection("Update type")]
  [Tooltip("Repeat every frame.")]
  public bool everyFrame;
  public FsmStateActionAdvanced.FrameUpdateSelector updateType;

  public abstract void OnActionUpdate();

  public override void Reset()
  {
    this.everyFrame = false;
    this.updateType = FsmStateActionAdvanced.FrameUpdateSelector.OnUpdate;
  }

  public override void OnPreprocess()
  {
    base.OnPreprocess();
    this.Fsm.HandleFixedUpdate = true;
  }

  public override void OnUpdate()
  {
    if (this.updateType == FsmStateActionAdvanced.FrameUpdateSelector.OnUpdate)
      this.OnActionUpdate();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnLateUpdate()
  {
    if (this.updateType == FsmStateActionAdvanced.FrameUpdateSelector.OnLateUpdate)
      this.OnActionUpdate();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate()
  {
    if (this.updateType == FsmStateActionAdvanced.FrameUpdateSelector.OnFixedUpdate)
      this.OnActionUpdate();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public enum FrameUpdateSelector
  {
    OnUpdate,
    OnLateUpdate,
    OnFixedUpdate,
  }
}
