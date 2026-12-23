// Decompiled with JetBrains decompiler
// Type: IgnoreHeroCollision
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Collider2D))]
public class IgnoreHeroCollision : MonoBehaviour
{
  private void Start()
  {
    if (!(bool) (Object) HeroController.instance)
      return;
    if (HeroController.instance.isHeroInPosition)
    {
      this.Ignore();
    }
    else
    {
      HeroController.HeroInPosition temp = (HeroController.HeroInPosition) null;
      temp = (HeroController.HeroInPosition) (_param1 =>
      {
        this.Ignore();
        HeroController.instance.heroInPosition -= temp;
        temp = (HeroController.HeroInPosition) null;
      });
      HeroController.instance.heroInPosition += temp;
    }
  }

  private void Ignore()
  {
    Collider2D component1 = this.GetComponent<Collider2D>();
    foreach (Collider2D component2 in HeroController.instance.GetComponents<Collider2D>())
      Physics2D.IgnoreCollision(component1, component2);
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!(collision.gameObject.tag == "Player"))
      return;
    Physics2D.IgnoreCollision(collision.collider, collision.otherCollider);
  }
}
