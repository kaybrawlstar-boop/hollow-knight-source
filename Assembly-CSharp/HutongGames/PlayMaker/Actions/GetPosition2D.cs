// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetPosition2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Gets the 2D Position of a Game Object and stores it in a Vector2 Variable or each Axis in a Float Variable")]
public class GetPosition2D : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmVector2 vector;
  [UIHint(UIHint.Variable)]
  public FsmFloat x;
  [UIHint(UIHint.Variable)]
  public FsmFloat y;
  public Space space;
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
    this.DoGetPosition();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetPosition();

  private void DoGetPosition()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    Vector3 vector3 = this.space == Space.World ? ownerDefaultTarget.transform.position : ownerDefaultTarget.transform.localPosition;
    this.vector.Value = (Vector2) vector3;
    this.x.Value = vector3.x;
    this.y.Value = vector3.y;
  }
}
