// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetIsFixedAngle2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[Obsolete("This action is obsolete; use Constraints instead.")]
[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Controls whether the rigidbody 2D should be prevented from rotating")]
public class SetIsFixedAngle2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Rigidbody2D attached")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The flag value")]
  public FsmBool isFixedAngle;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isFixedAngle = (FsmBool) false;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetIsFixedAngle();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetIsFixedAngle();

  private void DoSetIsFixedAngle()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    if (this.isFixedAngle.Value)
      this.rigidbody2d.constraints |= RigidbodyConstraints2D.FreezeRotation;
    else
      this.rigidbody2d.constraints &= ~RigidbodyConstraints2D.FreezeRotation;
  }
}
