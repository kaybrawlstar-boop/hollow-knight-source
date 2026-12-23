// Decompiled with JetBrains decompiler
// Type: BrokenVesselGlob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BrokenVesselGlob : MonoBehaviour
{
  public ParticleSystem gasParticle;
  public Rigidbody2D rb;
  private float timer;
  private Vector2 force = new Vector2(0.0f, 25f);
  private float stretchFactor = 2f;
  private float stretchMinX = 1f;
  private float stretchMaxY = 2f;
  private float scaleModifier = 2f;
  private float scaleModifierMin = 2f;
  private float scaleModifierMax = 2f;

  private void OnEnable()
  {
    this.transform.localScale = new Vector3(2f, 2f, 2f);
    this.gasParticle.Play();
    this.rb.velocity = (Vector2) new Vector3(this.rb.velocity.x, -17.5f);
    this.timer = 5f;
  }

  private void Update()
  {
    this.FaceAngle();
    this.ProjectileSquash();
    if ((double) this.timer >= 0.0)
      this.timer -= Time.deltaTime;
    else
      this.gameObject.Recycle();
  }

  private void FixedUpdate() => this.rb.AddForce(this.force);

  private void FaceAngle()
  {
    Vector2 velocity = this.rb.velocity;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2(velocity.y, velocity.x) * 57.2957764f);
  }

  private void ProjectileSquash()
  {
    float num1 = (float) (1.0 - (double) this.rb.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    float num2 = (float) (1.0 + (double) this.rb.velocity.magnitude * (double) this.stretchFactor * 0.0099999997764825821);
    if ((double) num2 < (double) this.stretchMinX)
      num2 = this.stretchMinX;
    if ((double) num1 > (double) this.stretchMaxY)
      num1 = this.stretchMaxY;
    float y = num1 * this.scaleModifier;
    this.transform.localScale = new Vector3(num2 * this.scaleModifier, y, this.transform.localScale.z);
  }
}
