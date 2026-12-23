// Decompiled with JetBrains decompiler
// Type: ConveyorBelt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ConveyorBelt : MonoBehaviour
{
  public float speed;
  public bool vertical;

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if ((bool) (Object) collision.gameObject.GetComponent<ConveyorMovement>())
      collision.gameObject.GetComponent<ConveyorMovement>().StartConveyorMove(this.speed, 0.0f);
    if ((bool) (Object) collision.gameObject.GetComponent<DropCrystal>())
      collision.gameObject.GetComponent<DropCrystal>().StartConveyorMove(this.speed, 0.0f);
    if (!(bool) (Object) collision.gameObject.GetComponent<HeroController>())
      return;
    if (this.vertical)
    {
      collision.gameObject.GetComponent<ConveyorMovementHero>().StartConveyorMove(0.0f, this.speed);
      collision.gameObject.GetComponent<HeroController>().cState.onConveyorV = true;
    }
    else
    {
      collision.gameObject.GetComponent<HeroController>().SetConveyorSpeed(this.speed);
      collision.gameObject.GetComponent<HeroController>().cState.onConveyor = true;
    }
  }

  private void OnCollisionExit2D(Collision2D collision)
  {
    if ((bool) (Object) collision.gameObject.GetComponent<ConveyorMovement>())
      collision.gameObject.GetComponent<ConveyorMovement>().StopConveyorMove();
    if ((bool) (Object) collision.gameObject.GetComponent<DropCrystal>())
      collision.gameObject.GetComponent<DropCrystal>().StopConveyorMove();
    if (!(bool) (Object) collision.gameObject.GetComponent<HeroController>())
      return;
    collision.gameObject.GetComponent<ConveyorMovementHero>().StopConveyorMove();
    collision.gameObject.GetComponent<HeroController>().cState.onConveyor = false;
    collision.gameObject.GetComponent<HeroController>().cState.onConveyorV = false;
  }
}
