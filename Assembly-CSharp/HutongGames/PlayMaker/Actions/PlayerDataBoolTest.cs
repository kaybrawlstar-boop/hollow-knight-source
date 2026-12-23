// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayerDataBoolTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Sends Events based on the value of a Boolean Variable.")]
public class PlayerDataBoolTest : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameManager reference, set this to the global variable GameManager.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmString boolName;
  [HutongGames.PlayMaker.Tooltip("Event to send if the Bool variable is True.")]
  public FsmEvent isTrue;
  [HutongGames.PlayMaker.Tooltip("Event to send if the Bool variable is False.")]
  public FsmEvent isFalse;
  private bool boolCheck;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.boolName = (FsmString) null;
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
    this.boolCheck = component.GetPlayerDataBool(this.boolName.Value);
    if (this.boolCheck)
      this.Fsm.Event(this.isTrue);
    else
      this.Fsm.Event(this.isFalse);
    this.Finish();
  }
}
