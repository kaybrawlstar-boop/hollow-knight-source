// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Vector3Compare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Sends Events based on the comparison of 2 Vector3's.")]
public class Vector3Compare : FsmStateAction
{
  [RequiredField]
  public FsmVector3 vector3Variable1;
  [RequiredField]
  public FsmVector3 vector3Variable2;
  [RequiredField]
  public FsmFloat tolerance;
  [HutongGames.PlayMaker.Tooltip("Event sent if Vector3 1 equals Vector3 2 (within Tolerance)")]
  public FsmEvent equal;
  [HutongGames.PlayMaker.Tooltip("Event sent if the Vector3's are not equal")]
  public FsmEvent notEqual;
  public bool everyFrame;

  public override void Reset()
  {
    this.vector3Variable1 = (FsmVector3) null;
    this.vector3Variable2 = (FsmVector3) null;
    this.tolerance = (FsmFloat) 0.0f;
    this.equal = (FsmEvent) null;
    this.notEqual = (FsmEvent) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoCompare();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoCompare();

  private void DoCompare()
  {
    if (this.vector3Variable1 == null || this.vector3Variable2 == null)
      return;
    if ((double) Mathf.Abs(this.vector3Variable1.Value.x - this.vector3Variable2.Value.x) <= (double) this.tolerance.Value && (double) Mathf.Abs(this.vector3Variable1.Value.y - this.vector3Variable2.Value.y) <= (double) this.tolerance.Value && (double) Mathf.Abs(this.vector3Variable1.Value.z - this.vector3Variable2.Value.z) <= (double) this.tolerance.Value)
      this.Fsm.Event(this.equal);
    else
      this.Fsm.Event(this.notEqual);
  }

  public override string ErrorCheck()
  {
    return FsmEvent.IsNullOrEmpty(this.equal) && FsmEvent.IsNullOrEmpty(this.notEqual) ? "Action sends no events!" : "";
  }
}
