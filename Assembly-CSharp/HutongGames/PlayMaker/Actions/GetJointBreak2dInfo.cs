// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetJointBreak2dInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Gets info on the last joint break 2D event.")]
public class GetJointBreak2dInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [ObjectType(typeof (Joint2D))]
  [HutongGames.PlayMaker.Tooltip("Get the broken joint.")]
  public FsmObject brokenJoint;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the reaction force exerted by the broken joint. Unity 5.3+")]
  public FsmVector2 reactionForce;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the magnitude of the reaction force exerted by the broken joint. Unity 5.3+")]
  public FsmFloat reactionForceMagnitude;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the reaction torque exerted by the broken joint. Unity 5.3+")]
  public FsmFloat reactionTorque;

  public override void Reset()
  {
    this.brokenJoint = (FsmObject) null;
    this.reactionForce = (FsmVector2) null;
    this.reactionTorque = (FsmFloat) null;
  }

  private void StoreInfo()
  {
    if ((Object) this.Fsm.BrokenJoint2D == (Object) null)
      return;
    this.brokenJoint.Value = (Object) this.Fsm.BrokenJoint2D;
    this.reactionForce.Value = this.Fsm.BrokenJoint2D.reactionForce;
    this.reactionForceMagnitude.Value = this.Fsm.BrokenJoint2D.reactionForce.magnitude;
    this.reactionTorque.Value = this.Fsm.BrokenJoint2D.reactionTorque;
  }

  public override void OnEnter()
  {
    this.StoreInfo();
    this.Finish();
  }
}
