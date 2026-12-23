// Decompiled with JetBrains decompiler
// Type: KillOnContact
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class KillOnContact : MonoBehaviour
{
  private void OnCollisionEnter2D(Collision2D collision)
  {
    HealthManager component1 = collision.gameObject.GetComponent<HealthManager>();
    if ((bool) (Object) component1)
    {
      component1.Die(new float?(), AttackTypes.Generic, true);
    }
    else
    {
      GeoControl component2 = collision.gameObject.GetComponent<GeoControl>();
      if ((bool) (Object) component2)
      {
        component2.Disable(0.0f);
      }
      else
      {
        HeroController component3 = collision.gameObject.GetComponent<HeroController>();
        if (!(bool) (Object) component3)
          return;
        this.StartCoroutine((IEnumerator) component3.HazardRespawn());
      }
    }
  }
}
