// Decompiled with JetBrains decompiler
// Type: DirectionUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class DirectionUtils
{
  public const int Right = 0;
  public const int Up = 1;
  public const int Left = 2;
  public const int Down = 3;

  public static int GetCardinalDirection(float degrees)
  {
    return DirectionUtils.NegSafeMod(Mathf.RoundToInt(degrees / 90f), 4);
  }

  public static int NegSafeMod(int val, int len) => (val % len + len) % len;

  public static int GetX(int cardinalDirection)
  {
    switch (cardinalDirection % 4)
    {
      case 0:
        return 1;
      case 2:
        return -1;
      default:
        return 0;
    }
  }

  public static int GetY(int cardinalDirection)
  {
    switch (cardinalDirection % 4)
    {
      case 1:
        return 1;
      case 3:
        return -1;
      default:
        return 0;
    }
  }
}
