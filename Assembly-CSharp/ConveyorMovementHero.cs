// Decompiled with JetBrains decompiler
// Type: ConveyorMovementHero
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ConveyorMovementHero : MonoBehaviour
{
  private float xSpeed;
  private float ySpeed;
  private bool onConveyor;
  public bool gravityOff;
  private HeroController heroCon;

  private void Start() => this.heroCon = this.GetComponent<HeroController>();

  public void StartConveyorMove(float c_xSpeed, float c_ySpeed)
  {
    this.onConveyor = true;
    this.xSpeed = c_xSpeed;
    this.ySpeed = c_ySpeed;
  }

  public void StopConveyorMove()
  {
    this.onConveyor = false;
    if (!this.gravityOff)
      return;
    if (!this.heroCon.cState.superDashing)
      this.heroCon.AffectedByGravity(true);
    this.gravityOff = false;
  }

  private void LateUpdate()
  {
    if (!this.onConveyor)
      return;
    double xSpeed = (double) this.xSpeed;
    if ((double) this.ySpeed != 0.0 && (this.heroCon.cState.wallSliding || this.heroCon.cState.superDashOnWall))
    {
      if (this.heroCon.cState.superDashOnWall)
        this.GetComponent<Rigidbody2D>().velocity = (Vector2) new Vector3(0.0f, 0.0f);
      this.GetComponent<Rigidbody2D>().velocity = new Vector2(this.GetComponent<Rigidbody2D>().velocity.x, this.ySpeed);
      if (this.gravityOff)
        return;
      this.heroCon.AffectedByGravity(false);
      this.gravityOff = true;
    }
    else
    {
      if (!this.gravityOff || this.heroCon.cState.superDashing)
        return;
      this.heroCon.AffectedByGravity(true);
      this.gravityOff = false;
    }
  }
}
