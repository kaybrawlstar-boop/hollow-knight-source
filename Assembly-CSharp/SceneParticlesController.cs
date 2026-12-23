// Decompiled with JetBrains decompiler
// Type: SceneParticlesController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
public class SceneParticlesController : MonoBehaviour
{
  public SceneParticles defaultParticles;
  public SceneParticles[] sceneParticles;
  private GameManager gm;
  private SceneManager sm;
  private GameCameras gc;
  private bool foundMatch;
  private MapZone sceneParticleZoneType;

  public void SceneInit() => this.BeginScene();

  public void EnableParticles()
  {
    this.foundMatch = false;
    this.sceneParticleZoneType = this.sm.overrideParticlesWith != MapZone.NONE ? this.sm.overrideParticlesWith : this.sm.mapZone;
    for (int index = 0; index < this.sceneParticles.Length; ++index)
    {
      if (this.sceneParticles[index].mapZone == this.sceneParticleZoneType)
      {
        if ((Object) this.sceneParticles[index].particleObject != (Object) null)
        {
          this.foundMatch = true;
          this.sceneParticles[index].particleObject.gameObject.SetActive(true);
        }
        else
          Debug.LogError((object) $"Trying to enable Particle Object for MapZone: {this.sceneParticleZoneType.ToString()} but Particle Object is not set.");
      }
      else if ((Object) this.sceneParticles[index].particleObject != (Object) null)
        this.sceneParticles[index].particleObject.gameObject.SetActive(false);
      else
        Debug.LogError((object) $"Trying to disable Particle Object for MapZone: {this.sceneParticleZoneType.ToString()} but Particle Object is not set.");
    }
    if (!this.foundMatch)
    {
      if ((Object) this.defaultParticles.particleObject != (Object) null)
        this.defaultParticles.particleObject.gameObject.SetActive(true);
      else
        Debug.LogError((object) "Trying to enable Default Particle Object but Default Particle Object is not set.");
    }
    else if ((Object) this.defaultParticles.particleObject != (Object) null)
      this.defaultParticles.particleObject.gameObject.SetActive(false);
    else
      Debug.LogError((object) "Trying to disable Default Particle Object but Default Particle Object is not set.");
  }

  public void DisableParticles()
  {
    for (int index = 0; index < this.sceneParticles.Length; ++index)
    {
      if ((Object) this.sceneParticles[index].particleObject != (Object) null)
        this.sceneParticles[index].particleObject.gameObject.SetActive(false);
      else
        Debug.LogError((object) $"Trying to disable Particle Object for MapZone: {this.sceneParticleZoneType.ToString()} but Particle Object is not set.");
    }
    if ((Object) this.defaultParticles.particleObject != (Object) null)
      this.defaultParticles.particleObject.gameObject.SetActive(false);
    else
      Debug.LogError((object) "Trying to disable Default Particle Object but Default Particle Object is not set.");
  }

  private void BeginScene()
  {
    this.gm = GameManager.instance;
    this.sm = this.gm.sm;
    if ((Object) this.sm == (Object) null)
      this.sm = Object.FindObjectOfType<SceneManager>();
    this.gc = GameCameras.instance;
    if (this.gm.IsGameplayScene() && !this.gm.IsCinematicScene())
    {
      if (!this.sm.noParticles)
        this.EnableParticles();
      else
        this.DisableParticles();
    }
    else
      this.DisableParticles();
  }
}
