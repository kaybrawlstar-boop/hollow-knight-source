// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Gets the Position of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
public class GetPosition : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmVector3 vector;
  [UIHint(UIHint.Variable)]
  public FsmFloat x;
  [UIHint(UIHint.Variable)]
  public FsmFloat y;
  [UIHint(UIHint.Variable)]
  public FsmFloat z;
  public Space space;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.vector = (FsmVector3) null;
    this.x = (FsmFloat) null;
    this.y = (FsmFloat) null;
    this.z = (FsmFloat) null;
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
    this.vector.Value = vector3;
    this.x.Value = vector3.x;
    this.y.Value = vector3.y;
    this.z.Value = vector3.z;
  }
}
