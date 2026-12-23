// Decompiled with JetBrains decompiler
// Type: HutongGames.Utility.ColorUtils
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using UnityEngine;

#nullable disable
namespace HutongGames.Utility;

public static class ColorUtils
{
  public static bool Approximately(Color color1, Color color2)
  {
    return Mathf.Approximately(color1.r, color2.r) && Mathf.Approximately(color1.g, color2.g) && Mathf.Approximately(color1.b, color2.b) && Mathf.Approximately(color1.a, color2.a);
  }

  public static Color FromIntRGBA(int r, int g, int b, int a)
  {
    return new Color((float) r / (float) byte.MaxValue, (float) g / (float) byte.MaxValue, (float) b / (float) byte.MaxValue, (float) a / (float) byte.MaxValue);
  }
}
