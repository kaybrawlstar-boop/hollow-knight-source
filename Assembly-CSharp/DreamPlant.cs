// Decompiled with JetBrains decompiler
// Type: DreamPlant
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class DreamPlant : MonoBehaviour
{
  public HeroDetect heroDetector;
  public AudioClip glowSound;
  private AudioSource audioSource;
  public ParticleSystem wiltedParticles;
  [Space]
  public ColorFader glowFader;
  public ColorFader completeGlowFader;
  [Space]
  public AudioClip hitSound;
  public GameObject dreamImpact;
  public GameObject dreamAreaEffect;
  private GameObject spawnedDreamAreaEffect;
  public ParticleSystem activateParticles;
  public ParticleSystem activatedParticles;
  public GameObject whiteFlash;
  [Space]
  public AudioClip growChargeSound;
  public AudioClip growSound;
  public ParticleSystem completeChargeParticles;
  public ParticleSystem growParticles;
  public GameObject dreamDialogue;
  [Space]
  public string playerdataBool;
  private tk2dSpriteAnimator anim;
  private bool activated;
  private bool completed;
  private bool hasDreamNail;
  private bool seenDreamNailPrompt;
  private int spawnedOrbs;
  private Coroutine checkOrbRoutine;
  private DreamPlantOrb[] dreamOrbs;
  private SpriteFlash spriteFlash;

  private void Awake()
  {
    this.spriteFlash = this.GetComponent<SpriteFlash>();
    PersistentBoolItem component = this.GetComponent<PersistentBoolItem>();
    if ((bool) (Object) component)
    {
      component.OnGetSaveState += (PersistentBoolItem.BoolRefEvent) ((ref bool value) => value = this.completed);
      component.OnSetSaveState += (PersistentBoolItem.BoolEvent) (value =>
      {
        this.completed = value;
        if (!this.completed)
          return;
        this.activated = true;
        if ((bool) (Object) this.anim)
          this.anim.Play("Completed");
        if (!(bool) (Object) this.dreamDialogue)
          return;
        this.dreamDialogue.SetActive(true);
      });
    }
    this.audioSource = this.GetComponent<AudioSource>();
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
  }

  private void Start()
  {
    this.hasDreamNail = GameManager.instance.GetPlayerDataBool("hasDreamNail");
    this.seenDreamNailPrompt = GameManager.instance.GetPlayerDataBool("seenDreamNailPrompt");
    if ((bool) (Object) this.heroDetector && this.hasDreamNail)
    {
      this.heroDetector.OnEnter += (HeroDetect.ColliderEvent) (_param1 => this.ShowPrompt(true));
      this.heroDetector.OnExit += (HeroDetect.ColliderEvent) (_param1 => this.ShowPrompt(false));
    }
    if (this.completed && this.playerdataBool != "")
      GameManager.instance.SetPlayerDataBool(this.playerdataBool, true);
    if (this.hasDreamNail && !this.activated && (bool) (Object) this.dreamAreaEffect)
    {
      this.spawnedDreamAreaEffect = Object.Instantiate<GameObject>(this.dreamAreaEffect);
      this.spawnedDreamAreaEffect.SetActive(false);
    }
    if ((bool) (Object) this.whiteFlash)
    {
      this.whiteFlash.SetActive(true);
      this.whiteFlash.SetActive(false);
    }
    this.dreamOrbs = Object.FindObjectsOfType<DreamPlantOrb>();
    DreamPlantOrb.plant = this;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated || !(collision.tag == "Dream Attack"))
      return;
    this.activated = true;
    foreach (DreamPlantOrb dreamOrb in this.dreamOrbs)
      dreamOrb.Show();
    if ((bool) (Object) this.spriteFlash)
      this.spriteFlash.flashFocusHeal();
    if ((bool) (Object) this.glowFader)
      this.glowFader.Fade(false);
    if ((bool) (Object) this.anim)
      this.anim.Play("Activate");
    if ((bool) (Object) this.audioSource && (bool) (Object) this.hitSound)
      this.audioSource.PlayOneShot(this.hitSound);
    if ((bool) (Object) this.spawnedDreamAreaEffect)
      this.spawnedDreamAreaEffect.SetActive(true);
    if ((bool) (Object) this.whiteFlash)
      this.whiteFlash.SetActive(true);
    if ((bool) (Object) this.activateParticles)
      this.activateParticles.gameObject.SetActive(true);
    if ((bool) (Object) this.activatedParticles)
      this.activatedParticles.gameObject.SetActive(true);
    if ((bool) (Object) this.dreamImpact)
    {
      Bounds bounds = collision.bounds;
      Vector3 position = bounds.center;
      Collider2D component = this.GetComponent<Collider2D>();
      if ((bool) (Object) component)
      {
        Vector3 vector3 = position;
        bounds = component.bounds;
        Vector3 center = bounds.center;
        position = (vector3 + center) / 2f;
      }
      this.dreamImpact.Spawn(position);
    }
    GameCameras instance = GameCameras.instance;
    if ((bool) (Object) instance)
      instance.cameraShakeFSM.SendEvent("AverageShake");
    EventRegister.SendEvent("DREAM PLANT HIT");
  }

  public void AddOrbCount()
  {
    ++this.spawnedOrbs;
    if (this.checkOrbRoutine != null)
      return;
    this.checkOrbRoutine = this.StartCoroutine((IEnumerator) this.CheckOrbs());
  }

  public void RemoveOrbCount() => --this.spawnedOrbs;

  private void ShowPrompt(bool show)
  {
    if (this.activated)
      return;
    if (show)
    {
      if (!this.seenDreamNailPrompt)
      {
        this.seenDreamNailPrompt = true;
        GameManager.instance.SetPlayerDataBool("seenDreamNailPrompt", true);
        PlayMakerFSM.BroadcastEvent("REMINDER DREAM NAIL");
      }
      if ((bool) (Object) this.audioSource && (bool) (Object) this.glowSound)
        this.audioSource.PlayOneShot(this.glowSound);
      if ((bool) (Object) this.wiltedParticles)
        this.wiltedParticles.Play();
      this.SendMessage("flashWhitePulse");
      if (!(bool) (Object) this.glowFader)
        return;
      this.glowFader.Fade(true);
    }
    else
    {
      if (!(bool) (Object) this.glowFader)
        return;
      this.glowFader.Fade(false);
    }
  }

  private IEnumerator CheckOrbs()
  {
    while (this.spawnedOrbs > 0)
      yield return (object) null;
    this.completed = true;
    if (this.playerdataBool != "")
      GameManager.instance.SetPlayerDataBool(this.playerdataBool, true);
    GameManager.instance.SendMessage("AddToDreamPlantCList");
    yield return (object) new WaitForSeconds(1f);
    PlayMakerFSM.BroadcastEvent("DREAM AREA DISABLE");
    if ((bool) (Object) this.activatedParticles)
      this.activatedParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    if ((bool) (Object) this.completeGlowFader)
      this.completeGlowFader.Fade(true);
    if ((bool) (Object) this.audioSource && (bool) (Object) this.growChargeSound)
      this.audioSource.PlayOneShot(this.growChargeSound);
    if ((bool) (Object) this.completeChargeParticles)
      this.completeChargeParticles.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(1f);
    if ((bool) (Object) this.completeChargeParticles)
      this.completeChargeParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    if ((bool) (Object) this.audioSource && (bool) (Object) this.growSound)
      this.audioSource.PlayOneShot(this.growSound);
    if ((bool) (Object) this.anim)
      this.anim.Play("Complete");
    if ((bool) (Object) this.whiteFlash)
      this.whiteFlash.SetActive(true);
    if ((bool) (Object) this.completeGlowFader)
      this.completeGlowFader.Fade(false);
    if ((bool) (Object) this.growParticles)
      this.growParticles.gameObject.SetActive(true);
    GameCameras objectOfType = Object.FindObjectOfType<GameCameras>();
    if ((bool) (Object) objectOfType)
      objectOfType.cameraShakeFSM.SendEvent("AverageShake");
    if ((bool) (Object) this.dreamDialogue)
      this.dreamDialogue.SetActive(true);
  }
}
