// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_Math
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace TMPro;

public static class TMP_Math
{
  public const float FLOAT_MAX = 32768f;
  public const float FLOAT_MIN = -32768f;
  public const int INT_MAX = 2147483647 /*0x7FFFFFFF*/;
  public const int INT_MIN = -2147483647 /*0x80000001*/;

  public static bool Approximately(float a, float b)
  {
    return (double) b - 9.9999997473787516E-05 < (double) a && (double) a < (double) b + 9.9999997473787516E-05;
  }
}
