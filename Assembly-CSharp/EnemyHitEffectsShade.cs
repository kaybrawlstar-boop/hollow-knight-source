// Decompiled with JetBrains decompiler
// Type: EnemyHitEffectsShade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyHitEffectsShade : MonoBehaviour, IHitEffectReciever
{
  public Vector3 effectOrigin;
  [Space]
  public AudioSource audioPlayerPrefab;
  public AudioEvent hollowShadeStartled;
  public AudioEvent heroDamage;
  [Space]
  public GameObject hitFlashBlack;
  public GameObject hitShade;
  public GameObject slashEffectGhostDark1;
  public GameObject slashEffectGhostDark2;
  public GameObject slashEffectShade;
  private tk2dSprite sprite;
  private bool didFireThisFrame;

  private void Awake() => this.sprite = this.GetComponent<tk2dSprite>();

  public void RecieveHitEffect(float attackDirection)
  {
    if (this.didFireThisFrame)
      return;
    FSMUtility.SendEventToGameObject(this.gameObject, "DAMAGE FLASH", true);
    this.hollowShadeStartled.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    this.heroDamage.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    this.sprite.color = Color.black;
    this.SendMessage("ColorReturnNeutral");
    this.hitFlashBlack.Spawn(this.transform.position + this.effectOrigin);
    GameObject gameObject1 = this.hitShade.Spawn(this.transform.position + this.effectOrigin);
    float minInclusive1 = 1f;
    float maxInclusive1 = 1f;
    float minInclusive2 = 0.0f;
    float maxInclusive2 = 360f;
    switch (DirectionUtils.GetCardinalDirection(attackDirection))
    {
      case 0:
        gameObject1.transform.eulerAngles = new Vector3(0.0f, 90f, 0.0f);
        minInclusive1 = 1f;
        maxInclusive1 = 1.75f;
        minInclusive2 = -30f;
        maxInclusive2 = 30f;
        FlingUtils.Config config1 = new FlingUtils.Config();
        config1.Prefab = this.slashEffectGhostDark1;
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
        config1.Prefab = this.slashEffectGhostDark2;
        config1.AmountMin = 2;
        config1.AmountMax = 3;
        config1.SpeedMin = 20f;
        config1.SpeedMax = 35f;
        config1.AngleMin = -40f;
        config1.AngleMax = 40f;
        config1.OriginVariationX = 0.0f;
        config1.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config1, this.transform, this.effectOrigin);
        break;
      case 1:
        gameObject1.transform.eulerAngles = new Vector3(-90f, 90f, 0.0f);
        minInclusive1 = 1f;
        maxInclusive1 = 1.75f;
        minInclusive2 = 60f;
        maxInclusive2 = 120f;
        FlingUtils.Config config2 = new FlingUtils.Config();
        config2.Prefab = this.slashEffectGhostDark1;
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
        config2.Prefab = this.slashEffectGhostDark2;
        config2.AmountMin = 2;
        config2.AmountMax = 3;
        config2.SpeedMin = 20f;
        config2.SpeedMax = 35f;
        config2.AngleMin = 50f;
        config2.AngleMax = 130f;
        config2.OriginVariationX = 0.0f;
        config2.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config2, this.transform, this.effectOrigin);
        break;
      case 2:
        gameObject1.transform.eulerAngles = new Vector3(0.0f, -90f, 0.0f);
        minInclusive1 = -1f;
        maxInclusive1 = -1.75f;
        minInclusive2 = -30f;
        maxInclusive2 = 30f;
        FlingUtils.Config config3 = new FlingUtils.Config();
        config3.Prefab = this.slashEffectGhostDark1;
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
        config3.Prefab = this.slashEffectGhostDark2;
        config3.AmountMin = 2;
        config3.AmountMax = 3;
        config3.SpeedMin = 20f;
        config3.SpeedMax = 35f;
        config3.AngleMin = 140f;
        config3.AngleMax = 220f;
        config3.OriginVariationX = 0.0f;
        config3.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config3, this.transform, this.effectOrigin);
        break;
      case 3:
        gameObject1.transform.eulerAngles = new Vector3(-90f, 90f, 0.0f);
        minInclusive1 = 1f;
        maxInclusive1 = 1.75f;
        minInclusive2 = -60f;
        maxInclusive2 = -120f;
        FlingUtils.Config config4 = new FlingUtils.Config();
        config4.Prefab = this.slashEffectGhostDark1;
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
        config4.Prefab = this.slashEffectGhostDark2;
        config4.AmountMin = 2;
        config4.AmountMax = 3;
        config4.SpeedMin = 20f;
        config4.SpeedMax = 35f;
        config4.AngleMin = 230f;
        config4.AngleMax = 310f;
        config4.OriginVariationX = 0.0f;
        config4.OriginVariationY = 0.0f;
        FlingUtils.SpawnAndFling(config4, this.transform, this.effectOrigin);
        break;
    }
    for (int index = 0; index < 3; ++index)
    {
      GameObject gameObject2 = this.slashEffectShade.Spawn(this.transform.position + this.effectOrigin);
      gameObject2.transform.SetScaleX(Random.Range(minInclusive1, maxInclusive1));
      gameObject2.transform.SetRotation2D(Random.Range(minInclusive2, maxInclusive2));
    }
    this.didFireThisFrame = true;
  }

  protected void Update() => this.didFireThisFrame = false;
}
