// Decompiled with JetBrains decompiler
// Type: ObjectBounce
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ObjectBounce : MonoBehaviour
{
  public float bounceFactor;
  public float speedThreshold = 1f;
  public bool playSound;
  public AudioClip[] clips;
  public int chanceToPlay = 100;
  public float pitchMin = 1f;
  public float pitchMax = 1f;
  public bool playAnimationOnBounce;
  public string animationName;
  public float animPause = 0.5f;
  public bool sendFSMEvent;
  private float speed;
  private float animTimer;
  private tk2dSpriteAnimator animator;
  private PlayMakerFSM fsm;
  private Vector2 velocity;
  private Vector2 lastPos;
  private Rigidbody2D rb;
  private AudioSource audio;
  private int chooser;
  private bool bouncing = true;
  private int stepCounter;

  public event ObjectBounce.BounceEvent OnBounce;

  private void Start()
  {
    this.rb = this.GetComponent<Rigidbody2D>();
    this.audio = this.GetComponent<AudioSource>();
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    if (!this.sendFSMEvent)
      return;
    this.fsm = this.GetComponent<PlayMakerFSM>();
  }

  private void FixedUpdate()
  {
    if (!this.bouncing)
      return;
    if (this.stepCounter >= 3)
    {
      Vector2 vector2 = new Vector2(this.transform.position.x, this.transform.position.y);
      this.velocity = vector2 - this.lastPos;
      this.lastPos = vector2;
      this.speed = (bool) (Object) this.rb ? this.rb.velocity.magnitude : 0.0f;
      this.stepCounter = 0;
    }
    else
      ++this.stepCounter;
  }

  private void Update()
  {
    if ((double) this.animTimer <= 0.0)
      return;
    this.animTimer -= Time.deltaTime;
  }

  private void OnCollisionEnter2D(Collision2D col)
  {
    if (!(bool) (Object) this.rb || this.rb.isKinematic || !this.bouncing || (double) this.speed <= (double) this.speedThreshold)
      return;
    Vector3 normalized = Vector3.Reflect((Vector3) this.velocity.normalized, (Vector3) col.GetSafeContact().Normal).normalized;
    this.rb.velocity = new Vector2(normalized.x, normalized.y) * (this.speed * (this.bounceFactor * Random.Range(0.8f, 1.2f)));
    if (this.playSound)
    {
      this.chooser = Random.Range(1, 100);
      AudioClip clip = this.clips[Random.Range(0, this.clips.Length - 1)];
      if (this.chooser <= this.chanceToPlay)
      {
        this.audio.pitch = Random.Range(this.pitchMin, this.pitchMax);
        this.audio.PlayOneShot(clip);
      }
    }
    if (this.playAnimationOnBounce && (double) this.animTimer <= 0.0)
    {
      this.animator.Play(this.animationName);
      this.animator.PlayFromFrame(0);
      this.animTimer = this.animPause;
    }
    if (this.sendFSMEvent && (bool) (Object) this.fsm)
      this.fsm.SendEvent("BOUNCE");
    if (this.OnBounce == null)
      return;
    this.OnBounce();
  }

  public void StopBounce() => this.bouncing = false;

  public void StartBounce() => this.bouncing = true;

  public void SetBounceFactor(float value) => this.bounceFactor = value;

  public void SetBounceAnimation(bool set) => this.playAnimationOnBounce = set;

  public delegate void BounceEvent();
}
