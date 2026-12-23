// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IsKinematic2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Tests if a Game Object's Rigid Body 2D is Kinematic.")]
public class IsKinematic2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("the GameObject with a Rigidbody2D attached")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Event Sent if Kinematic")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if not Kinematic")]
  public FsmEvent falseEvent;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the Kinematic state")]
  public FsmBool store;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame")]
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
    this.DoIsKinematic();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoIsKinematic();

  private void DoIsKinematic()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    bool isKinematic = this.rigidbody2d.isKinematic;
    this.store.Value = isKinematic;
    this.Fsm.Event(isKinematic ? this.trueEvent : this.falseEvent);
  }
}
