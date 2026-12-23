// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GameObjectIsVisible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[ActionTarget(typeof (GameObject), "gameObject", false)]
[HutongGames.PlayMaker.Tooltip("Tests if a Game Object is visible.")]
public class GameObjectIsVisible : ComponentAction<Renderer>
{
  [RequiredField]
  [CheckForComponent(typeof (Renderer))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to test.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Event to send if the GameObject is visible.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if the GameObject is NOT visible.")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a bool variable.")]
  public FsmBool storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoIsVisible();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoIsVisible();

  private void DoIsVisible()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    bool isVisible = this.renderer.isVisible;
    this.storeResult.Value = isVisible;
    this.Fsm.Event(isVisible ? this.trueEvent : this.falseEvent);
  }
}
