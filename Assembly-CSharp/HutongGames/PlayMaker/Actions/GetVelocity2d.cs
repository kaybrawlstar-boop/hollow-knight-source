// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetVelocity2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Gets the 2d Velocity of a Game Object and stores it in a Vector2 Variable or each Axis in a Float Variable. NOTE: The Game Object must have a Rigid Body 2D.")]
public class GetVelocity2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Rigidbody2D attached")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The velocity")]
  public FsmVector2 vector;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The x value of the velocity")]
  public FsmFloat x;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The y value of the velocity")]
  public FsmFloat y;
  [HutongGames.PlayMaker.Tooltip("The space reference to express the velocity")]
  public Space space;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.vector = (FsmVector2) null;
    this.x = (FsmFloat) null;
    this.y = (FsmFloat) null;
    this.space = Space.World;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetVelocity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetVelocity();

  private void DoGetVelocity()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    Vector2 direction = this.rigidbody2d.velocity;
    if (this.space == Space.Self)
      direction = (Vector2) this.rigidbody2d.transform.InverseTransformDirection((Vector3) direction);
    this.vector.Value = direction;
    this.x.Value = direction.x;
    this.y.Value = direction.y;
  }
}
