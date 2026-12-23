// Decompiled with JetBrains decompiler
// Type: GlobControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Collider2D))]
public class GlobControl : MonoBehaviour
{
  public Renderer rend;
  [Space]
  public float minScale = 0.6f;
  public float maxScale = 1.6f;
  [Space]
  public string landAnim = "Glob Land";
  public string wobbleAnim = "Glob Wobble";
  public string breakAnim = "Glob Break";
  [Space]
  public AudioSource audioPlayerPrefab;
  public AudioEvent breakSound;
  public Color bloodColorOverride = new Color(1f, 0.537f, 0.188f);
  [Space]
  public GameObject splatChild;
  [Space]
  public Collider2D groundCollider;
  private bool landed;
  private bool broken;
  private tk2dSpriteAnimator anim;

  private void Awake() => this.anim = this.GetComponent<tk2dSpriteAnimator>();

  private void OnEnable()
  {
    float num = Random.Range(this.minScale, this.maxScale);
    this.transform.localScale = new Vector3(num, num, 1f);
    if ((bool) (Object) this.splatChild)
      this.splatChild.SetActive(false);
    this.landed = false;
    this.broken = false;
  }

  private void Start()
  {
    CollisionEnterEvent collision = this.GetComponent<CollisionEnterEvent>();
    if ((bool) (Object) collision)
      collision.OnCollisionEnteredDirectional += (CollisionEnterEvent.DirectionalCollisionEvent) ((direction, col) =>
      {
        if (this.landed)
          return;
        if (direction == CollisionEnterEvent.Direction.Bottom)
        {
          this.landed = true;
          collision.doCollisionStay = false;
          if (this.CheckForGround())
            this.anim.Play(this.landAnim);
          else
            this.StartCoroutine((IEnumerator) this.Break());
        }
        else
          collision.doCollisionStay = true;
      });
    TriggerEnterEvent componentInChildren = this.GetComponentInChildren<TriggerEnterEvent>();
    if (!(bool) (Object) componentInChildren)
      return;
    componentInChildren.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((col, sender) =>
    {
      if (!this.landed || this.broken || col.gameObject.layer != 11)
        return;
      this.anim.Play(this.wobbleAnim);
    });
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (!this.landed || this.broken)
      return;
    if (col.tag == "Nail Attack")
    {
      this.StartCoroutine((IEnumerator) this.Break());
    }
    else
    {
      if (!(col.tag == "HeroBox"))
        return;
      this.anim.Play(this.wobbleAnim);
    }
  }

  private IEnumerator Break()
  {
    this.broken = true;
    this.breakSound.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position, (short) 4, (short) 5, 5f, 20f, 80f, 100f, new Color?(this.bloodColorOverride));
    if ((bool) (Object) this.splatChild)
      this.splatChild.SetActive(true);
    yield return (object) this.anim.PlayAnimWait(this.breakAnim);
    if ((bool) (Object) this.rend)
      this.rend.enabled = false;
  }

  private bool CheckForGround()
  {
    if (!(bool) (Object) this.groundCollider)
      return true;
    Vector2 min = (Vector2) this.groundCollider.bounds.min;
    Vector2 max = (Vector2) this.groundCollider.bounds.max;
    float num = max.y - min.y;
    min.y = max.y;
    min.x += 0.1f;
    max.x -= 0.1f;
    RaycastHit2D raycastHit2D1 = Physics2D.Raycast(min, Vector2.down, num + 0.25f, 256 /*0x0100*/);
    RaycastHit2D raycastHit2D2 = Physics2D.Raycast(max, Vector2.down, num + 0.25f, 256 /*0x0100*/);
    return (Object) raycastHit2D1.collider != (Object) null && (Object) raycastHit2D2.collider != (Object) null;
  }
}
