// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetJointBreakInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[Tooltip("Gets info on the last joint break event.")]
public class GetJointBreakInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("Get the force that broke the joint.")]
  public FsmFloat breakForce;

  public override void Reset() => this.breakForce = (FsmFloat) null;

  public override void OnEnter()
  {
    this.breakForce.Value = this.Fsm.JointBreakForce;
    this.Finish();
  }
}
