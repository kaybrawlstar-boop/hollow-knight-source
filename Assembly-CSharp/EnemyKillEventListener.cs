// Decompiled with JetBrains decompiler
// Type: EnemyKillEventListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyKillEventListener : MonoBehaviour
{
  public EventRegister killEvent;
  private HealthManager healthManager;

  private void Awake() => this.healthManager = this.GetComponent<HealthManager>();

  private void OnEnable()
  {
    if (!(bool) (Object) this.killEvent)
      return;
    this.killEvent.OnReceivedEvent += new EventRegister.RegisteredEvent(this.Die);
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.killEvent)
      return;
    this.killEvent.OnReceivedEvent -= new EventRegister.RegisteredEvent(this.Die);
  }

  private void Die()
  {
    if (!(bool) (Object) this.healthManager)
      return;
    this.healthManager.Hit(new HitInstance()
    {
      AttackType = AttackTypes.Generic,
      CircleDirection = false,
      DamageDealt = 9999,
      Direction = 0.0f,
      IgnoreInvulnerable = true,
      Multiplier = 1f
    });
  }
}
