// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GameObjectCompareTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Tests if a Game Object has a tag.")]
public class GameObjectCompareTag : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to test.")]
  public FsmGameObject gameObject;
  [RequiredField]
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("The Tag to check for.")]
  public FsmString tag;
  [HutongGames.PlayMaker.Tooltip("Event to send if the GameObject has the Tag.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if the GameObject does not have the Tag.")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a Bool variable.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.tag = (FsmString) "Untagged";
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoCompareTag();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoCompareTag();

  private void DoCompareTag()
  {
    bool flag = false;
    if ((Object) this.gameObject.Value != (Object) null)
      flag = this.gameObject.Value.CompareTag(this.tag.Value);
    this.storeResult.Value = flag;
    this.Fsm.Event(flag ? this.trueEvent : this.falseEvent);
  }
}
