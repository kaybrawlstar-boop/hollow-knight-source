// Decompiled with JetBrains decompiler
// Type: DamageEffectTicker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class DamageEffectTicker : MonoBehaviour
{
  public List<GameObject> enemyList;
  public float damageInterval;
  public string damageEvent;
  public ExtraDamageTypes extraDamageType;
  private float timer;

  private void OnEnable() => this.enemyList.Clear();

  private void Update()
  {
    this.timer += Time.deltaTime;
    if ((double) this.timer < (double) this.damageInterval)
      return;
    for (int index = 0; index < this.enemyList.Count; ++index)
    {
      if (!((Object) this.enemyList[index] == (Object) null))
      {
        PlayMakerFSM playMakerFsm = FSMUtility.LocateFSM(this.enemyList[index], "Extra Damage");
        if ((Object) playMakerFsm != (Object) null)
          playMakerFsm.SendEvent(this.damageEvent);
        this.enemyList[index].GetComponent<IExtraDamageable>()?.RecieveExtraDamage(this.extraDamageType);
      }
    }
    this.timer -= this.damageInterval;
  }

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    this.enemyList.Add(otherCollider.gameObject);
  }

  private void OnTriggerExit2D(Collider2D otherCollider)
  {
    this.enemyList.Remove(otherCollider.gameObject);
  }

  public void EmptyDamageList() => this.enemyList.Clear();

  public void SetDamageEvent(string newEvent) => this.damageEvent = newEvent;

  public void SetDamageInterval(float newInterval) => this.damageInterval = newInterval;
}
