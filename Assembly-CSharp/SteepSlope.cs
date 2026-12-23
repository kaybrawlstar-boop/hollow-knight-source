// Decompiled with JetBrains decompiler
// Type: SteepSlope
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SteepSlope : MonoBehaviour
{
  public bool slideLeft;
  public bool slideRight;
  private HeroController hc;

  private void Start() => this.hc = HeroController.instance;

  private void OnCollisionStay2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
    component.velocity = new Vector2(component.velocity.x, -20f);
    if (!gameObject.CompareTag("Player"))
      return;
    this.hc.ResetHardLandingTimer();
    this.hc.CancelSuperDash();
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!collision.gameObject.CompareTag("Player"))
      return;
    if (this.slideLeft)
      this.hc.cState.slidingLeft = true;
    if (!this.slideRight)
      return;
    this.hc.cState.slidingRight = true;
  }

  private void OnCollisionExit2D(Collision2D collision)
  {
    if (!collision.gameObject.CompareTag("Player"))
      return;
    if (this.slideLeft)
      this.hc.cState.slidingLeft = false;
    if (!this.slideRight)
      return;
    this.hc.cState.slidingRight = false;
  }
}
