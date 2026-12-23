// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FsmStateTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[ActionTarget(typeof (PlayMakerFSM), "gameObject,fsmName", false)]
[HutongGames.PlayMaker.Tooltip("Tests if an FSM is in the specified State.")]
public class FsmStateTest : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject that owns the FSM.")]
  public FsmGameObject gameObject;
  [UIHint(UIHint.FsmName)]
  [HutongGames.PlayMaker.Tooltip("Optional name of Fsm on Game Object. Useful if there is more than one FSM on the GameObject.")]
  public FsmString fsmName;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Check to see if the FSM is in this state.")]
  public FsmString stateName;
  [HutongGames.PlayMaker.Tooltip("Event to send if the FSM is in the specified state.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if the FSM is NOT in the specified state.")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result of this test in a bool variable. Useful if other actions depend on this test.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if you're waiting for a particular state.")]
  public bool everyFrame;
  private GameObject previousGo;
  private PlayMakerFSM fsm;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.fsmName = (FsmString) null;
    this.stateName = (FsmString) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoFsmStateTest();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFsmStateTest();

  private void DoFsmStateTest()
  {
    GameObject go = this.gameObject.Value;
    if ((Object) go == (Object) null)
      return;
    if ((Object) go != (Object) this.previousGo)
    {
      this.fsm = ActionHelpers.GetGameObjectFsm(go, this.fsmName.Value);
      this.previousGo = go;
    }
    if ((Object) this.fsm == (Object) null)
      return;
    bool flag = false;
    if (this.fsm.ActiveStateName == this.stateName.Value)
    {
      this.Fsm.Event(this.trueEvent);
      flag = true;
    }
    else
      this.Fsm.Event(this.falseEvent);
    this.storeResult.Value = flag;
  }
}
