// Decompiled with JetBrains decompiler
// Type: DesktopCinematicVideoPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.IO;
using UnityEngine;

#nullable disable
public class DesktopCinematicVideoPlayer(CinematicVideoPlayerConfig config) : 
  EmbeddedCinematicVideoPlayer(config)
{
  protected override string GetAbsolutePath()
  {
    CinematicFormats format;
    switch (Application.platform)
    {
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
        format = CinematicFormats.MP4_H264_1080_Any_AAC_48000;
        break;
      default:
        format = CinematicFormats.WEBM_VP8_1080_Any_Vorbis_48000;
        break;
    }
    return Path.GetFullPath(Path.Combine(Application.streamingAssetsPath, this.Config.VideoReference.VideoFileName + CinematicFormatUtils.GetExtension(format)));
  }
}
