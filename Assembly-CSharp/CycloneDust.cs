// Decompiled with JetBrains decompiler
// Type: CycloneDust
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CycloneDust : MonoBehaviour
{
  public float dustY;
  public ParticleSystem particle;
  private Transform parent;
  private bool playing;

  private void Start() => this.parent = this.transform.parent;

  private void OnEnable()
  {
    this.playing = false;
    this.particle.Stop();
  }

  private void Update()
  {
    if ((double) this.parent.position.y < (double) this.dustY)
    {
      if (this.playing)
        return;
      this.particle.Play();
      this.playing = true;
    }
    else
    {
      if (!this.playing)
        return;
      this.particle.Stop();
      this.playing = false;
    }
  }
}
