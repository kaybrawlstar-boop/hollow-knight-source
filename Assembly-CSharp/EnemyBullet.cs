// Decompiled with JetBrains decompiler
// Type: EnemyBullet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
  public float scaleMin = 1.15f;
  public float scaleMax = 1.45f;
  private float scale;
  [Space]
  public float stretchFactor = 1.2f;
  public float stretchMinX = 0.75f;
  public float stretchMaxY = 1.75f;
  [Space]
  public AudioSource audioSourcePrefab;
  public AudioEvent impactSound;
  private bool active;
  private Rigidbody2D body;
  private tk2dSpriteAnimator anim;
  private Collider2D col;

  private void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    this.col = this.GetComponent<Collider2D>();
  }

  private void OnEnable()
  {
    this.active = true;
    this.scale = Random.Range(this.scaleMin, this.scaleMax);
    this.col.enabled = true;
    this.body.isKinematic = false;
    this.body.velocity = Vector2.zero;
    this.body.angularVelocity = 0.0f;
    this.anim.Play("Idle");
  }

  private void Update()
  {
    if (!this.active)
      return;
    this.transform.SetRotation2D(Mathf.Atan2(this.body.velocity.y, this.body.velocity.x) * 57.2957764f);
    float num1 = (float) (1.0 - (double) this.body.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    float num2 = (float) (1.0 + (double) this.body.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    if ((double) num2 < (double) this.stretchMinX)
      num2 = this.stretchMinX;
    if ((double) num1 > (double) this.stretchMaxY)
      num1 = this.stretchMaxY;
    float y = num1 * this.scale;
    this.transform.localScale = new Vector3(num2 * this.scale, y, this.transform.localScale.z);
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!this.active)
      return;
    this.active = false;
    this.StartCoroutine((IEnumerator) this.Collision(collision.GetSafeContact().Normal, true));
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.active || !(collision.tag == "HeroBox"))
      return;
    this.active = false;
    this.StartCoroutine((IEnumerator) this.Collision(Vector2.zero, false));
  }

  public void OrbitShieldHit(Transform shield)
  {
    if (!this.active)
      return;
    this.active = false;
    Vector2 normal = (Vector2) (this.transform.position - shield.position);
    normal.Normalize();
    this.StartCoroutine((IEnumerator) this.Collision(normal, true));
  }

  private IEnumerator Collision(Vector2 normal, bool doRotation)
  {
    this.transform.localScale = new Vector3(this.scale, this.scale, this.transform.localScale.z);
    this.body.isKinematic = true;
    this.body.velocity = Vector2.zero;
    this.body.angularVelocity = 0.0f;
    tk2dSpriteAnimationClip impactAnim = this.anim.GetClipByName("Impact");
    this.anim.Play(impactAnim);
    if (!doRotation || (double) normal.y >= 0.75 && (double) Mathf.Abs(normal.x) < 0.5)
      this.transform.SetRotation2D(0.0f);
    else if ((double) normal.y <= 0.75 && (double) Mathf.Abs(normal.x) < 0.5)
      this.transform.SetRotation2D(180f);
    else if ((double) normal.x >= 0.75 && (double) Mathf.Abs(normal.y) < 0.5)
      this.transform.SetRotation2D(270f);
    else if ((double) normal.x <= 0.75 && (double) Mathf.Abs(normal.y) < 0.5)
      this.transform.SetRotation2D(90f);
    this.impactSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    yield return (object) null;
    this.col.enabled = false;
    yield return (object) new WaitForSeconds((float) (impactAnim.frames.Length - 1) / impactAnim.fps);
    this.gameObject.Recycle();
  }
}
