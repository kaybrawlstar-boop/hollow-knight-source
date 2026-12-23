// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_VertexDataUpdateFlags
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace TMPro;

public enum TMP_VertexDataUpdateFlags
{
  None = 0,
  Vertices = 1,
  Uv0 = 2,
  Uv2 = 4,
  Uv4 = 8,
  Colors32 = 16, // 0x00000010
  All = 255, // 0x000000FF
}
