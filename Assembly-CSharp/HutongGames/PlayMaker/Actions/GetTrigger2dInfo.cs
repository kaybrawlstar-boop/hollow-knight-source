// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetTrigger2dInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Gets info on the last Trigger 2d event and store in variables.  See Unity and PlayMaker docs on Unity 2D physics.")]
public class GetTrigger2dInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the GameObject hit.")]
  public FsmGameObject gameObjectHit;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The number of separate shaped regions in the collider.")]
  public FsmInt shapeCount;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Useful for triggering different effects. Audio, particles...")]
  public FsmString physics2dMaterialName;

  public override void Reset()
  {
    this.gameObjectHit = (FsmGameObject) null;
    this.shapeCount = (FsmInt) null;
    this.physics2dMaterialName = (FsmString) null;
  }

  private void StoreTriggerInfo()
  {
    if ((Object) this.Fsm.TriggerCollider2D == (Object) null)
      return;
    this.gameObjectHit.Value = this.Fsm.TriggerCollider2D.gameObject;
    this.shapeCount.Value = this.Fsm.TriggerCollider2D.shapeCount;
    this.physics2dMaterialName.Value = (Object) this.Fsm.TriggerCollider2D.sharedMaterial != (Object) null ? this.Fsm.TriggerCollider2D.sharedMaterial.name : "";
  }

  public override void OnEnter()
  {
    this.StoreTriggerInfo();
    this.Finish();
  }
}
