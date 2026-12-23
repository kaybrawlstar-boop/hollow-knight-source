// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetParticleCollisionInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[Tooltip("Gets info on the last particle collision event. See Unity Particle System docs.")]
public class GetParticleCollisionInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("Get the GameObject hit.")]
  public FsmGameObject gameObjectHit;

  public override void Reset() => this.gameObjectHit = (FsmGameObject) null;

  private void StoreCollisionInfo() => this.gameObjectHit.Value = this.Fsm.ParticleCollisionGO;

  public override void OnEnter()
  {
    this.StoreCollisionInfo();
    this.Finish();
  }
}
