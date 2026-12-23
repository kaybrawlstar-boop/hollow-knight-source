// Decompiled with JetBrains decompiler
// Type: CinematicVideoPlayerConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CinematicVideoPlayerConfig
{
  private CinematicVideoReference videoReference;
  private MeshRenderer meshRenderer;
  private AudioSource audioSource;
  private CinematicVideoFaderStyles faderStyle;
  private float implicitVolume;

  public CinematicVideoReference VideoReference => this.videoReference;

  public MeshRenderer MeshRenderer => this.meshRenderer;

  public AudioSource AudioSource => this.audioSource;

  public CinematicVideoFaderStyles FaderStyle => this.faderStyle;

  public float ImplicitVolume => this.implicitVolume;

  public CinematicVideoPlayerConfig(
    CinematicVideoReference videoReference,
    MeshRenderer meshRenderer,
    AudioSource audioSource,
    CinematicVideoFaderStyles faderStyle,
    float implicitVolume)
  {
    this.videoReference = videoReference;
    this.meshRenderer = meshRenderer;
    this.audioSource = audioSource;
    this.faderStyle = faderStyle;
    this.implicitVolume = implicitVolume;
  }
}
