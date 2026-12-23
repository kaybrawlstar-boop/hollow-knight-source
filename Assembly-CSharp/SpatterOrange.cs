// Decompiled with JetBrains decompiler
// Type: SpatterOrange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SpatterOrange : MonoBehaviour
{
  public Rigidbody2D rb2d;
  public CircleCollider2D circleCollider;
  public SpriteRenderer spriteRenderer;
  public Sprite[] sprites;
  private float stretchFactor = 1.4f;
  private float stretchMinX = 0.6f;
  private float stretchMaxY = 1.75f;
  private float scaleModifier;
  public float scaleModifierMin = 0.7f;
  public float scaleModifierMax = 1.3f;
  public float splashScaleMin = 1.5f;
  public float splashScaleMax = 2f;
  private float state;
  public float fps = 30f;
  private float idleTimer;
  private float animTimer;
  private int animFrame;

  private void Start()
  {
    this.scaleModifier = Random.Range(this.scaleModifierMin, this.scaleModifierMax);
  }

  private void OnEnable()
  {
    this.rb2d.isKinematic = false;
    this.circleCollider.enabled = true;
    this.idleTimer = 0.0f;
    this.animTimer = 0.0f;
    this.spriteRenderer.sprite = this.sprites[0];
    this.animFrame = 1;
    this.state = 0.0f;
  }

  private void Update()
  {
    if ((double) this.state == 0.0)
    {
      this.FaceAngle();
      this.ProjectileSquash();
      this.idleTimer += Time.deltaTime;
      if ((double) this.idleTimer > 3.0)
        this.Impact();
    }
    if ((double) this.state != 1.0)
      return;
    this.animTimer += Time.deltaTime;
    if ((double) this.animTimer < 1.0 / (double) this.fps)
      return;
    this.animTimer = 0.0f;
    ++this.animFrame;
    if (this.animFrame > 6)
      this.gameObject.Recycle();
    else
      this.spriteRenderer.sprite = this.sprites[this.animFrame];
  }

  private void Impact()
  {
    float num = Random.Range(this.splashScaleMin, this.splashScaleMax);
    this.transform.localScale = (Vector3) new Vector2(num, num);
    this.circleCollider.enabled = false;
    this.rb2d.isKinematic = true;
    this.rb2d.velocity = new Vector2(0.0f, 0.0f);
    this.spriteRenderer.sprite = this.sprites[1];
    this.state = 1f;
  }

  private void FaceAngle()
  {
    Vector2 velocity = this.rb2d.velocity;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2(velocity.y, velocity.x) * 57.2957764f);
  }

  private void ProjectileSquash()
  {
    float num1 = (float) (1.0 - (double) this.rb2d.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    float num2 = (float) (1.0 + (double) this.rb2d.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    if ((double) num2 < (double) this.stretchMinX)
      num2 = this.stretchMinX;
    if ((double) num1 > (double) this.stretchMaxY)
      num1 = this.stretchMaxY;
    float y = num1 * this.scaleModifier;
    this.transform.localScale = new Vector3(num2 * this.scaleModifier, y, this.transform.localScale.z);
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    Collision2DUtils.Collision2DSafeContact safeContact = collision.GetSafeContact();
    float x = safeContact.Normal.x;
    float y = safeContact.Normal.y;
    if ((double) y == -1.0)
      this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, 180f);
    else if ((double) y == 1.0)
      this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, 0.0f);
    else if ((double) x == 1.0)
      this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, 270f);
    else if ((double) x == -1.0)
      this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, 90f);
    else
      this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, this.transform.localEulerAngles.z + 90f);
    this.Impact();
  }

  private void OnTriggerEnter2D()
  {
    this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, 0.0f);
    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y + 0.65f, this.transform.position.z);
    this.Impact();
  }
}
