// Decompiled with JetBrains decompiler
// Type: IdleBuzzing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
public class IdleBuzzing : MonoBehaviour
{
  private Rigidbody2D body;
  [SerializeField]
  private float waitMin;
  [SerializeField]
  private float waitMax;
  [SerializeField]
  private float speedMax;
  [SerializeField]
  private float accelerationMax;
  [SerializeField]
  private float roamingRange;
  [SerializeField]
  private float dampener;
  private Vector2 start2D;
  private Vector2 acceleration2D;
  private float waitTimer;
  private const float InspectorAccelerationConstant = 2000f;

  protected void Reset()
  {
    this.waitMin = 0.75f;
    this.waitMax = 1f;
    this.speedMax = 1.75f;
    this.accelerationMax = 15f;
    this.roamingRange = 1f;
    this.dampener = 1.125f;
  }

  protected void Awake() => this.body = this.GetComponent<Rigidbody2D>();

  protected void Start()
  {
    this.start2D = this.body.position;
    this.acceleration2D = Vector2.zero;
    this.Buzz(0.0f);
  }

  protected void FixedUpdate() => this.Buzz(Time.deltaTime);

  private void Buzz(float deltaTime)
  {
    Vector2 position = this.body.position;
    Vector2 velocity = this.body.velocity;
    bool flag;
    if ((double) this.waitTimer <= 0.0)
    {
      flag = true;
      this.waitTimer = Random.Range(this.waitMin, this.waitMax);
    }
    else
    {
      this.waitTimer -= deltaTime;
      flag = false;
    }
    for (int index = 0; index < 2; ++index)
    {
      float num1 = velocity[index];
      float num2 = this.start2D[index];
      float f = position[index] - num2;
      float num3 = this.acceleration2D[index];
      if (flag)
        num3 = ((double) Mathf.Abs(f) <= (double) this.roamingRange ? Random.Range(-this.accelerationMax, this.accelerationMax) : -Mathf.Sign(f) * this.accelerationMax) / 2000f;
      else if ((double) Mathf.Abs(f) > (double) this.roamingRange && (double) f > 0.0 == (double) num1 > 0.0)
      {
        num3 = (float) ((double) this.accelerationMax * -(double) Mathf.Sign(f) / 2000.0);
        num1 /= this.dampener;
        this.waitTimer = Random.Range(this.waitMin, this.waitMax);
      }
      float num4 = Mathf.Clamp(num1 + num3, -this.speedMax, this.speedMax);
      velocity[index] = num4;
      this.acceleration2D[index] = num3;
    }
    this.body.velocity = velocity;
  }
}
