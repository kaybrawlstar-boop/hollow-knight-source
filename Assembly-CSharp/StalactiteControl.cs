// Decompiled with JetBrains decompiler
// Type: StalactiteControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class StalactiteControl : MonoBehaviour
{
  public GameObject top;
  [Space]
  public float startFallOffset = 0.1f;
  public GameObject startFallEffect;
  public AudioClip startFallSound;
  public float fallDelay = 0.25f;
  [Space]
  public GameObject fallEffect;
  public GameObject trailEffect;
  public GameObject nailStrikePrefab;
  [Space]
  public GameObject embeddedVersion;
  public GameObject[] landEffectPrefabs;
  [Space]
  public float hitVelocity = 40f;
  [Space]
  public GameObject[] hitUpEffectPrefabs;
  public AudioClip hitSound;
  public GameObject hitUpRockPrefabs;
  public int spawnMin = 10;
  public int spawnMax = 12;
  public int speedMin = 15;
  public int speedMax = 20;
  public AudioClip breakSound;
  private TriggerEnterEvent trigger;
  private DamageHero heroDamage;
  private Rigidbody2D body;
  private AudioSource source;
  private DamageEnemies damageEnemies;
  private bool fallen;

  private void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.source = this.GetComponent<AudioSource>();
    this.heroDamage = this.GetComponent<DamageHero>();
    this.damageEnemies = this.GetComponent<DamageEnemies>();
  }

  private void Start()
  {
    this.trigger = this.GetComponentInChildren<TriggerEnterEvent>();
    if ((bool) (UnityEngine.Object) this.trigger)
      this.trigger.OnTriggerEntered += new TriggerEnterEvent.CollisionEvent(this.HandleTriggerEnter);
    if ((bool) (UnityEngine.Object) this.heroDamage)
      this.heroDamage.damageDealt = 0;
    this.body.isKinematic = true;
    if (!(bool) (UnityEngine.Object) this.damageEnemies)
      return;
    this.damageEnemies.enabled = false;
  }

  private void HandleTriggerEnter(Collider2D collider, GameObject sender)
  {
    if (!(collider.tag == "Player") || !((UnityEngine.Object) Physics2D.Linecast((Vector2) this.transform.position, (Vector2) collider.transform.position, 256 /*0x0100*/).collider == (UnityEngine.Object) null))
      return;
    this.StartCoroutine((IEnumerator) this.Fall(this.fallDelay));
    this.trigger.OnTriggerEntered -= new TriggerEnterEvent.CollisionEvent(this.HandleTriggerEnter);
    sender.SetActive(false);
  }

  private IEnumerator Fall(float delay)
  {
    if ((bool) (UnityEngine.Object) this.top)
      this.top.transform.SetParent(this.transform.parent);
    this.transform.position += Vector3.down * this.startFallOffset;
    if ((bool) (UnityEngine.Object) this.startFallEffect)
    {
      this.startFallEffect.SetActive(true);
      this.startFallEffect.transform.SetParent(this.transform.parent);
    }
    if ((bool) (UnityEngine.Object) this.source && (bool) (UnityEngine.Object) this.startFallSound)
      this.source.PlayOneShot(this.startFallSound);
    yield return (object) new WaitForSeconds(delay);
    if ((bool) (UnityEngine.Object) this.fallEffect)
    {
      this.fallEffect.SetActive(true);
      this.fallEffect.transform.SetParent(this.transform.parent);
    }
    if ((bool) (UnityEngine.Object) this.trailEffect)
      this.trailEffect.SetActive(true);
    if ((bool) (UnityEngine.Object) this.heroDamage)
      this.heroDamage.damageDealt = 1;
    if ((bool) (UnityEngine.Object) this.damageEnemies)
      this.damageEnemies.enabled = true;
    this.body.isKinematic = false;
    this.fallen = true;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.fallen && collision.gameObject.layer == 8)
    {
      this.body.isKinematic = true;
      if ((bool) (UnityEngine.Object) this.trailEffect)
        this.trailEffect.transform.parent = (Transform) null;
      this.trailEffect.GetComponent<ParticleSystem>().Stop();
      if ((bool) (UnityEngine.Object) this.embeddedVersion)
      {
        this.embeddedVersion.SetActive(true);
        this.embeddedVersion.transform.SetParent(this.transform.parent, true);
      }
      RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) this.transform.position, Vector2.down, 10f, 256 /*0x0100*/);
      foreach (GameObject landEffectPrefab in this.landEffectPrefabs)
      {
        Vector3 vector3 = new Vector3(raycastHit2D.point.x, raycastHit2D.point.y, landEffectPrefab.transform.position.z);
        landEffectPrefab.Spawn((UnityEngine.Object) raycastHit2D.collider != (UnityEngine.Object) null ? vector3 : this.transform.position);
      }
      this.gameObject.SetActive(false);
    }
    else
    {
      if (!(collision.tag == "Nail Attack"))
        return;
      if (!this.fallen)
        this.StartCoroutine((IEnumerator) this.Fall(0.0f));
      if ((bool) (UnityEngine.Object) this.heroDamage)
      {
        this.heroDamage.damageDealt = 0;
        this.heroDamage = (DamageHero) null;
      }
      float num = PlayMakerFSM.FindFsmOnGameObject(collision.gameObject, "damages_enemy").FsmVariables.FindFsmFloat("direction").Value;
      float z = 0.0f;
      if ((double) num < 45.0)
      {
        z = 45f;
      }
      else
      {
        if ((double) num < 135.0)
        {
          foreach (GameObject hitUpEffectPrefab in this.hitUpEffectPrefabs)
            hitUpEffectPrefab.Spawn(this.transform.position);
          this.FlingObjects();
          if ((bool) (UnityEngine.Object) this.source && (bool) (UnityEngine.Object) this.breakSound)
          {
            AudioSource audioSource = new GameObject("StalactiteBreakEffect").AddComponent<AudioSource>();
            audioSource.outputAudioMixerGroup = this.source.outputAudioMixerGroup;
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            audioSource.rolloffMode = this.source.rolloffMode;
            audioSource.minDistance = this.source.minDistance;
            audioSource.maxDistance = this.source.maxDistance;
            audioSource.clip = this.breakSound;
            audioSource.volume = this.source.volume;
            audioSource.Play();
          }
          this.gameObject.SetActive(false);
          return;
        }
        if ((double) num < 225.0)
          z = -45f;
        else if ((double) num < 360.0)
          z = 0.0f;
      }
      Vector3 velocity = (Vector3) this.body.velocity;
      Vector3 vector3 = Quaternion.Euler(0.0f, 0.0f, z) * Vector3.down * this.hitVelocity;
      this.body.rotation = z;
      this.body.gravityScale = 0.0f;
      this.body.velocity = (Vector2) vector3;
      this.nailStrikePrefab.Spawn(this.transform.position);
      if (!(bool) (UnityEngine.Object) this.source || !(bool) (UnityEngine.Object) this.hitSound)
        return;
      this.source.PlayOneShot(this.hitSound);
    }
  }

  private void FlingObjects()
  {
    int num1 = UnityEngine.Random.Range(this.spawnMin, this.spawnMax + 1);
    for (int index = 1; index <= num1; ++index)
    {
      GameObject gameObject = this.hitUpRockPrefabs.Spawn(this.transform.position, this.transform.rotation);
      Vector3 position1 = gameObject.transform.position;
      Vector3 position2 = gameObject.transform.position;
      Vector3 position3 = gameObject.transform.position;
      double num2 = (double) UnityEngine.Random.Range(this.speedMin, this.speedMax);
      float num3 = UnityEngine.Random.Range(0.0f, 360f);
      float num4 = (float) num2 * Mathf.Cos(num3 * ((float) Math.PI / 180f));
      float num5 = (float) num2 * Mathf.Sin(num3 * ((float) Math.PI / 180f));
      Vector2 vector2;
      vector2.x = num4;
      vector2.y = num5;
      Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
      if ((bool) (UnityEngine.Object) component)
        component.velocity = vector2;
    }
  }
}
