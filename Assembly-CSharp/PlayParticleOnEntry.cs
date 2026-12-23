// Decompiled with JetBrains decompiler
// Type: PlayParticleOnEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class PlayParticleOnEntry : MonoBehaviour
{
  private ParticleSystem particle;

  private void Start()
  {
    this.particle = this.GetComponent<ParticleSystem>();
    if (!(bool) (Object) this.particle)
      return;
    this.particle.Stop();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!(bool) (Object) this.particle)
      return;
    this.particle.Play();
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (!(bool) (Object) this.particle)
      return;
    this.particle.Stop();
  }
}
