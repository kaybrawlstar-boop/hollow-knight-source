// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GameObjectChanged
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Tests if the value of a GameObject variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
public class GameObjectChanged : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The GameObject variable to watch for a change.")]
  public FsmGameObject gameObjectVariable;
  [HutongGames.PlayMaker.Tooltip("Event to send if the variable changes.")]
  public FsmEvent changedEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Set to True if the variable changes.")]
  public FsmBool storeResult;
  private GameObject previousValue;

  public override void Reset()
  {
    this.gameObjectVariable = (FsmGameObject) null;
    this.changedEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.gameObjectVariable.IsNone)
      this.Finish();
    else
      this.previousValue = this.gameObjectVariable.Value;
  }

  public override void OnUpdate()
  {
    this.storeResult.Value = false;
    if (!((Object) this.gameObjectVariable.Value != (Object) this.previousValue))
      return;
    this.storeResult.Value = true;
    this.Fsm.Event(this.changedEvent);
  }
}
