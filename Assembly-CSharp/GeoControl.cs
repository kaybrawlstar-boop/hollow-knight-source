// Decompiled with JetBrains decompiler
// Type: GeoControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class GeoControl : MonoBehaviour
{
  public GeoControl.Size[] sizes = new GeoControl.Size[3]
  {
    new GeoControl.Size("Small Idle", "Small Air", 1),
    new GeoControl.Size("Med Idle", "Med Air", 5),
    new GeoControl.Size("Large Idle", "Large Air", 25)
  };
  public int type;
  private GeoControl.Size size;
  [Space]
  public AudioClip[] pickupSounds;
  [Space]
  public VibrationData pickupVibration;
  [Space]
  public ParticleSystem acidEffect;
  public GameObject getterBug;
  private Coroutine getterRoutine;
  private HeroController hero;
  private Transform player;
  private bool activated;
  private bool attracted;
  private const float pickupStartDelay = 0.25f;
  private float pickupStartTime;
  private float defaultGravity;
  private tk2dSpriteAnimator anim;
  private AudioSource audioSource;
  private Renderer rend;
  private Rigidbody2D body;
  private BoxCollider2D boxCollider;
  private SpriteFlash spriteFlash;

  private void Awake()
  {
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    this.audioSource = this.GetComponent<AudioSource>();
    this.rend = this.GetComponent<Renderer>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.boxCollider = this.GetComponent<BoxCollider2D>();
    this.spriteFlash = this.GetComponent<SpriteFlash>();
    this.defaultGravity = this.body.gravityScale;
  }

  private void Start() => this.hero = HeroController.instance;

  private void OnEnable()
  {
    if (BossSceneController.IsBossScene)
    {
      this.gameObject.Recycle();
    }
    else
    {
      this.SetSize(this.type);
      this.transform.SetPositionZ(UnityEngine.Random.Range(1f / 1000f, 1f / 500f));
      this.activated = false;
      this.attracted = false;
      this.body.gravityScale = this.defaultGravity;
      if ((bool) (UnityEngine.Object) this.rend)
        this.rend.enabled = true;
      if ((bool) (UnityEngine.Object) this.getterBug)
        this.getterBug.SetActive(false);
      if ((bool) (UnityEngine.Object) this.acidEffect)
        this.acidEffect.gameObject.SetActive(false);
      this.boxCollider.isTrigger = false;
      if (GameManager.instance.GetCurrentMapZone() == "COLOSSEUM" || GameManager.instance.sceneName == "Crossroads_38")
        return;
      if (GameManager.instance.GetPlayerDataBool("equippedCharm_1"))
        this.getterRoutine = this.StartCoroutine((IEnumerator) this.Getter());
      this.pickupStartTime = Time.time + 0.25f;
    }
  }

  private void FixedUpdate()
  {
    if (!this.attracted)
      return;
    Vector2 force = Vector2.ClampMagnitude(new Vector2(this.hero.transform.position.x - this.transform.position.x, this.hero.transform.position.y - 0.5f - this.transform.position.y), 1f);
    force = new Vector2(force.x * 150f, force.y * 150f);
    this.body.AddForce(force);
    this.body.velocity = Vector2.ClampMagnitude(this.body.velocity, 20f);
  }

  public void SetSize(int index)
  {
    if (index >= this.sizes.Length)
      index = this.sizes.Length - 1;
    else if (index < 0)
      index = 0;
    this.size = this.sizes[index];
    if (!(bool) (UnityEngine.Object) this.anim)
      return;
    this.anim.Play(this.size.airAnim);
  }

  public void SetFlashing()
  {
    if (!(bool) (UnityEngine.Object) this.spriteFlash)
      return;
    this.spriteFlash.GeoFlash();
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!(bool) (UnityEngine.Object) this.anim)
      return;
    tk2dSpriteAnimationClip clipByName = this.anim.GetClipByName(this.size.idleAnim);
    if (clipByName == null)
      return;
    this.anim.PlayFromFrame(clipByName, UnityEngine.Random.Range(0, clipByName.frames.Length));
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated || (double) Time.time < (double) this.pickupStartTime)
      return;
    bool flag = false;
    float num = 0.0f;
    if (collision.tag == "HeroBox")
    {
      this.hero.AddGeo(this.size.value);
      VibrationManager.PlayVibrationClipOneShot(this.pickupVibration);
      num = Mathf.Max(num, this.PlayCollectSound());
      flag = true;
    }
    else if (collision.tag == "Acid")
    {
      if ((bool) (UnityEngine.Object) this.acidEffect)
      {
        this.acidEffect.gameObject.SetActive(true);
        num = Mathf.Max(num, this.acidEffect.main.duration + this.acidEffect.main.startLifetime.constant);
      }
      flag = true;
    }
    if (!flag)
      return;
    if (this.getterRoutine != null)
      this.StopCoroutine(this.getterRoutine);
    this.Disable(num);
  }

  private float PlayCollectSound()
  {
    if ((bool) (UnityEngine.Object) this.audioSource && this.pickupSounds.Length != 0)
    {
      AudioClip pickupSound = this.pickupSounds[UnityEngine.Random.Range(0, this.pickupSounds.Length)];
      if ((bool) (UnityEngine.Object) pickupSound)
      {
        this.audioSource.PlayOneShot(pickupSound);
        return pickupSound.length;
      }
      Debug.LogError((object) "GeoControl encountered missing audio!", (UnityEngine.Object) this);
    }
    return 0.0f;
  }

  public void Disable(float waitTime)
  {
    this.activated = true;
    if ((bool) (UnityEngine.Object) this.rend)
      this.rend.enabled = false;
    if ((bool) (UnityEngine.Object) this.getterBug)
      this.getterBug.SetActive(false);
    this.StartCoroutine((IEnumerator) this.DisableAfterTime(waitTime));
  }

  private IEnumerator DisableAfterTime(float waitTime)
  {
    yield return (object) new WaitForSeconds(waitTime);
    this.gameObject.Recycle();
  }

  private IEnumerator Getter()
  {
    yield return (object) new WaitForSeconds(UnityEngine.Random.Range(1f, 1.7f));
    if ((bool) (UnityEngine.Object) this.getterBug)
    {
      this.getterBug.SetActive(true);
      Vector3 destination = new Vector3(-0.06624349f, 0.1932119f, -1f / 1000f);
      Vector3 source = destination + new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0.5f, 1.5f), 0.0f);
      float easeTime = UnityEngine.Random.Range(0.3f, 0.5f);
      for (float timer = 0.0f; (double) timer < (double) easeTime; timer += Time.deltaTime)
      {
        float t = Mathf.Sin((float) ((double) timer / (double) easeTime * 1.5707963705062866));
        this.getterBug.transform.localPosition = Vector3.Lerp(source, destination, t);
        yield return (object) null;
      }
      this.getterBug.transform.localPosition = destination;
      this.boxCollider.isTrigger = true;
      this.body.gravityScale = 0.0f;
      this.attracted = true;
      destination = new Vector3();
      source = new Vector3();
    }
  }

  [Serializable]
  public struct Size(string idleAnim, string airAnim, int value)
  {
    public string idleAnim = idleAnim;
    public string airAnim = airAnim;
    public int value = value;
  }
}
