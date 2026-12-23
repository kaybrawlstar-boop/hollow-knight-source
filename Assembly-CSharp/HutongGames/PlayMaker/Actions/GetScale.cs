// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Gets the Scale of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
public class GetScale : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmVector3 vector;
  [UIHint(UIHint.Variable)]
  public FsmFloat xScale;
  [UIHint(UIHint.Variable)]
  public FsmFloat yScale;
  [UIHint(UIHint.Variable)]
  public FsmFloat zScale;
  public Space space;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.vector = (FsmVector3) null;
    this.xScale = (FsmFloat) null;
    this.yScale = (FsmFloat) null;
    this.zScale = (FsmFloat) null;
    this.space = Space.World;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetScale();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetScale();

  private void DoGetScale()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    Vector3 vector3 = this.space == Space.World ? ownerDefaultTarget.transform.lossyScale : ownerDefaultTarget.transform.localScale;
    this.vector.Value = vector3;
    this.xScale.Value = vector3.x;
    this.yScale.Value = vector3.y;
    this.zScale.Value = vector3.z;
  }
}
