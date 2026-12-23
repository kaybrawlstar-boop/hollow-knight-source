// Decompiled with JetBrains decompiler
// Type: SpatterHoney
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SpatterHoney : MonoBehaviour
{
  public Rigidbody2D rb2d;
  public CircleCollider2D circleCollider;
  public SpriteRenderer spriteRenderer;
  private float stretchFactor = 1.4f;
  private float stretchMinX = 0.7f;
  private float stretchMaxY = 1.75f;
  private float scaleModifier;
  public float scaleModifierMin = 0.7f;
  public float scaleModifierMax = 1.3f;
  private float state;
  private float idleTimer;

  private void Start()
  {
    this.scaleModifier = Random.Range(this.scaleModifierMin, this.scaleModifierMax);
  }

  private void OnEnable()
  {
    this.rb2d.isKinematic = false;
    this.circleCollider.enabled = true;
    this.idleTimer = 0.0f;
  }

  private void Update()
  {
    this.FaceAngle();
    this.ProjectileSquash();
    this.idleTimer += Time.deltaTime;
    if ((double) this.idleTimer <= 3.0)
      return;
    this.Impact();
  }

  private void Impact()
  {
    if ((double) this.idleTimer <= 0.10000000149011612)
      return;
    this.gameObject.Recycle();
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

  private void OnCollisionEnter2D(Collision2D collision) => this.Impact();
}
