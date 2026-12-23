// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetGravity2dScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Sets The degree to which this object is affected by gravity.  NOTE: Game object must have a rigidbody 2D.")]
public class SetGravity2dScale : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with a Rigidbody 2d attached")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gravity scale effect")]
  public FsmFloat gravityScale;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.gravityScale = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    this.DoSetGravityScale();
    this.Finish();
  }

  private void DoSetGravityScale()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.rigidbody2d.gravityScale = this.gravityScale.Value;
  }
}
