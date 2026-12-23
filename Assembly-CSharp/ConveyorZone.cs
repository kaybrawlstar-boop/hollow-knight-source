// Decompiled with JetBrains decompiler
// Type: ConveyorZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ConveyorZone : MonoBehaviour
{
  public float speed;
  public bool vertical;
  private bool activated = true;

  private void Start()
  {
    if (!(bool) (Object) HeroController.instance)
      return;
    this.activated = false;
    HeroController.HeroInPosition temp = (HeroController.HeroInPosition) null;
    temp = (HeroController.HeroInPosition) (b =>
    {
      this.activated = true;
      HeroController.instance.heroInPosition -= temp;
    });
    HeroController.instance.heroInPosition += temp;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.activated)
      return;
    if ((bool) (Object) collision.gameObject.GetComponent<ConveyorMovement>())
      collision.gameObject.GetComponent<ConveyorMovement>().StartConveyorMove(this.speed, 0.0f);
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
      collision.gameObject.GetComponent<HeroController>().cState.inConveyorZone = true;
    }
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (!this.activated)
      return;
    if ((bool) (Object) collision.gameObject.GetComponent<ConveyorMovement>())
      collision.gameObject.GetComponent<ConveyorMovement>().StopConveyorMove();
    if (!(bool) (Object) collision.gameObject.GetComponent<HeroController>())
      return;
    collision.gameObject.GetComponent<ConveyorMovementHero>().StopConveyorMove();
    collision.gameObject.GetComponent<HeroController>().cState.inConveyorZone = false;
    collision.gameObject.GetComponent<HeroController>().cState.onConveyorV = false;
  }
}
