// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.WakeAllRigidBodies
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Rigid bodies start sleeping when they come to rest. This action wakes up all rigid bodies in the scene. E.g., if you Set Gravity and want objects at rest to respond.")]
public class WakeAllRigidBodies : FsmStateAction
{
  public bool everyFrame;
  private Rigidbody[] bodies;

  public override void Reset() => this.everyFrame = false;

  public override void OnEnter()
  {
    this.bodies = UnityEngine.Object.FindObjectsOfType((System.Type) typeof (Rigidbody)) as Rigidbody[];
    this.DoWakeAll();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoWakeAll();

  private void DoWakeAll()
  {
    this.bodies = UnityEngine.Object.FindObjectsOfType((System.Type) typeof (Rigidbody)) as Rigidbody[];
    if (this.bodies == null)
      return;
    foreach (Rigidbody body in this.bodies)
      body.WakeUp();
  }
}
