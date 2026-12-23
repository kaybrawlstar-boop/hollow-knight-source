// Decompiled with JetBrains decompiler
// Type: BounceShroom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BounceShroom : MonoBehaviour
{
  [Tooltip("Active false by default since this script may be used elsewhere as just a flag")]
  public bool active;
  [Space]
  public GameObject idleParticlePrefab;
  public GameObject bounceSmallPrefab;
  public GameObject bounceLargePrefab;
  public GameObject heroParticlePrefab;
  private const float bounceParticleDelay = 0.25f;
  private static float nextBounceParticleTime;
  [Header("Animations")]
  public string idleAnim = "Idle 1";
  public string bobAnim = "Bob 1";
  public string bounceAnim = "Bounce 1";
  [Space]
  public GameObject hitEffect;
  [Space]
  public AudioSource audioSourcePrefab;
  public RandomAudioClipTable hitSound;
  private tk2dSpriteAnimator anim;
  private Coroutine idleRoutine;
  private Coroutine bounceRoutine;
  private static GameObject heroParticles;
  private static float nextCamShakeTime;

  private void Awake() => this.anim = this.GetComponentInChildren<tk2dSpriteAnimator>();

  private void Start()
  {
    if (!this.active)
      return;
    GameObject gameObject = Object.Instantiate<GameObject>(this.idleParticlePrefab);
    if ((bool) (Object) gameObject)
    {
      gameObject.transform.SetPositionX(this.transform.position.x);
      gameObject.transform.SetPositionY(this.transform.position.y);
    }
    this.idleRoutine = this.StartCoroutine((IEnumerator) this.Idle());
    foreach (CollisionEnterEvent componentsInChild in this.GetComponentsInChildren<CollisionEnterEvent>())
      componentsInChild.OnCollisionEnteredDirectional += (CollisionEnterEvent.DirectionalCollisionEvent) ((direction, collision) =>
      {
        switch (direction)
        {
          case CollisionEnterEvent.Direction.Left:
            HeroController.instance.SendMessage("RecoilLeft");
            break;
          case CollisionEnterEvent.Direction.Right:
            HeroController.instance.SendMessage("RecoilRight");
            break;
          case CollisionEnterEvent.Direction.Top:
            HeroController.instance.SendMessage("Bounce");
            HeroController.instance.SendMessage(Random.Range(0, 2) == 0 ? "RecoilLeft" : "RecoilRight");
            break;
        }
        this.BounceSmall();
      });
  }

  private IEnumerator Idle()
  {
    while (true)
    {
      double num = (double) this.PlayAnims(BounceShroom.AnimType.Idle);
      yield return (object) new WaitForSeconds(Random.Range(2f, 8f));
      yield return (object) new WaitForSeconds(this.PlayAnims(BounceShroom.AnimType.Bob));
    }
  }

  private float PlayAnims(BounceShroom.AnimType animType)
  {
    tk2dSpriteAnimationClip clipByName = this.anim.GetClipByName(this.GetAnimName(animType));
    this.anim.Play(clipByName);
    return clipByName.Duration;
  }

  private string GetAnimName(BounceShroom.AnimType animType)
  {
    string animName = "NONE";
    switch (animType)
    {
      case BounceShroom.AnimType.Idle:
        animName = this.idleAnim;
        break;
      case BounceShroom.AnimType.Bob:
        animName = this.bobAnim;
        break;
      case BounceShroom.AnimType.Bounce:
        animName = this.bounceAnim;
        break;
    }
    return animName;
  }

  protected void BounceSmall()
  {
    if (!this.active)
      return;
    if ((bool) (Object) this.bounceSmallPrefab)
      this.bounceSmallPrefab.Spawn(this.transform.position).transform.SetPositionZ(-1f / 1000f);
    if (this.bounceRoutine != null)
      return;
    this.bounceRoutine = this.StartCoroutine((IEnumerator) this.Bounce());
  }

  private IEnumerator Bounce()
  {
    if (this.idleRoutine != null)
      this.StopCoroutine(this.idleRoutine);
    this.hitSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    yield return (object) new WaitForSeconds(this.PlayAnims(BounceShroom.AnimType.Bounce));
    this.bounceRoutine = (Coroutine) null;
    this.idleRoutine = this.StartCoroutine((IEnumerator) this.Idle());
  }

  public void BounceLarge(bool useEffects = true)
  {
    if (!this.active)
      return;
    if (useEffects)
    {
      if ((double) Time.time >= (double) BounceShroom.nextBounceParticleTime)
        BounceShroom.nextBounceParticleTime = Time.time + 0.25f;
      else
        useEffects = false;
    }
    if ((bool) (Object) this.bounceLargePrefab & useEffects)
      this.bounceLargePrefab.Spawn(this.transform.position).transform.SetPositionZ(-1f / 1000f);
    if (this.bounceRoutine == null)
      this.bounceRoutine = this.StartCoroutine((IEnumerator) this.Bounce());
    if ((double) Time.time > (double) BounceShroom.nextCamShakeTime)
    {
      GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
      BounceShroom.nextCamShakeTime = Time.time + 0.25f;
    }
    if (!useEffects)
      return;
    if ((bool) (Object) this.hitEffect)
      this.hitEffect.SetActive(true);
    if (!(bool) (Object) this.heroParticlePrefab)
      return;
    ParticleSystem component = (bool) (Object) BounceShroom.heroParticles ? BounceShroom.heroParticles.GetComponent<ParticleSystem>() : (ParticleSystem) null;
    if ((bool) (Object) BounceShroom.heroParticles && BounceShroom.heroParticles.activeSelf && (!(bool) (Object) component || component.isEmitting))
      return;
    BounceShroom.heroParticles = this.heroParticlePrefab.Spawn(HeroController.instance.transform, new Vector3(0.0f, -1.5f, -1f / 500f));
  }

  private enum AnimType
  {
    Idle,
    Bob,
    Bounce,
  }
}
