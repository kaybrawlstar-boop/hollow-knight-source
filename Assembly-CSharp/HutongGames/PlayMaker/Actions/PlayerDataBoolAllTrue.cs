// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayerDataBoolAllTrue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Sends Events based on the value of a Boolean Variable.")]
public class PlayerDataBoolAllTrue : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameManager reference, set this to the global variable GameManager.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmString[] stringVariables;
  [HutongGames.PlayMaker.Tooltip("Event to send if all the Bool variables are True.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if not all the bool variables are true.")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a Bool variable.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;
  private bool boolCheck;
  private GameManager gm;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.stringVariables = (FsmString[]) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this.gm = ownerDefaultTarget.GetComponent<GameManager>();
    if ((Object) this.gm == (Object) null)
      return;
    this.DoAllTrue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoAllTrue();

  private void DoAllTrue()
  {
    if (this.stringVariables.Length == 0)
      return;
    bool flag = true;
    for (int index = 0; index < this.stringVariables.Length; ++index)
    {
      if (!this.gm.GetPlayerDataBool(this.stringVariables[index].Value))
      {
        flag = false;
        break;
      }
    }
    if (flag)
      this.Fsm.Event(this.trueEvent);
    else
      this.Fsm.Event(this.falseEvent);
    this.storeResult.Value = flag;
  }
}
