// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetPlayerDataVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("PlayerData")]
[HutongGames.PlayMaker.Tooltip("Sends a Message to PlayerData to send and receive data.")]
public class GetPlayerDataVector3 : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameManager reference, set this to the global variable GameManager.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmString vector3Name;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector3 storeValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.vector3Name = (FsmString) null;
    this.storeValue = (FsmVector3) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    GameManager component = ownerDefaultTarget.GetComponent<GameManager>();
    if ((Object) component == (Object) null)
    {
      Debug.Log((object) "GetPlayerDataString: could not find a GameManager on this object, please refere to the GameManager global variable");
    }
    else
    {
      this.storeValue.Value = component.GetPlayerDataVector3(this.vector3Name.Value);
      this.Finish();
    }
  }
}
