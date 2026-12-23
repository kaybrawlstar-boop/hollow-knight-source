// Decompiled with JetBrains decompiler
// Type: ParticleSystemAutoDestroy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ParticleSystemAutoDestroy : MonoBehaviour
{
  private ParticleSystem ps;
  private bool activated;

  public void Start() => this.ps = this.GetComponent<ParticleSystem>();

  public void Update()
  {
    if (!(bool) (Object) this.ps)
      return;
    if (this.ps.IsAlive())
      this.activated = true;
    if (this.ps.IsAlive() || !this.activated)
      return;
    Object.Destroy((Object) this.gameObject);
  }
}
