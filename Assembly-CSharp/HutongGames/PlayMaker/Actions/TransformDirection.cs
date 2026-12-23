// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.TransformDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Transforms a Direction from a Game Object's local space to world space.")]
public class TransformDirection : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmVector3 localDirection;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector3 storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.localDirection = (FsmVector3) null;
    this.storeResult = (FsmVector3) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoTransformDirection();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoTransformDirection();

  private void DoTransformDirection()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this.storeResult.Value = ownerDefaultTarget.transform.TransformDirection(this.localDirection.Value);
  }
}
