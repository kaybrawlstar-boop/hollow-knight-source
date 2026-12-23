// Decompiled with JetBrains decompiler
// Type: HeroPlatformStick
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class HeroPlatformStick : MonoBehaviour
{
  private void OnCollisionEnter2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    if (gameObject.layer != 9)
      return;
    HeroController component1 = gameObject.GetComponent<HeroController>();
    if ((Object) component1 != (Object) null)
      component1.SetHeroParent(this.transform);
    else
      gameObject.transform.SetParent(this.transform);
    Rigidbody2D component2 = gameObject.GetComponent<Rigidbody2D>();
    if (!((Object) component2 != (Object) null))
      return;
    component2.interpolation = RigidbodyInterpolation2D.None;
  }

  private void OnCollisionExit2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    if (gameObject.layer != 9)
      return;
    HeroController component1 = gameObject.GetComponent<HeroController>();
    if ((Object) component1 != (Object) null)
      component1.SetHeroParent((Transform) null);
    else
      gameObject.transform.SetParent((Transform) null);
    Rigidbody2D component2 = gameObject.GetComponent<Rigidbody2D>();
    if (!((Object) component2 != (Object) null))
      return;
    component2.interpolation = RigidbodyInterpolation2D.Interpolate;
  }
}
