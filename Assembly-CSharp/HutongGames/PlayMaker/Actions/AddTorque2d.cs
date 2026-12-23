// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AddTorque2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Adds a 2d torque (rotational force) to a Game Object.")]
public class AddTorque2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to add torque to.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Option for applying the force")]
  public ForceMode2D forceMode;
  [HutongGames.PlayMaker.Tooltip("Torque")]
  public FsmFloat torque;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.torque = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoAddTorque();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate() => this.DoAddTorque();

  private void DoAddTorque()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.rigidbody2d.AddTorque(this.torque.Value, this.forceMode);
  }
}
