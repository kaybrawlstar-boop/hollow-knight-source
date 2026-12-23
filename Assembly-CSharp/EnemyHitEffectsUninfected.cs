// Decompiled with JetBrains decompiler
// Type: EnemyHitEffectsUninfected
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyHitEffectsUninfected : MonoBehaviour, IHitEffectReciever
{
  public Vector3 effectOrigin;
  [Space]
  public AudioSource audioPlayerPrefab;
  public AudioEvent enemyDamage;
  [Space]
  public GameObject uninfectedHitPt;
  public GameObject slashEffectGhost1;
  public GameObject slashEffectGhost2;
  private SpriteFlash spriteFlash;
  [Tooltip("Disable if there are no listeners for this event, to save the expensive recursive send event.")]
  public bool sendDamageFlashEvent = true;
  private bool didFireThisFrame;

  protected void Awake() => this.spriteFlash = this.GetComponent<SpriteFlash>();

  public void RecieveHitEffect(float attackDirection)
  {
    if (this.didFireThisFrame)
      return;
    if (this.sendDamageFlashEvent)
      FSMUtility.SendEventToGameObject(this.gameObject, "DAMAGE FLASH", true);
    this.enemyDamage.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if ((bool) (Object) this.spriteFlash)
      this.spriteFlash.flashFocusHeal();
    GameObject gameObject = this.uninfectedHitPt.Spawn(this.transform.position + this.effectOrigin);
    switch (DirectionUtils.GetCardinalDirection(attackDirection))
    {
      case 0:
        if ((bool) (Object) gameObject)
          gameObject.transform.SetRotation2D(-45f);
        FlingUtils.Config config1 = new FlingUtils.Config();
        config1.Prefab = this.slashEffectGhost1;
        config1.AmountMin = 2;
        config1.AmountMax = 3;
        config1.SpeedMin = 20f;
        config1.SpeedMax = 35f;
        config1.AngleMin = -40f;
        config1.AngleMax = 40f;
        config1.OriginVariationX = 0.0f;
        config1.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config1, this.transform, this.effectOrigin);
        config1 = new FlingUtils.Config();
        config1.Prefab = this.slashEffectGhost2;
        config1.AmountMin = 2;
        config1.AmountMax = 3;
        config1.SpeedMin = 10f;
        config1.SpeedMax = 35f;
        config1.AngleMin = -40f;
        config1.AngleMax = 40f;
        config1.OriginVariationX = 0.0f;
        config1.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config1, this.transform, this.effectOrigin);
        break;
      case 1:
        if ((bool) (Object) gameObject)
          gameObject.transform.SetRotation2D(45f);
        FlingUtils.Config config2 = new FlingUtils.Config();
        config2.Prefab = this.slashEffectGhost1;
        config2.AmountMin = 2;
        config2.AmountMax = 3;
        config2.SpeedMin = 20f;
        config2.SpeedMax = 35f;
        config2.AngleMin = 50f;
        config2.AngleMax = 130f;
        config2.OriginVariationX = 0.0f;
        config2.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config2, this.transform, this.effectOrigin);
        config2 = new FlingUtils.Config();
        config2.Prefab = this.slashEffectGhost2;
        config2.AmountMin = 2;
        config2.AmountMax = 3;
        config2.SpeedMin = 10f;
        config2.SpeedMax = 35f;
        config2.AngleMin = 50f;
        config2.AngleMax = 130f;
        config2.OriginVariationX = 0.0f;
        config2.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config2, this.transform, this.effectOrigin);
        break;
      case 2:
        if ((bool) (Object) gameObject)
          gameObject.transform.SetRotation2D(-225f);
        FlingUtils.Config config3 = new FlingUtils.Config();
        config3.Prefab = this.slashEffectGhost1;
        config3.AmountMin = 2;
        config3.AmountMax = 3;
        config3.SpeedMin = 20f;
        config3.SpeedMax = 35f;
        config3.AngleMin = 140f;
        config3.AngleMax = 220f;
        config3.OriginVariationX = 0.0f;
        config3.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config3, this.transform, this.effectOrigin);
        config3 = new FlingUtils.Config();
        config3.Prefab = this.slashEffectGhost2;
        config3.AmountMin = 2;
        config3.AmountMax = 3;
        config3.SpeedMin = 10f;
        config3.SpeedMax = 35f;
        config3.AngleMin = 140f;
        config3.AngleMax = 220f;
        config3.OriginVariationX = 0.0f;
        config3.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config3, this.transform, this.effectOrigin);
        break;
      case 3:
        if ((bool) (Object) gameObject)
          gameObject.transform.SetRotation2D(225f);
        FlingUtils.Config config4 = new FlingUtils.Config();
        config4.Prefab = this.slashEffectGhost1;
        config4.AmountMin = 2;
        config4.AmountMax = 3;
        config4.SpeedMin = 20f;
        config4.SpeedMax = 35f;
        config4.AngleMin = 230f;
        config4.AngleMax = 310f;
        config4.OriginVariationX = 0.0f;
        config4.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config4, this.transform, this.effectOrigin);
        config4 = new FlingUtils.Config();
        config4.Prefab = this.slashEffectGhost2;
        config4.AmountMin = 2;
        config4.AmountMax = 3;
        config4.SpeedMin = 10f;
        config4.SpeedMax = 35f;
        config4.AngleMin = 230f;
        config4.AngleMax = 310f;
        config4.OriginVariationX = 0.0f;
        config4.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config4, this.transform, this.effectOrigin);
        break;
    }
    this.didFireThisFrame = true;
  }

  protected void Update() => this.didFireThisFrame = false;
}
