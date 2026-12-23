// Decompiled with JetBrains decompiler
// Type: CinematicFormatUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
public static class CinematicFormatUtils
{
  public static string GetExtension(CinematicFormats format)
  {
    switch (format)
    {
      case CinematicFormats.MP4_H264_720_60_AAC_48000:
      case CinematicFormats.MP4_H264_1080_Any_AAC_48000:
        return ".mp4";
      case CinematicFormats.WEBM_VP8_1080_Any_Vorbis_48000:
        return ".webm";
      default:
        return "";
    }
  }
}
