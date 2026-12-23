// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayerDataBoolTrueAndFalse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Checks whether a player bool is true and another is false. Sends event.")]
public class PlayerDataBoolTrueAndFalse : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameManager reference, set this to the global variable GameManager.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmString trueBool;
  [RequiredField]
  public FsmString falseBool;
  [HutongGames.PlayMaker.Tooltip("Event to send if conditions met.")]
  public FsmEvent isTrue;
  [HutongGames.PlayMaker.Tooltip("Event to send if conditions not met.")]
  public FsmEvent isFalse;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.trueBool = (FsmString) null;
    this.falseBool = (FsmString) null;
    this.isTrue = (FsmEvent) null;
    this.isFalse = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    GameManager component = ownerDefaultTarget.GetComponent<GameManager>();
    if ((Object) component == (Object) null)
      return;
    if (component.GetPlayerDataBool(this.trueBool.Value) && !component.GetPlayerDataBool(this.falseBool.Value))
      this.Fsm.Event(this.isTrue);
    else
      this.Fsm.Event(this.isFalse);
    this.Finish();
  }
}
