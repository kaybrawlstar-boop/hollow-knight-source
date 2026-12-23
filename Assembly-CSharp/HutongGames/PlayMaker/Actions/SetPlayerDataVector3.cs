// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetPlayerDataVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("PlayerData")]
[HutongGames.PlayMaker.Tooltip("Sends a Message to PlayerData to send and receive data.")]
public class SetPlayerDataVector3 : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameManager reference, set this to the global variable GameManager.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmString vector3Name;
  [RequiredField]
  public FsmVector3 value;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.vector3Name = (FsmString) null;
    this.value = (FsmVector3) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    GameManager component = ownerDefaultTarget.GetComponent<GameManager>();
    if ((Object) component == (Object) null)
    {
      Debug.Log((object) "SetPlayerDataInt: could not find a GameManager on this object, please refere to the GameManager global variable");
    }
    else
    {
      component.SetPlayerDataVector3(this.vector3Name.Value, this.value.Value);
      this.Finish();
    }
  }
}
