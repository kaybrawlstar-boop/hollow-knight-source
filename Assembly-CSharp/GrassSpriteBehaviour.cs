// Decompiled with JetBrains decompiler
// Type: GrassSpriteBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class GrassSpriteBehaviour : MonoBehaviour
{
  [Header("Variables")]
  public bool isWindy;
  public bool noPushAnimation;
  [Space]
  public GameObject deathParticles;
  public GameObject deathParticlesWindy;
  public GameObject cutEffectPrefab;
  [Space]
  public AudioClip[] pushSounds;
  public AudioClip[] cutSounds;
  [Header("Animation State Names")]
  public string idleAnimation = "Idle";
  public string pushAnimation = "Push";
  public string cutAnimation = "Dead";
  [Space]
  public string idleWindyAnimation = "WindyIdle";
  public string pushWindyAnimation = "WindyPush";
  private bool isCut;
  private bool interaction = true;
  private bool visible;
  private Animator animator;
  private AudioSource source;

  private void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.source = this.GetComponent<AudioSource>();
  }

  private void Start()
  {
    if ((double) Mathf.Abs(this.transform.position.z - 0.004f) > 1.7999999523162842)
      this.interaction = false;
    this.Init();
  }

  private void OnBecameVisible() => this.visible = true;

  private void OnBecameInvisible() => this.visible = false;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.isCut || !this.interaction || !this.visible)
      return;
    if (GrassCut.ShouldCut(collision))
    {
      this.animator.Play(this.cutAnimation);
      this.isCut = true;
      if (this.isWindy && (bool) (Object) this.deathParticlesWindy)
        this.deathParticlesWindy.SetActive(true);
      else if ((bool) (Object) this.deathParticles)
        this.deathParticles.SetActive(true);
      if ((bool) (Object) this.source && this.cutSounds.Length != 0)
        this.source.PlayOneShot(this.cutSounds[Random.Range(0, this.cutSounds.Length)]);
      if (!(bool) (Object) this.cutEffectPrefab)
        return;
      int num = (int) Mathf.Sign(collision.transform.position.x - this.transform.position.x);
      GameObject gameObject = this.cutEffectPrefab.Spawn((collision.transform.position + this.transform.position) / 2f);
      Vector3 localScale = gameObject.transform.localScale;
      localScale.x = Mathf.Abs(localScale.x) * (float) -num;
      gameObject.transform.localScale = localScale;
    }
    else
    {
      if (!this.noPushAnimation)
        this.animator.Play(this.isWindy ? this.pushWindyAnimation : this.pushAnimation);
      if (!(bool) (Object) this.source || this.pushSounds.Length == 0)
        return;
      this.source.PlayOneShot(this.pushSounds[Random.Range(0, this.pushSounds.Length)]);
    }
  }

  private void Init()
  {
    this.animator.Play(this.isWindy ? this.idleWindyAnimation : this.idleAnimation);
  }

  public void SetWindy()
  {
    if (this.isCut)
      return;
    this.isWindy = true;
    this.noPushAnimation = true;
    this.Init();
  }

  public void SetNotWindy()
  {
    if (this.isCut)
      return;
    this.isWindy = false;
    this.noPushAnimation = false;
    this.Init();
  }
}
