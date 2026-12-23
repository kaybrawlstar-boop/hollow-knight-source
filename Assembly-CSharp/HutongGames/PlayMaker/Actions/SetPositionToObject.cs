// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetPositionToObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Sets the Position of a Game Object to another Game Object's position")]
public class SetPositionToObject : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to position.")]
  public FsmOwnerDefault gameObject;
  public FsmGameObject targetObject;
  public FsmFloat xOffset;
  public FsmFloat yOffset;
  public FsmFloat zOffset;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.targetObject = (FsmGameObject) null;
    this.xOffset = (FsmFloat) null;
    this.yOffset = (FsmFloat) null;
    this.zOffset = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.DoSetPosition();
    this.Finish();
  }

  private void DoSetPosition()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null || this.targetObject.IsNone || (Object) this.targetObject.Value == (Object) null)
      return;
    Vector3 vector3 = this.targetObject.Value.transform.position;
    if (!this.xOffset.IsNone)
      vector3 = new Vector3(vector3.x + this.xOffset.Value, vector3.y, vector3.z);
    if (!this.yOffset.IsNone)
      vector3 = new Vector3(vector3.x, vector3.y + this.yOffset.Value, vector3.z);
    if (!this.zOffset.IsNone)
      vector3 = new Vector3(vector3.x, vector3.y, vector3.z + this.zOffset.Value);
    ownerDefaultTarget.transform.position = vector3;
  }
}
