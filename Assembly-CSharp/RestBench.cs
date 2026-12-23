// Decompiled with JetBrains decompiler
// Type: RestBench
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RestBench : MonoBehaviour
{
  private HeroController heroCtrl;

  private void Start() => this.heroCtrl = HeroController.instance;

  private void OnTriggerEnter2D(Collider2D otherObject)
  {
    if (otherObject.gameObject.layer != 9)
      return;
    this.heroCtrl.NearBench(true);
  }

  private void OnTriggerExit2D(Collider2D otherObject)
  {
    if (otherObject.gameObject.layer != 9)
      return;
    this.heroCtrl.NearBench(false);
  }
}
