// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTransformParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Sets the Parent of a Game Object. It uses the Transform.SetParent method")]
public class SetTransformParent : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to parent.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The new parent for the Game Object.")]
  public FsmGameObject parent;
  [HutongGames.PlayMaker.Tooltip("If true, the parent-relative position, scale and rotation is modified such that the object keeps the same world space position, rotation and scale as before.")]
  public FsmBool worldPositionStays;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.parent = (FsmGameObject) null;
    this.worldPositionStays = (FsmBool) true;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    GameObject gameObject = this.parent.Value;
    Transform parent = (Transform) null;
    if ((Object) gameObject != (Object) null)
      parent = gameObject.transform;
    if ((Object) ownerDefaultTarget != (Object) null)
      ownerDefaultTarget.transform.SetParent(parent, this.worldPositionStays.Value);
    this.Finish();
  }
}
