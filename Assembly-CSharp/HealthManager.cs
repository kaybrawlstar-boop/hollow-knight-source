// Decompiled with JetBrains decompiler
// Type: HealthManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using Modding;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class HealthManager : MonoBehaviour, IHitResponder
{
  private BoxCollider2D boxCollider;
  private Recoil recoil;
  private IHitEffectReciever hitEffectReceiver;
  private EnemyDeathEffects enemyDeathEffects;
  private tk2dSpriteAnimator animator;
  private tk2dSprite sprite;
  private DamageHero damageHero;
  [Header("Assets")]
  [SerializeField]
  private AudioSource audioPlayerPrefab;
  [SerializeField]
  private AudioEvent regularInvincibleAudio;
  [SerializeField]
  private GameObject blockHitPrefab;
  [SerializeField]
  private GameObject strikeNailPrefab;
  [SerializeField]
  private GameObject slashImpactPrefab;
  [SerializeField]
  private GameObject fireballHitPrefab;
  [SerializeField]
  private GameObject sharpShadowImpactPrefab;
  [SerializeField]
  private GameObject corpseSplatPrefab;
  [SerializeField]
  private AudioEvent enemyDeathSwordAudio;
  [SerializeField]
  private AudioEvent enemyDamageAudio;
  [SerializeField]
  private GameObject smallGeoPrefab;
  [SerializeField]
  private GameObject mediumGeoPrefab;
  [SerializeField]
  private GameObject largeGeoPrefab;
  [Header("Body")]
  [SerializeField]
  public int hp;
  [SerializeField]
  private int enemyType;
  [SerializeField]
  private Vector3 effectOrigin;
  [SerializeField]
  private bool ignoreKillAll;
  [SerializeField]
  [Space]
  [UnityEngine.Tooltip("HP is scaled if in a GG boss scene (These are absolute values, not a multiplier. Leave 0 for no scaling).")]
  private HealthManager.HPScaleGG hpScale;
  [Header("Scene")]
  [SerializeField]
  private GameObject battleScene;
  [SerializeField]
  private GameObject sendHitTo;
  [SerializeField]
  private GameObject sendKilledToObject;
  [SerializeField]
  private string sendKilledToName;
  [Header("Geo")]
  [SerializeField]
  private int smallGeoDrops;
  [SerializeField]
  private int mediumGeoDrops;
  [SerializeField]
  private int largeGeoDrops;
  [SerializeField]
  private bool megaFlingGeo;
  [Header("Hit")]
  [SerializeField]
  private bool hasAlternateHitAnimation;
  [SerializeField]
  private string alternateHitAnimation;
  [Header("Invincible")]
  [SerializeField]
  private bool invincible;
  [SerializeField]
  private int invincibleFromDirection;
  [SerializeField]
  private bool preventInvincibleEffect;
  [SerializeField]
  private bool hasAlternateInvincibleSound;
  [SerializeField]
  private AudioClip alternateInvincibleSound;
  [Header("Death")]
  [SerializeField]
  private AudioMixerSnapshot deathAudioSnapshot;
  [SerializeField]
  public bool hasSpecialDeath;
  [SerializeField]
  public bool deathReset;
  [SerializeField]
  public bool damageOverride;
  [SerializeField]
  private bool ignoreAcid;
  [Space]
  [SerializeField]
  private bool showGodfinderIcon;
  [SerializeField]
  private float showGodFinderDelay = 7f;
  [SerializeField]
  private BossScene unlockBossScene;
  [Header("Deprecated/Unusued Variables")]
  [SerializeField]
  private bool ignoreHazards;
  [SerializeField]
  private bool ignoreWater;
  [SerializeField]
  private float invulnerableTime;
  [SerializeField]
  private bool semiPersistent;
  public bool isDead;
  private GameObject sendKilledTo;
  private float evasionByHitRemaining;
  private int directionOfLastAttack;
  private PlayMakerFSM stunControlFSM;
  private bool notifiedBattleScene;
  private const string CheckPersistenceKey = "CheckPersistence";

  public event HealthManager.DeathEvent OnDeath;

  public bool IsInvincible
  {
    get => this.invincible;
    set => this.invincible = value;
  }

  public int InvincibleFromDirection
  {
    get => this.invincibleFromDirection;
    set => this.invincibleFromDirection = value;
  }

  protected void Awake()
  {
    this.boxCollider = this.GetComponent<BoxCollider2D>();
    this.recoil = this.GetComponent<Recoil>();
    this.hitEffectReceiver = this.GetComponent<IHitEffectReciever>();
    this.enemyDeathEffects = this.GetComponent<EnemyDeathEffects>();
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    this.sprite = this.GetComponent<tk2dSprite>();
    this.damageHero = this.GetComponent<DamageHero>();
    foreach (PlayMakerFSM component in this.gameObject.GetComponents<PlayMakerFSM>())
    {
      if (component.FsmName == "Stun Control" || component.FsmName == "Stun")
      {
        this.stunControlFSM = component;
        break;
      }
    }
    PersistentBoolItem component1 = this.GetComponent<PersistentBoolItem>();
    if (!((UnityEngine.Object) component1 != (UnityEngine.Object) null))
      return;
    component1.OnGetSaveState += (PersistentBoolItem.BoolRefEvent) ((ref bool val) =>
    {
      if (!(GameManager.instance.GetCurrentMapZone() != "COLOSSEUM"))
        return;
      val = this.isDead;
    });
    component1.OnSetSaveState += (PersistentBoolItem.BoolEvent) (val =>
    {
      if (!(GameManager.instance.GetCurrentMapZone() != "COLOSSEUM") || !val)
        return;
      this.isDead = true;
      this.gameObject.SetActive(false);
    });
  }

  protected void OnEnable() => this.StartCoroutine("CheckPersistence");

  protected void Start()
  {
    this.evasionByHitRemaining = -1f;
    if (!string.IsNullOrEmpty(this.sendKilledToName))
    {
      this.sendKilledTo = GameObject.Find(this.sendKilledToName);
      if ((UnityEngine.Object) this.sendKilledTo == (UnityEngine.Object) null)
        Debug.LogErrorFormat((UnityEngine.Object) this, "Failed to find GameObject '{0}' to send KILLED to.", (object) this.sendKilledToName);
    }
    else if ((UnityEngine.Object) this.sendKilledToObject != (UnityEngine.Object) null)
      this.sendKilledTo = this.sendKilledToObject;
    int hp = this.hp;
    this.hp = this.hpScale.GetScaledHP(this.hp);
    BossSceneController.ReportHealth(this, hp, this.hp);
  }

  protected IEnumerator CheckPersistence()
  {
    yield return (object) null;
    this.isDead = ModHooks.OnEnableEnemy(this.gameObject, this.isDead);
    if (this.isDead)
      this.gameObject.SetActive(false);
  }

  protected void Update() => this.evasionByHitRemaining -= Time.deltaTime;

  public void Hit(HitInstance hitInstance)
  {
    if (this.isDead || (double) this.evasionByHitRemaining > 0.0 || hitInstance.DamageDealt <= 0)
      return;
    FSMUtility.SendEventToGameObject(hitInstance.Source, "DEALT DAMAGE");
    if (this.IsBlockingByDirection(DirectionUtils.GetCardinalDirection(hitInstance.GetActualDirection(this.transform)), hitInstance.AttackType))
      this.Invincible(hitInstance);
    else
      this.TakeDamage(hitInstance);
  }

  private void Invincible(HitInstance hitInstance)
  {
    int cardinalDirection = DirectionUtils.GetCardinalDirection(hitInstance.GetActualDirection(this.transform));
    this.directionOfLastAttack = cardinalDirection;
    FSMUtility.SendEventToGameObject(this.gameObject, "BLOCKED HIT");
    FSMUtility.SendEventToGameObject(hitInstance.Source, "HIT LANDED");
    if (!((UnityEngine.Object) this.GetComponent<DontClinkGates>() != (UnityEngine.Object) null))
    {
      FSMUtility.SendEventToGameObject(this.gameObject, "HIT");
      if (!this.preventInvincibleEffect)
      {
        if (hitInstance.AttackType == AttackTypes.Nail)
        {
          switch (cardinalDirection)
          {
            case 0:
              HeroController.instance.RecoilLeft();
              break;
            case 2:
              HeroController.instance.RecoilRight();
              break;
          }
        }
        GameManager.instance.FreezeMoment(1);
        GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
        Vector2 vector2;
        Vector3 vector3;
        if ((UnityEngine.Object) this.boxCollider != (UnityEngine.Object) null)
        {
          switch (cardinalDirection)
          {
            case 0:
              vector2 = new Vector2((float) ((double) this.transform.GetPositionX() + (double) this.boxCollider.offset.x - (double) this.boxCollider.size.x * 0.5), hitInstance.Source.transform.GetPositionY());
              vector3 = new Vector3(0.0f, 0.0f, 0.0f);
              FSMUtility.SendEventToGameObject(this.gameObject, "BLOCKED HIT R");
              break;
            case 1:
              vector2 = new Vector2(hitInstance.Source.transform.GetPositionX(), Mathf.Max(hitInstance.Source.transform.GetPositionY(), (float) ((double) this.transform.GetPositionY() + (double) this.boxCollider.offset.y - (double) this.boxCollider.size.y * 0.5)));
              vector3 = new Vector3(0.0f, 0.0f, 90f);
              FSMUtility.SendEventToGameObject(this.gameObject, "BLOCKED HIT U");
              break;
            case 2:
              vector2 = new Vector2((float) ((double) this.transform.GetPositionX() + (double) this.boxCollider.offset.x + (double) this.boxCollider.size.x * 0.5), hitInstance.Source.transform.GetPositionY());
              vector3 = new Vector3(0.0f, 0.0f, 180f);
              FSMUtility.SendEventToGameObject(this.gameObject, "BLOCKED HIT L");
              break;
            case 3:
              vector2 = new Vector2(hitInstance.Source.transform.GetPositionX(), Mathf.Min(hitInstance.Source.transform.GetPositionY(), (float) ((double) this.transform.GetPositionY() + (double) this.boxCollider.offset.y + (double) this.boxCollider.size.y * 0.5)));
              vector3 = new Vector3(0.0f, 0.0f, 270f);
              FSMUtility.SendEventToGameObject(this.gameObject, "BLOCKED DOWN");
              break;
            default:
              vector2 = (Vector2) this.transform.position;
              vector3 = new Vector3(0.0f, 0.0f, 0.0f);
              break;
          }
        }
        else
        {
          vector2 = (Vector2) this.transform.position;
          vector3 = new Vector3(0.0f, 0.0f, 0.0f);
        }
        GameObject gameObject = this.blockHitPrefab.Spawn();
        gameObject.transform.position = (Vector3) vector2;
        gameObject.transform.eulerAngles = vector3;
        if (this.hasAlternateInvincibleSound)
        {
          AudioSource component = this.GetComponent<AudioSource>();
          if ((UnityEngine.Object) this.alternateInvincibleSound != (UnityEngine.Object) null && (UnityEngine.Object) component != (UnityEngine.Object) null)
            component.PlayOneShot(this.alternateInvincibleSound);
        }
        else
          this.regularInvincibleAudio.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
      }
    }
    this.evasionByHitRemaining = 0.15f;
  }

  private void TakeDamage(HitInstance hitInstance)
  {
    if (hitInstance.AttackType == AttackTypes.Acid && this.ignoreAcid)
      return;
    if (CheatManager.IsInstaKillEnabled)
      hitInstance.DamageDealt = 9999;
    int cardinalDirection = DirectionUtils.GetCardinalDirection(hitInstance.GetActualDirection(this.transform));
    this.directionOfLastAttack = cardinalDirection;
    FSMUtility.SendEventToGameObject(this.gameObject, "HIT");
    FSMUtility.SendEventToGameObject(hitInstance.Source, "HIT LANDED");
    FSMUtility.SendEventToGameObject(this.gameObject, "TOOK DAMAGE");
    if ((UnityEngine.Object) this.sendHitTo != (UnityEngine.Object) null)
      FSMUtility.SendEventToGameObject(this.sendHitTo, "HIT");
    if ((UnityEngine.Object) this.recoil != (UnityEngine.Object) null)
      this.recoil.RecoilByDirection(cardinalDirection, hitInstance.MagnitudeMultiplier);
    switch (hitInstance.AttackType)
    {
      case AttackTypes.Nail:
      case AttackTypes.NailBeam:
        if (hitInstance.AttackType == AttackTypes.Nail && this.enemyType != 3 && this.enemyType != 6)
          HeroController.instance.SoulGain();
        Vector3 position = (hitInstance.Source.transform.position + this.transform.position) * 0.5f + this.effectOrigin;
        this.strikeNailPrefab.Spawn(position, Quaternion.identity);
        GameObject gameObject = this.slashImpactPrefab.Spawn(position, Quaternion.identity);
        switch (cardinalDirection)
        {
          case 0:
            gameObject.transform.SetRotation2D((float) UnityEngine.Random.Range(340, 380));
            gameObject.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
            break;
          case 1:
            gameObject.transform.SetRotation2D((float) UnityEngine.Random.Range(70, 110));
            gameObject.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
            break;
          case 2:
            gameObject.transform.SetRotation2D((float) UnityEngine.Random.Range(340, 380));
            gameObject.transform.localScale = new Vector3(-1.5f, 1.5f, 1f);
            break;
          case 3:
            gameObject.transform.SetRotation2D((float) UnityEngine.Random.Range(250, 290));
            gameObject.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
            break;
        }
        break;
      case AttackTypes.Generic:
        this.strikeNailPrefab.Spawn(this.transform.position + this.effectOrigin, Quaternion.identity).transform.SetPositionZ(0.0031f);
        break;
      case AttackTypes.Spell:
        this.fireballHitPrefab.Spawn(this.transform.position + this.effectOrigin, Quaternion.identity).transform.SetPositionZ(0.0031f);
        break;
      case AttackTypes.SharpShadow:
        this.sharpShadowImpactPrefab.Spawn(this.transform.position + this.effectOrigin, Quaternion.identity);
        break;
    }
    if (this.hitEffectReceiver != null && hitInstance.AttackType != AttackTypes.RuinsWater)
      this.hitEffectReceiver.RecieveHitEffect(hitInstance.GetActualDirection(this.transform));
    int num = Mathf.RoundToInt((float) hitInstance.DamageDealt * hitInstance.Multiplier);
    if (this.damageOverride)
      num = 1;
    this.hp = Mathf.Max(this.hp - num, -50);
    if (this.hp > 0)
    {
      this.NonFatalHit(hitInstance.IgnoreInvulnerable);
      if (!(bool) (UnityEngine.Object) this.stunControlFSM)
        return;
      this.stunControlFSM.SendEvent("STUN DAMAGE");
    }
    else
      this.Die(new float?(hitInstance.GetActualDirection(this.transform)), hitInstance.AttackType, hitInstance.IgnoreInvulnerable);
  }

  private void NonFatalHit(bool ignoreEvasion)
  {
    if (ignoreEvasion)
      return;
    if (this.hasAlternateHitAnimation)
    {
      if (!((UnityEngine.Object) this.animator != (UnityEngine.Object) null))
        return;
      this.animator.Play(this.alternateHitAnimation);
    }
    else
      this.evasionByHitRemaining = 0.2f;
  }

  public void ApplyExtraDamage(int damageAmount)
  {
    FSMUtility.SendEventToGameObject(this.gameObject, "EXTRA DAMAGED");
    this.hp = Mathf.Max(this.hp - damageAmount, 0);
    if (this.hp > 0)
      return;
    this.Die(new float?(), AttackTypes.Generic, true);
  }

  public void Die(float? attackDirection, AttackTypes attackType, bool ignoreEvasion)
  {
    if (this.isDead)
      return;
    if ((bool) (UnityEngine.Object) this.sprite)
      this.sprite.color = Color.white;
    FSMUtility.SendEventToGameObject(this.gameObject, "ZERO HP");
    if (this.showGodfinderIcon)
      GodfinderIcon.ShowIcon(this.showGodFinderDelay, this.unlockBossScene);
    if ((bool) (UnityEngine.Object) this.unlockBossScene && !GameManager.instance.playerData.GetVariable<List<string>>("unlockedBossScenes").Contains(this.unlockBossScene.name))
      GameManager.instance.playerData.GetVariable<List<string>>("unlockedBossScenes").Add(this.unlockBossScene.name);
    if (this.hasSpecialDeath)
    {
      this.NonFatalHit(ignoreEvasion);
    }
    else
    {
      this.isDead = true;
      if ((UnityEngine.Object) this.damageHero != (UnityEngine.Object) null)
        this.damageHero.damageDealt = 0;
      if ((UnityEngine.Object) this.battleScene != (UnityEngine.Object) null && !this.notifiedBattleScene)
      {
        PlayMakerFSM playMakerFsm = FSMUtility.LocateFSM(this.battleScene, "Battle Control");
        if ((UnityEngine.Object) playMakerFsm != (UnityEngine.Object) null)
        {
          FsmInt fsmInt = playMakerFsm.FsmVariables.GetFsmInt("Battle Enemies");
          if (fsmInt != null)
          {
            --fsmInt.Value;
            this.notifiedBattleScene = true;
          }
        }
      }
      if ((UnityEngine.Object) this.deathAudioSnapshot != (UnityEngine.Object) null)
        this.deathAudioSnapshot.TransitionTo(6f);
      if ((UnityEngine.Object) this.sendKilledTo != (UnityEngine.Object) null)
        FSMUtility.SendEventToGameObject(this.sendKilledTo, "KILLED");
      switch (attackType)
      {
        case AttackTypes.Splatter:
          GameCameras.instance.cameraShakeFSM.SendEvent("AverageShake");
          Debug.LogWarningFormat((UnityEngine.Object) this, "Instantiate!");
          UnityEngine.Object.Instantiate<GameObject>(this.corpseSplatPrefab, this.transform.position + this.effectOrigin, Quaternion.identity);
          if ((bool) (UnityEngine.Object) this.enemyDeathEffects)
            this.enemyDeathEffects.EmitSound();
          UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
          break;
        case AttackTypes.RuinsWater:
          if ((UnityEngine.Object) this.enemyDeathEffects != (UnityEngine.Object) null)
          {
            if (attackType == AttackTypes.RuinsWater || attackType == AttackTypes.Acid || attackType == AttackTypes.Generic)
              this.enemyDeathEffects.doKillFreeze = false;
            this.enemyDeathEffects.RecieveDeathEvent(attackDirection, this.deathReset, attackType == AttackTypes.Spell, attackType == AttackTypes.RuinsWater || attackType == AttackTypes.Acid);
          }
          this.SendDeathEvent();
          break;
        default:
          float num1 = this.megaFlingGeo ? 65f : 80f;
          float num2 = this.megaFlingGeo ? 115f : 100f;
          float num3 = this.megaFlingGeo ? 30f : 15f;
          float num4 = this.megaFlingGeo ? 45f : 30f;
          int smallGeoDrops = this.smallGeoDrops;
          int mediumGeoDrops = this.mediumGeoDrops;
          int largeGeoDrops = this.largeGeoDrops;
          bool flag = false;
          if (GameManager.instance.playerData.GetBool("equippedCharm_24") && !GameManager.instance.playerData.GetBool("brokenCharm_24"))
          {
            smallGeoDrops += Mathf.CeilToInt((float) smallGeoDrops * 0.2f);
            mediumGeoDrops += Mathf.CeilToInt((float) mediumGeoDrops * 0.2f);
            largeGeoDrops += Mathf.CeilToInt((float) largeGeoDrops * 0.2f);
            flag = true;
          }
          FlingUtils.Config config = new FlingUtils.Config();
          config.Prefab = this.smallGeoPrefab;
          config.AmountMin = smallGeoDrops;
          config.AmountMax = smallGeoDrops;
          config.SpeedMin = num3;
          config.SpeedMax = num4;
          config.AngleMin = num1;
          config.AngleMax = num2;
          GameObject[] gameObjects1 = FlingUtils.SpawnAndFling(config, this.transform, this.effectOrigin);
          if (flag)
            this.SetGeoFlashing(gameObjects1, this.smallGeoDrops);
          config = new FlingUtils.Config();
          config.Prefab = this.mediumGeoPrefab;
          config.AmountMin = mediumGeoDrops;
          config.AmountMax = mediumGeoDrops;
          config.SpeedMin = num3;
          config.SpeedMax = num4;
          config.AngleMin = num1;
          config.AngleMax = num2;
          GameObject[] gameObjects2 = FlingUtils.SpawnAndFling(config, this.transform, this.effectOrigin);
          if (flag)
            this.SetGeoFlashing(gameObjects2, this.mediumGeoDrops);
          config = new FlingUtils.Config();
          config.Prefab = this.largeGeoPrefab;
          config.AmountMin = largeGeoDrops;
          config.AmountMax = largeGeoDrops;
          config.SpeedMin = num3;
          config.SpeedMax = num4;
          config.AngleMin = num1;
          config.AngleMax = num2;
          GameObject[] gameObjects3 = FlingUtils.SpawnAndFling(config, this.transform, this.effectOrigin);
          if (flag)
          {
            this.SetGeoFlashing(gameObjects3, this.largeGeoDrops);
            goto case AttackTypes.RuinsWater;
          }
          goto case AttackTypes.RuinsWater;
      }
    }
  }

  public void SendDeathEvent()
  {
    if (this.OnDeath == null)
      return;
    this.OnDeath();
  }

  private void SetGeoFlashing(GameObject[] gameObjects, int originalAmount)
  {
    for (int index = gameObjects.Length - 1; index >= originalAmount; --index)
    {
      GeoControl component = gameObjects[index].GetComponent<GeoControl>();
      if ((bool) (UnityEngine.Object) component)
        component.SetFlashing();
    }
  }

  public bool IsBlockingByDirection(int cardinalDirection, AttackTypes attackType)
  {
    if ((attackType == AttackTypes.Spell || attackType == AttackTypes.SharpShadow) && this.gameObject.CompareTag("Spell Vulnerable") || !this.invincible)
      return false;
    if (this.invincibleFromDirection == 0)
      return true;
    switch (cardinalDirection)
    {
      case 0:
        switch (this.invincibleFromDirection)
        {
          case 1:
          case 5:
          case 8:
          case 10:
            return true;
          default:
            return false;
        }
      case 1:
        switch (this.invincibleFromDirection)
        {
          case 2:
          case 5:
          case 6:
          case 7:
          case 8:
          case 9:
            return true;
          default:
            return false;
        }
      case 2:
        switch (this.invincibleFromDirection)
        {
          case 3:
          case 6:
          case 9:
          case 11:
            return true;
          default:
            return false;
        }
      case 3:
        switch (this.invincibleFromDirection)
        {
          case 4:
          case 7:
          case 8:
          case 9:
          case 10:
          case 11:
            return true;
          default:
            return false;
        }
      default:
        return false;
    }
  }

  public void SetBattleScene(GameObject newBattleScene) => this.battleScene = newBattleScene;

  public int GetAttackDirection() => this.directionOfLastAttack;

  public void SetPreventInvincibleEffect(bool set) => this.preventInvincibleEffect = set;

  public void SetGeoSmall(int amount) => this.smallGeoDrops = amount;

  public void SetGeoMedium(int amount) => this.mediumGeoDrops = amount;

  public void SetGeoLarge(int amount) => this.largeGeoDrops = amount;

  public bool GetIsDead() => this.isDead;

  public void SetIsDead(bool set) => this.isDead = set;

  public void SetDamageOverride(bool set) => this.damageOverride = set;

  public void SetSendKilledToObject(GameObject killedObject)
  {
    if (!((UnityEngine.Object) killedObject != (UnityEngine.Object) null))
      return;
    this.sendKilledToObject = killedObject;
  }

  public bool CheckInvincible() => this.invincible;

  [Serializable]
  private struct HPScaleGG
  {
    public int level1;
    public int level2;
    public int level3;

    public int GetScaledHP(int originalHP)
    {
      if (BossSceneController.IsBossScene)
      {
        switch (BossSceneController.Instance.BossLevel)
        {
          case 0:
            return this.level1 <= 0 ? originalHP : this.level1;
          case 1:
            return this.level2 <= 0 ? originalHP : this.level2;
          case 2:
            return this.level3 <= 0 ? originalHP : this.level3;
        }
      }
      return originalHP;
    }
  }

  public delegate void DeathEvent();
}
