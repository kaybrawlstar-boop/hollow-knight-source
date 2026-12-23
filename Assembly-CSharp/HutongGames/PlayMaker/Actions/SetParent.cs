// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Sets the Parent of a Game Object.")]
public class SetParent : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to parent.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The new parent for the Game Object.")]
  public FsmGameObject parent;
  [HutongGames.PlayMaker.Tooltip("Set the local position to 0,0,0 after parenting.")]
  public FsmBool resetLocalPosition;
  [HutongGames.PlayMaker.Tooltip("Set the local rotation to 0,0,0 after parenting.")]
  public FsmBool resetLocalRotation;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.parent = (FsmGameObject) null;
    this.resetLocalPosition = (FsmBool) null;
    this.resetLocalRotation = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
    {
      ownerDefaultTarget.transform.parent = (Object) this.parent.Value == (Object) null ? (Transform) null : this.parent.Value.transform;
      if (this.resetLocalPosition.Value)
        ownerDefaultTarget.transform.localPosition = Vector3.zero;
      if (this.resetLocalRotation.Value)
        ownerDefaultTarget.transform.localRotation = Quaternion.identity;
    }
    this.Finish();
  }
}
