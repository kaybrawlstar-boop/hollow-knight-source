// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetTriggerInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Gets info on the last Trigger event and store in variables.")]
public class GetTriggerInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmGameObject gameObjectHit;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Useful for triggering different effects. Audio, particles...")]
  public FsmString physicsMaterialName;

  public override void Reset()
  {
    this.gameObjectHit = (FsmGameObject) null;
    this.physicsMaterialName = (FsmString) null;
  }

  private void StoreTriggerInfo()
  {
    if ((Object) this.Fsm.TriggerCollider == (Object) null)
      return;
    this.gameObjectHit.Value = this.Fsm.TriggerCollider.gameObject;
    this.physicsMaterialName.Value = this.Fsm.TriggerCollider.material.name;
  }

  public override void OnEnter()
  {
    this.StoreTriggerInfo();
    this.Finish();
  }
}
