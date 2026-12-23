// Decompiled with JetBrains decompiler
// Type: CinematicVideoReference
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Video;

#nullable disable
[CreateAssetMenu(menuName = "Hollow Knight/Cinematic Video Reference", fileName = "CinematicVideoReference", order = 1000)]
public class CinematicVideoReference : ScriptableObject
{
  [SerializeField]
  private string videoAssetPath;
  [SerializeField]
  private string audioAssetPath;
  [SerializeField]
  private VideoClip embeddedVideoClip;

  public string VideoFileName => this.name;

  public string VideoAssetPath => this.videoAssetPath;

  public string AudioAssetPath => this.audioAssetPath;

  public VideoClip EmbeddedVideoClip => this.embeddedVideoClip;
}
