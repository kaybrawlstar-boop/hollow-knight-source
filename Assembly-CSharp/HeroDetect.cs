// Decompiled with JetBrains decompiler
// Type: HeroDetect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class HeroDetect : MonoBehaviour
{
  public event HeroDetect.ColliderEvent OnEnter;

  public event HeroDetect.ColliderEvent OnExit;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.OnEnter == null)
      return;
    this.OnEnter(collision);
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (this.OnExit == null)
      return;
    this.OnExit(collision);
  }

  public delegate void ColliderEvent(Collider2D collider);
}
