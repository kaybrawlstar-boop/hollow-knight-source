// Decompiled with JetBrains decompiler
// Type: Crawler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class Crawler : MonoBehaviour
{
  public float speed = 2f;
  [Space]
  public Transform wallCheck;
  public Transform groundCheck;
  private Vector2 velocity;
  private Crawler.CrawlerType type;
  private Rigidbody2D body;
  private Recoil recoil;
  private tk2dSpriteAnimator anim;

  private void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.recoil = this.GetComponent<Recoil>();
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
  }

  private void Start()
  {
    float z = this.transform.eulerAngles.z;
    if ((double) z >= 45.0 && (double) z <= 135.0)
    {
      this.type = Crawler.CrawlerType.Wall;
      this.velocity = new Vector2(0.0f, Mathf.Sign(-this.transform.localScale.x) * this.speed);
    }
    else if ((double) z >= 135.0 && (double) z <= 225.0)
    {
      this.type = (double) this.transform.localScale.y > 0.0 ? Crawler.CrawlerType.Roof : Crawler.CrawlerType.Floor;
      this.velocity = new Vector2(Mathf.Sign(this.transform.localScale.x) * this.speed, 0.0f);
    }
    else if ((double) z >= 225.0 && (double) z <= 315.0)
    {
      this.type = Crawler.CrawlerType.Wall;
      this.velocity = new Vector2(0.0f, Mathf.Sign(this.transform.localScale.x) * this.speed);
    }
    else
    {
      this.type = (double) this.transform.localScale.y > 0.0 ? Crawler.CrawlerType.Floor : Crawler.CrawlerType.Roof;
      this.velocity = new Vector2(Mathf.Sign(-this.transform.localScale.x) * this.speed, 0.0f);
    }
    this.recoil.SetRecoilSpeed(0.0f);
    this.recoil.OnCancelRecoil += (Recoil.CancelRecoilEvent) (() => this.body.velocity = this.velocity);
    switch (this.type)
    {
      case Crawler.CrawlerType.Floor:
        this.body.gravityScale = 1f;
        this.recoil.freezeInPlace = false;
        break;
      case Crawler.CrawlerType.Roof:
      case Crawler.CrawlerType.Wall:
        this.body.gravityScale = 0.0f;
        this.recoil.freezeInPlace = true;
        break;
    }
    this.StartCoroutine((IEnumerator) this.Walk());
  }

  private IEnumerator Walk()
  {
    while (true)
    {
      this.anim.Play(nameof (Walk));
      this.body.velocity = this.velocity;
      bool hit = false;
      while (!hit)
      {
        if (this.CheckRayLocal((Vector2) this.wallCheck.localPosition, (double) this.transform.localScale.x > 0.0 ? Vector2.left : Vector2.right, 1f))
        {
          hit = true;
          break;
        }
        if (!this.CheckRayLocal((Vector2) this.groundCheck.localPosition, (double) this.transform.localScale.y > 0.0 ? Vector2.down : Vector2.up, 1f))
        {
          hit = true;
          break;
        }
        yield return (object) null;
      }
      yield return (object) this.StartCoroutine((IEnumerator) this.Turn());
      yield return (object) null;
    }
  }

  private IEnumerator Turn()
  {
    this.body.velocity = Vector2.zero;
    yield return (object) this.StartCoroutine((IEnumerator) this.anim.PlayAnimWait(nameof (Turn)));
    this.transform.SetScaleX(this.transform.localScale.x * -1f);
    this.velocity.x *= -1f;
    this.velocity.y *= -1f;
  }

  public bool CheckRayLocal(Vector2 originLocal, Vector2 directionLocal, float length)
  {
    Vector2 vector2 = (Vector2) this.transform.TransformPoint((Vector3) originLocal);
    Vector2 direction = (Vector2) this.transform.TransformDirection((Vector3) directionLocal);
    RaycastHit2D raycastHit2D = Physics2D.Raycast(vector2, direction, length, 256 /*0x0100*/);
    Debug.DrawLine((Vector3) vector2, (Vector3) (vector2 + direction * length));
    return (Object) raycastHit2D.collider != (Object) null;
  }

  private enum CrawlerType
  {
    Floor,
    Roof,
    Wall,
  }
}
