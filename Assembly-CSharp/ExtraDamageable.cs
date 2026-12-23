// Decompiled with JetBrains decompiler
// Type: ExtraDamageable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class ExtraDamageable : MonoBehaviour, IExtraDamageable
{
  private PlayMakerFSM healthManagerFsm;
  private FsmBool invincibleVar;
  private FsmInt hpVar;
  private SpriteFlash spriteFlash;
  private bool isSpellVulnerable;
  private HealthManager healthManager;
  [SerializeField]
  private RandomAudioClipTable impactClipTable;
  [SerializeField]
  private AudioSource audioPlayerPrefab;
  private bool damagedThisFrame;

  protected void Awake()
  {
    this.healthManagerFsm = FSMUtility.LocateFSM(this.gameObject, "health_manager_enemy");
    if ((Object) this.healthManagerFsm != (Object) null)
    {
      this.invincibleVar = this.healthManagerFsm.FsmVariables.GetFsmBool("Invincible");
      this.hpVar = this.healthManagerFsm.FsmVariables.GetFsmInt("HP");
    }
    this.healthManager = this.GetComponent<HealthManager>();
    this.spriteFlash = this.GetComponent<SpriteFlash>();
    this.isSpellVulnerable = this.gameObject.CompareTag("Spell Vulnerable");
  }

  private void LateUpdate() => this.damagedThisFrame = false;

  public void RecieveExtraDamage(ExtraDamageTypes extraDamageType)
  {
    if (this.damagedThisFrame)
      return;
    this.damagedThisFrame = true;
    if (!this.isSpellVulnerable && (this.invincibleVar != null && this.invincibleVar.Value || (Object) this.healthManager != (Object) null && this.healthManager.IsInvincible))
      return;
    this.impactClipTable.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if ((Object) this.spriteFlash != (Object) null)
    {
      switch (extraDamageType)
      {
        case ExtraDamageTypes.Spore:
          this.spriteFlash.flashSporeQuick();
          break;
        case ExtraDamageTypes.Dung:
        case ExtraDamageTypes.Dung2:
          this.spriteFlash.flashDungQuick();
          break;
      }
    }
    this.ApplyExtraDamageToHealthManager(ExtraDamageable.GetDamageOfType(extraDamageType));
  }

  public static int GetDamageOfType(ExtraDamageTypes extraDamageTypes)
  {
    switch (extraDamageTypes)
    {
      case ExtraDamageTypes.Dung2:
        return 2;
      default:
        return 1;
    }
  }

  private void ApplyExtraDamageToHealthManager(int damageAmount)
  {
    if ((Object) this.healthManagerFsm != (Object) null && this.hpVar != null)
    {
      int num = this.hpVar.Value - damageAmount;
      this.hpVar.Value = num;
      if (num <= 0)
        FSMUtility.SendEventToGameObject(this.gameObject, "EXTRA KILL");
    }
    if (!((Object) this.healthManager != (Object) null))
      return;
    this.healthManager.ApplyExtraDamage(damageAmount);
  }
}
