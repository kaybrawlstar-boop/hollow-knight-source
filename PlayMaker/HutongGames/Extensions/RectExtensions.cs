// Decompiled with JetBrains decompiler
// Type: HutongGames.Extensions.RectExtensions
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using UnityEngine;

#nullable disable
namespace HutongGames.Extensions;

public static class RectExtensions
{
  public static bool Contains(this Rect rect, float x, float y)
  {
    return (double) x > (double) rect.xMin && (double) x < (double) rect.xMax && (double) y > (double) rect.yMin && (double) y < (double) rect.yMax;
  }

  public static bool Contains(this Rect rect1, Rect rect2)
  {
    return (double) rect1.xMin <= (double) rect2.xMin && (double) rect1.yMin <= (double) rect2.yMin && (double) rect1.xMax >= (double) rect2.xMax && (double) rect1.yMax >= (double) rect2.yMax;
  }

  public static bool IntersectsWith(this Rect rect1, Rect rect2)
  {
    return (double) rect2.xMin <= (double) rect1.xMax && (double) rect2.xMax >= (double) rect1.xMin && (double) rect2.yMin <= (double) rect1.yMax && (double) rect2.yMax >= (double) rect1.yMin;
  }

  public static Rect Union(this Rect rect1, Rect rect2)
  {
    return Rect.MinMaxRect(Mathf.Min(rect1.xMin, rect2.xMin), Mathf.Min(rect1.yMin, rect2.yMin), Mathf.Max(rect1.xMax, rect2.xMax), Mathf.Max(rect1.yMax, rect2.yMax));
  }

  public static Rect Scale(this Rect rect, float scale)
  {
    return new Rect(rect.x * scale, rect.y * scale, rect.width * scale, rect.height * scale);
  }

  public static Rect MinSize(this Rect rect, float minWidth, float minHeight)
  {
    return new Rect(rect.x, rect.y, Mathf.Max(rect.width, minWidth), Mathf.Max(rect.height, minHeight));
  }

  public static Rect MinSize(this Rect rect, Vector2 minSize)
  {
    return new Rect(rect.x, rect.y, Mathf.Max(rect.width, minSize.x), Mathf.Max(rect.height, minSize.y));
  }
}
