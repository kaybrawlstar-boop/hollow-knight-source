// Decompiled with JetBrains decompiler
// Type: DropCrystal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DropCrystal : MonoBehaviour
{
  public float bounceFactor;
  public float speedThreshold = 1f;
  private float speed;
  private float animTimer;
  private Vector2 velocity;
  private Vector2 lastPos;
  private Rigidbody2D rb;
  private int chooser;
  private bool bouncing = true;
  private int stepCounter;
  private float xSpeed;
  private float ySpeed;
  private bool onConveyor;
  private Vector3 startPos;

  private void Start()
  {
    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, Random.Range(-0.01f, 0.01f));
    float num = Random.Range(0.4f, 1f);
    this.transform.localScale = new Vector3(num, num, num);
    this.startPos = this.transform.position;
    this.rb = this.GetComponent<Rigidbody2D>();
  }

  public void OnEnable()
  {
    this.onConveyor = false;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Random.Range(0.0f, 360f));
  }

  private void FixedUpdate()
  {
    if (this.stepCounter >= 10)
    {
      Vector2 vector2 = new Vector2(this.transform.position.x, this.transform.position.y);
      this.velocity = vector2 - this.lastPos;
      this.lastPos = vector2;
      this.speed = this.rb.velocity.magnitude;
      if ((double) this.transform.position.y < 4.0)
      {
        this.transform.position = this.startPos;
        this.rb.velocity = new Vector2(0.0f, 0.0f);
      }
      this.stepCounter = 0;
    }
    else
      ++this.stepCounter;
  }

  private void OnCollisionEnter2D(Collision2D col)
  {
    if ((double) this.speed <= (double) this.speedThreshold)
      return;
    Vector3 normalized = Vector3.Reflect((Vector3) this.velocity.normalized, (Vector3) col.GetSafeContact().Normal).normalized;
    this.rb.velocity = new Vector2(normalized.x, normalized.y) * (this.speed * (this.bounceFactor * Random.Range(0.8f, 1.2f)));
  }

  private void LateUpdate()
  {
    if (!this.onConveyor || (double) this.xSpeed == 0.0)
      return;
    this.transform.position = new Vector3(this.transform.position.x + this.xSpeed * Time.deltaTime, this.transform.position.y, this.transform.position.z);
  }

  public void StartConveyorMove(float c_xSpeed, float c_ySpeed)
  {
    this.onConveyor = true;
    this.xSpeed = c_xSpeed;
    this.ySpeed = c_ySpeed;
  }

  public void StopConveyorMove() => this.onConveyor = false;
}
