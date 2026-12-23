// Decompiled with JetBrains decompiler
// Type: SpellFluke
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class SpellFluke : MonoBehaviour
{
  public string airAnim = "Air";
  public string flopAnim = "Flop";
  public TriggerEnterEvent damager;
  public GameObject splatEffect;
  public AudioSource audioPlayerPrefab;
  public AudioEventRandom splatSounds;
  private float lifeEndTime;
  private int damage;
  private bool hasBounced;
  private bool hasBursted;
  private tk2dSpriteAnimator animator;
  private MeshRenderer meshRenderer;
  private Rigidbody2D body;
  private SpriteFlash spriteFlash;
  private ObjectBounce objectBounce;

  private void Awake()
  {
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.spriteFlash = this.GetComponent<SpriteFlash>();
    this.objectBounce = this.GetComponent<ObjectBounce>();
  }

  private void Start()
  {
    this.damager.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collider, sender) => this.DoDamage(collider.gameObject, 2));
    if (!(bool) (Object) this.objectBounce)
      return;
    this.objectBounce.OnBounce += (ObjectBounce.BounceEvent) (() =>
    {
      if (this.hasBursted)
        return;
      this.hasBounced = true;
      if ((bool) (Object) this.body)
      {
        Vector2 velocity = this.body.velocity with
        {
          x = Random.Range(-5f, 5f)
        };
        velocity.y = Mathf.Clamp(velocity.y, Random.Range(7.3f, 15f), Random.Range(20f, 25f));
        this.body.velocity = velocity;
      }
      if ((bool) (Object) this.animator)
        this.animator.Play(this.flopAnim);
      this.transform.SetRotationZ(0.0f);
    });
  }

  private void DoDamage(GameObject obj, int upwardRecursionAmount, bool burst = true)
  {
    HealthManager component1 = obj.GetComponent<HealthManager>();
    if ((bool) (Object) component1)
    {
      if (component1.IsInvincible && obj.tag != "Spell Vulnerable")
        return;
      if (!component1.isDead)
      {
        component1.hp -= this.damage;
        if (component1.hp <= 0)
          component1.Die(new float?(0.0f), AttackTypes.Generic, false);
      }
    }
    SpriteFlash component2 = obj.GetComponent<SpriteFlash>();
    if ((bool) (Object) component2)
      component2.FlashShadowRecharge();
    FSMUtility.SendEventToGameObject(obj.gameObject, "TOOK DAMAGE");
    --upwardRecursionAmount;
    if (upwardRecursionAmount > 0 && (bool) (Object) obj.transform.parent)
      this.DoDamage(obj.transform.parent.gameObject, upwardRecursionAmount, false);
    if (!burst)
      return;
    this.Burst();
  }

  private void OnEnable()
  {
    if ((bool) (Object) this.animator)
      this.animator.Play(this.airAnim);
    this.lifeEndTime = Time.time + Random.Range(2f, 3f);
    if ((bool) (Object) this.meshRenderer)
      this.meshRenderer.enabled = true;
    if ((bool) (Object) this.body)
      this.body.isKinematic = false;
    if (GameManager.instance.playerData.GetBool("equippedCharm_19"))
    {
      float num = Random.Range(0.9f, 1.2f);
      this.transform.localScale = new Vector3(num, num, 0.0f);
      this.damage = 5;
    }
    else
    {
      float num = Random.Range(0.7f, 0.9f);
      this.transform.localScale = new Vector3(num, num, 0.0f);
      this.damage = 4;
    }
    if ((bool) (Object) this.spriteFlash)
      this.spriteFlash.flashArmoured();
    this.hasBounced = false;
    this.hasBursted = false;
  }

  private void Update()
  {
    if (this.hasBursted)
      return;
    if (!this.hasBounced)
    {
      Vector2 velocity = this.body.velocity;
      this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2(velocity.y, velocity.x) * 57.2957764f);
    }
    if ((double) Time.time < (double) this.lifeEndTime)
      return;
    this.Burst();
  }

  private void Burst()
  {
    if (!this.hasBursted)
      this.StartCoroutine((IEnumerator) this.BurstSequence());
    this.hasBursted = true;
  }

  private IEnumerator BurstSequence()
  {
    if ((bool) (Object) this.meshRenderer)
      this.meshRenderer.enabled = false;
    if ((bool) (Object) this.body)
    {
      this.body.velocity = Vector2.zero;
      this.body.angularVelocity = 0.0f;
      this.body.isKinematic = true;
    }
    if ((bool) (Object) this.splatEffect)
      this.splatEffect.SetActive(true);
    this.splatSounds.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    yield return (object) new WaitForSeconds(1f);
    this.gameObject.Recycle();
  }
}
