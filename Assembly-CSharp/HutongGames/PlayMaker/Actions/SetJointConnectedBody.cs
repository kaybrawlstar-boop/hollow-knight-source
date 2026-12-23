// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetJointConnectedBody
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Connect a joint to a game object.")]
public class SetJointConnectedBody : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Joint))]
  [HutongGames.PlayMaker.Tooltip("The joint to connect. Requires a Joint component.")]
  public FsmOwnerDefault joint;
  [CheckForComponent(typeof (Rigidbody))]
  [HutongGames.PlayMaker.Tooltip("The game object to connect to the Joint. Set to none to connect the Joint to the world.")]
  public FsmGameObject rigidBody;

  public override void Reset()
  {
    this.joint = (FsmOwnerDefault) null;
    this.rigidBody = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.joint);
    if ((Object) ownerDefaultTarget != (Object) null)
    {
      Joint component = ownerDefaultTarget.GetComponent<Joint>();
      if ((Object) component != (Object) null)
        component.connectedBody = (Object) this.rigidBody.Value == (Object) null ? (Rigidbody) null : this.rigidBody.Value.GetComponent<Rigidbody>();
    }
    this.Finish();
  }
}
