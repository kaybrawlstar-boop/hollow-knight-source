// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IsFixedAngle2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Is the rigidbody2D constrained from rotating?Note: Prefer SetRigidBody2dConstraints when working in Unity 5")]
public class IsFixedAngle2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Rigidbody2D attached")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Event sent if the Rigidbody2D does have fixed angle")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if the Rigidbody2D doesn't have fixed angle")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the fixedAngle flag")]
  public FsmBool store;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.store = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoIsFixedAngle();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoIsFixedAngle();

  private void DoIsFixedAngle()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    bool flag = (this.rigidbody2d.constraints & RigidbodyConstraints2D.FreezeRotation) != 0;
    this.store.Value = flag;
    this.Fsm.Event(flag ? this.trueEvent : this.falseEvent);
  }
}
