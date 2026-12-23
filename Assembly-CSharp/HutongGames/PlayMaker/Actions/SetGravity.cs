// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetGravity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Sets the gravity vector, or individual axis.")]
public class SetGravity : FsmStateAction
{
  public FsmVector3 vector;
  public FsmFloat x;
  public FsmFloat y;
  public FsmFloat z;
  public bool everyFrame;

  public override void Reset()
  {
    this.vector = (FsmVector3) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.z = fsmFloat3;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetGravity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetGravity();

  private void DoSetGravity()
  {
    Vector3 vector3 = this.vector.Value;
    if (!this.x.IsNone)
      vector3.x = this.x.Value;
    if (!this.y.IsNone)
      vector3.y = this.y.Value;
    if (!this.z.IsNone)
      vector3.z = this.z.Value;
    Physics.gravity = vector3;
  }
}
