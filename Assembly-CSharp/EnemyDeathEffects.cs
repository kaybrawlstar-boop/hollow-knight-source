// Decompiled with JetBrains decompiler
// Type: EnemyDeathEffects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using Modding;
using System;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class EnemyDeathEffects : MonoBehaviour
{
  [SerializeField]
  private GameObject corpsePrefab;
  [SerializeField]
  private bool corpseFacesRight;
  [SerializeField]
  private float corpseFlingSpeed;
  [SerializeField]
  public Vector3 corpseSpawnPoint;
  [SerializeField]
  private string deathBroadcastEvent;
  [SerializeField]
  public Vector3 effectOrigin;
  [SerializeField]
  private bool lowCorpseArc;
  [SerializeField]
  private string playerDataName;
  [SerializeField]
  private bool recycle;
  [SerializeField]
  private bool rotateCorpse;
  [SerializeField]
  private AudioMixerSnapshot audioSnapshotOnDeath;
  [SerializeField]
  private GameObject journalUpdateMessagePrefab;
  private static GameObject journalUpdateMessageSpawned;
  [SerializeField]
  private EnemyDeathTypes enemyDeathType;
  [SerializeField]
  protected AudioSource audioPlayerPrefab;
  [SerializeField]
  protected AudioEvent enemyDeathSwordAudio;
  [SerializeField]
  protected AudioEvent enemyDamageAudio;
  [SerializeField]
  protected AudioClip enemyDeathSwordClip;
  [SerializeField]
  protected AudioClip enemyDamageClip;
  [SerializeField]
  protected GameObject deathWaveInfectedPrefab;
  [SerializeField]
  protected GameObject deathWaveInfectedSmallPrefab;
  [SerializeField]
  protected GameObject spatterOrangePrefab;
  [SerializeField]
  protected GameObject deathPuffMedPrefab;
  [SerializeField]
  protected GameObject deathPuffLargePrefab;
  [SerializeField]
  protected GameObject dreamEssenceCorpseGetPrefab;
  protected GameObject corpse;
  private bool didFire;
  [HideInInspector]
  public bool doKillFreeze = true;

  protected void Start() => this.PreInstantiate();

  public void PreInstantiate()
  {
    if (!(bool) (UnityEngine.Object) this.corpse && (bool) (UnityEngine.Object) this.corpsePrefab)
    {
      this.corpse = UnityEngine.Object.Instantiate<GameObject>(this.corpsePrefab, this.transform.position + this.corpseSpawnPoint, Quaternion.identity, this.transform);
      foreach (tk2dBaseSprite componentsInChild in this.corpse.GetComponentsInChildren<tk2dSprite>(true))
        componentsInChild.ForceBuild();
      this.corpse.SetActive(false);
    }
    if (!(bool) (UnityEngine.Object) EnemyDeathEffects.journalUpdateMessageSpawned && (bool) (UnityEngine.Object) this.journalUpdateMessagePrefab)
    {
      EnemyDeathEffects.journalUpdateMessageSpawned = UnityEngine.Object.Instantiate<GameObject>(this.journalUpdateMessagePrefab);
      EnemyDeathEffects.journalUpdateMessageSpawned.SetActive(false);
    }
    PersonalObjectPool component = this.GetComponent<PersonalObjectPool>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.CreateStartupPools();
  }

  public void RecieveDeathEvent(
    float? attackDirection,
    bool resetDeathEvent = false,
    bool spellBurn = false,
    bool isWatery = false)
  {
    ModHooks.OnRecieveDeathEvent(this, this.didFire, ref attackDirection, ref resetDeathEvent, ref spellBurn, ref isWatery);
    this.orig_RecieveDeathEvent(attackDirection, resetDeathEvent, spellBurn, isWatery);
  }

  private void RecordKillForJournal()
  {
    ModHooks.OnRecordKillForJournal(this, this.playerDataName, "killed" + this.playerDataName, "kills" + this.playerDataName, "newData" + this.playerDataName);
    this.orig_RecordKillForJournal();
  }

  private void EmitCorpse(float? attackDirection, bool isWatery, bool spellBurn = false)
  {
    if ((UnityEngine.Object) this.corpse == (UnityEngine.Object) null)
      return;
    this.corpse.transform.SetParent((Transform) null);
    this.corpse.transform.SetPositionZ(UnityEngine.Random.Range(0.008f, 0.009f));
    this.corpse.SetActive(true);
    PlayMakerFSM playMakerFsm = FSMUtility.LocateFSM(this.corpse, "corpse");
    if ((UnityEngine.Object) playMakerFsm != (UnityEngine.Object) null)
    {
      FsmBool fsmBool = playMakerFsm.FsmVariables.GetFsmBool(nameof (spellBurn));
      if (fsmBool != null)
        fsmBool.Value = false;
    }
    Corpse component1 = this.corpse.GetComponent<Corpse>();
    if ((bool) (UnityEngine.Object) component1)
      component1.Setup(isWatery, spellBurn);
    if (isWatery)
      return;
    this.corpse.transform.SetRotation2D(this.rotateCorpse ? this.transform.GetRotation2D() : 0.0f);
    if ((double) Mathf.Abs(this.transform.eulerAngles.z) >= 45.0)
    {
      Collider2D component2 = this.GetComponent<Collider2D>();
      Collider2D component3 = this.corpse.GetComponent<Collider2D>();
      if (!this.rotateCorpse && (bool) (UnityEngine.Object) component2 && (bool) (UnityEngine.Object) component3)
        this.corpse.transform.position += (component2.bounds.center - component3.bounds.center) with
        {
          z = 0.0f
        };
    }
    float num1 = 1f;
    if (!attackDirection.HasValue)
      num1 = 0.0f;
    int cardinalDirection = DirectionUtils.GetCardinalDirection(attackDirection.GetValueOrDefault());
    Rigidbody2D component4 = this.corpse.GetComponent<Rigidbody2D>();
    if (!((UnityEngine.Object) component4 != (UnityEngine.Object) null) || component4.isKinematic)
      return;
    float corpseFlingSpeed = this.corpseFlingSpeed;
    float num2;
    switch (cardinalDirection)
    {
      case 0:
        num2 = this.lowCorpseArc ? 10f : 60f;
        this.corpse.transform.SetScaleX(this.corpse.transform.localScale.x * (this.corpseFacesRight ? -1f : 1f) * Mathf.Sign(this.transform.localScale.x));
        break;
      case 1:
        num2 = UnityEngine.Random.Range(75f, 105f);
        corpseFlingSpeed *= 1.3f;
        break;
      case 2:
        num2 = this.lowCorpseArc ? 170f : 120f;
        this.corpse.transform.SetScaleX(this.corpse.transform.localScale.x * (this.corpseFacesRight ? 1f : -1f) * Mathf.Sign(this.transform.localScale.x));
        break;
      case 3:
        num2 = 270f;
        break;
      default:
        num2 = 90f;
        break;
    }
    component4.velocity = new Vector2(Mathf.Cos(num2 * ((float) Math.PI / 180f)), Mathf.Sin(num2 * ((float) Math.PI / 180f))) * corpseFlingSpeed * num1;
  }

  protected virtual void EmitEffects()
  {
    switch (this.enemyDeathType)
    {
      case EnemyDeathTypes.Infected:
        this.EmitInfectedEffects();
        break;
      case EnemyDeathTypes.SmallInfected:
        this.EmitSmallInfectedEffects();
        break;
      case EnemyDeathTypes.LargeInfected:
        this.EmitLargeInfectedEffects();
        break;
      default:
        Debug.LogWarningFormat((UnityEngine.Object) this, "Enemy death type {0} not implemented!", (object) this.enemyDeathType);
        break;
    }
  }

  public void EmitSound()
  {
    this.enemyDeathSwordAudio.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    this.enemyDamageAudio.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
  }

  private void EmitInfectedEffects()
  {
    this.EmitSound();
    if ((UnityEngine.Object) this.corpse != (UnityEngine.Object) null)
    {
      SpriteFlash component = this.corpse.GetComponent<SpriteFlash>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        component.flashInfected();
    }
    GameObject gameObject = this.deathWaveInfectedPrefab.Spawn(this.transform.position + this.effectOrigin);
    gameObject.transform.SetScaleX(1.25f);
    gameObject.transform.SetScaleY(1.25f);
    GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 8, (short) 10, 15f, 20f);
    this.deathPuffMedPrefab.Spawn(this.transform.position + this.effectOrigin);
    this.ShakeCameraIfVisible("EnemyKillShake");
  }

  private void EmitSmallInfectedEffects()
  {
    new AudioEvent()
    {
      Clip = this.enemyDeathSwordClip,
      PitchMin = 1.2f,
      PitchMax = 1.4f,
      Volume = 1f
    }.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    new AudioEvent()
    {
      Clip = this.enemyDamageClip,
      PitchMin = 1.2f,
      PitchMax = 1.4f,
      Volume = 1f
    }.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if ((UnityEngine.Object) this.deathWaveInfectedSmallPrefab != (UnityEngine.Object) null)
    {
      GameObject gameObject = this.deathWaveInfectedSmallPrefab.Spawn(this.transform.position + this.effectOrigin);
      gameObject.transform.localScale = gameObject.transform.localScale with
      {
        x = 0.5f,
        y = 0.5f
      };
    }
    GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 8, (short) 10, 15f, 20f);
  }

  private void EmitLargeInfectedEffects()
  {
    new AudioEvent()
    {
      Clip = this.enemyDeathSwordClip,
      PitchMin = 0.75f,
      PitchMax = 0.75f,
      Volume = 1f
    }.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    new AudioEvent()
    {
      Clip = this.enemyDamageClip,
      PitchMin = 0.75f,
      PitchMax = 0.75f,
      Volume = 1f
    }.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if ((UnityEngine.Object) this.corpse != (UnityEngine.Object) null)
    {
      SpriteFlash component = this.corpse.GetComponent<SpriteFlash>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        component.flashInfected();
    }
    if (!((UnityEngine.Object) this.deathPuffLargePrefab == (UnityEngine.Object) null))
      this.deathPuffLargePrefab.Spawn(this.transform.position + this.effectOrigin);
    this.ShakeCameraIfVisible("AverageShake");
    if (!((UnityEngine.Object) this.deathWaveInfectedPrefab == (UnityEngine.Object) null))
    {
      GameObject gameObject = this.deathWaveInfectedPrefab.Spawn(this.transform.position + this.effectOrigin);
      gameObject.transform.SetScaleX(2f);
      gameObject.transform.SetScaleY(2f);
    }
    GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 75, (short) 80 /*0x50*/, 20f, 25f);
  }

  protected void ShakeCameraIfVisible(string eventName)
  {
    Renderer renderer = this.GetComponent<Renderer>();
    if ((UnityEngine.Object) renderer == (UnityEngine.Object) null)
      renderer = this.GetComponentInChildren<Renderer>();
    if (!((UnityEngine.Object) renderer != (UnityEngine.Object) null) || !renderer.isVisible)
      return;
    GameCameras.instance.cameraShakeFSM.SendEvent(eventName);
  }

  private void EmitEssence()
  {
    PlayerData playerData1 = GameManager.instance.playerData;
    if (!playerData1.GetBool("hasDreamNail"))
      return;
    bool flag1 = playerData1.GetBool("equippedCharm_30");
    bool flag2 = playerData1.GetInt("dreamOrbsSpent") > 0;
    if (UnityEngine.Random.Range(0, !(flag1 & flag2) ? (!flag1 || flag2 ? (playerData1.GetInt("dreamOrbsSpent") > 0 ? 60 : 300) : 200) : 40) != 0)
      return;
    this.dreamEssenceCorpseGetPrefab.Spawn(this.transform.position + this.effectOrigin);
    PlayerData playerData2 = playerData1;
    playerData2.SetIntSwappedArgs(playerData2.GetInt("dreamOrbs") + 1, "dreamOrbs");
    PlayerData playerData3 = playerData1;
    playerData3.SetIntSwappedArgs(playerData3.GetInt("dreamOrbsSpent") - 1, "dreamOrbsSpent");
    EventRegister.SendEvent("DREAM ORB COLLECT");
  }

  public void orig_RecieveDeathEvent(
    float? attackDirection,
    bool resetDeathEvent = false,
    bool spellBurn = false,
    bool isWatery = false)
  {
    if (this.didFire)
      return;
    this.didFire = true;
    this.RecordKillForJournal();
    if ((UnityEngine.Object) this.corpse != (UnityEngine.Object) null)
      this.EmitCorpse(attackDirection, isWatery, spellBurn);
    if (!isWatery)
      this.EmitEffects();
    if (this.doKillFreeze)
      GameManager.instance.FreezeMoment(1);
    if ((this.enemyDeathType == EnemyDeathTypes.Infected || this.enemyDeathType == EnemyDeathTypes.LargeInfected || this.enemyDeathType == EnemyDeathTypes.SmallInfected || this.enemyDeathType == EnemyDeathTypes.Uninfected) && !BossSceneController.IsBossScene)
      this.EmitEssence();
    if ((UnityEngine.Object) this.audioSnapshotOnDeath != (UnityEngine.Object) null)
      this.audioSnapshotOnDeath.TransitionTo(2f);
    if (!string.IsNullOrEmpty(this.deathBroadcastEvent))
      Debug.LogWarningFormat((UnityEngine.Object) this, "Death broadcast event '{0}' not implemented!", (object) this.deathBroadcastEvent);
    if (!resetDeathEvent)
    {
      PersistentBoolItem component1 = this.GetComponent<PersistentBoolItem>();
      if ((bool) (UnityEngine.Object) component1)
        component1.SaveState();
      if (this.recycle)
      {
        PlayMakerFSM playMakerFsm = FSMUtility.LocateFSM(this.gameObject, "health_manager_enemy");
        if ((UnityEngine.Object) playMakerFsm != (UnityEngine.Object) null)
          playMakerFsm.FsmVariables.GetFsmBool("Activated").Value = false;
        HealthManager component2 = this.GetComponent<HealthManager>();
        if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
          component2.SetIsDead(false);
        this.didFire = false;
        this.gameObject.Recycle();
      }
      else
        UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
    else
    {
      FSMUtility.SendEventToGameObject(this.gameObject, "CENTIPEDE DEATH");
      this.didFire = false;
    }
  }

  private void orig_RecordKillForJournal()
  {
    PlayerData playerData1 = GameManager.instance.playerData;
    string boolName1 = "killed" + this.playerDataName;
    string intName = "kills" + this.playerDataName;
    string boolName2 = "newData" + this.playerDataName;
    bool flag1 = false;
    if (!playerData1.GetBool(boolName1))
    {
      flag1 = true;
      playerData1.SetBool(boolName1, true);
      playerData1.SetBool(boolName2, true);
    }
    bool flag2 = false;
    int num1 = playerData1.GetInt(intName);
    if (num1 > 0)
    {
      int num2 = num1 - 1;
      playerData1.SetInt(intName, num2);
      if (num2 <= 0)
        flag2 = true;
    }
    if (!playerData1.GetBool("hasJournal"))
      return;
    bool flag3 = false;
    if (flag2)
    {
      flag3 = true;
      PlayerData playerData2 = playerData1;
      playerData2.SetIntSwappedArgs(playerData2.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    }
    else if (flag1)
    {
      flag3 = true;
      PlayerData playerData3 = playerData1;
      playerData3.SetIntSwappedArgs(playerData3.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    }
    if (!flag3)
      return;
    if ((bool) (UnityEngine.Object) EnemyDeathEffects.journalUpdateMessageSpawned)
    {
      if (EnemyDeathEffects.journalUpdateMessageSpawned.activeSelf)
        EnemyDeathEffects.journalUpdateMessageSpawned.SetActive(false);
      EnemyDeathEffects.journalUpdateMessageSpawned.SetActive(true);
      PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(EnemyDeathEffects.journalUpdateMessageSpawned, "Journal Msg");
      if (!(bool) (UnityEngine.Object) fsmOnGameObject)
        return;
      FSMUtility.SetBool(fsmOnGameObject, "Full", flag2);
      FSMUtility.SetBool(fsmOnGameObject, "Should Recycle", true);
    }
    else
      Debug.LogWarning((object) "Previously spawned Journal Update Msg has been destroyed!", (UnityEngine.Object) this);
  }
}
