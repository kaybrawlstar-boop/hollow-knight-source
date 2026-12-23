// Decompiled with JetBrains decompiler
// Type: GrassWind
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class GrassWind : MonoBehaviour
{
  private Collider2D col;

  private void Awake() => this.col = this.GetComponent<Collider2D>();

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!(collision.tag == "Nail Attack"))
      return;
    GrassBehaviour componentInParent = this.GetComponentInParent<GrassBehaviour>();
    if (!(bool) (Object) componentInParent)
      return;
    this.StartCoroutine((IEnumerator) this.DelayReact(componentInParent, collision));
  }

  private IEnumerator DelayReact(GrassBehaviour behaviour, Collider2D collision)
  {
    yield return (object) null;
    behaviour.WindReact(collision);
  }
}
