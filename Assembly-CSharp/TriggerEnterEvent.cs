// Decompiled with JetBrains decompiler
// Type: TriggerEnterEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class TriggerEnterEvent : MonoBehaviour
{
  public bool waitForHeroInPosition;
  private bool active;

  public event TriggerEnterEvent.CollisionEvent OnTriggerEntered;

  public event TriggerEnterEvent.CollisionEvent OnTriggerExited;

  public event TriggerEnterEvent.CollisionEvent OnTriggerStayed;

  private void Start()
  {
    this.active = false;
    if (this.waitForHeroInPosition)
    {
      if (HeroController.instance.isHeroInPosition)
      {
        this.active = true;
      }
      else
      {
        HeroController.HeroInPosition temp = (HeroController.HeroInPosition) null;
        temp = (HeroController.HeroInPosition) (forceDirect =>
        {
          this.active = true;
          HeroController.instance.heroInPosition -= temp;
        });
        HeroController.instance.heroInPosition += temp;
      }
    }
    else
      this.active = true;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.active || this.OnTriggerEntered == null)
      return;
    this.OnTriggerEntered(collision, this.gameObject);
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (!this.active || this.OnTriggerExited == null)
      return;
    this.OnTriggerExited(collision, this.gameObject);
  }

  private void OnTriggerStay2D(Collider2D collision)
  {
    if (!this.active || this.OnTriggerStayed == null)
      return;
    this.OnTriggerStayed(collision, this.gameObject);
  }

  public delegate void CollisionEvent(Collider2D collider, GameObject sender);
}
