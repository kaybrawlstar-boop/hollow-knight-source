// Decompiled with JetBrains decompiler
// Type: InControl.DeadZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

public static class DeadZone
{
  public static Vector2 SeparateNotNormalized(
    float x,
    float y,
    float lowerDeadZone,
    float upperDeadZone)
  {
    float num = upperDeadZone - lowerDeadZone;
    return new Vector2((double) x >= 0.0 ? ((double) x >= (double) lowerDeadZone ? ((double) x <= (double) upperDeadZone ? (x - lowerDeadZone) / num : 1f) : 0.0f) : ((double) x <= -(double) lowerDeadZone ? ((double) x >= -(double) upperDeadZone ? (x + lowerDeadZone) / num : -1f) : 0.0f), (double) y >= 0.0 ? ((double) y >= (double) lowerDeadZone ? ((double) y <= (double) upperDeadZone ? (y - lowerDeadZone) / num : 1f) : 0.0f) : ((double) y <= -(double) lowerDeadZone ? ((double) y >= -(double) upperDeadZone ? (y + lowerDeadZone) / num : -1f) : 0.0f));
  }

  public static Vector2 Separate(float x, float y, float lowerDeadZone, float upperDeadZone)
  {
    float num1 = upperDeadZone - lowerDeadZone;
    float num2 = (double) x >= 0.0 ? ((double) x >= (double) lowerDeadZone ? ((double) x <= (double) upperDeadZone ? (x - lowerDeadZone) / num1 : 1f) : 0.0f) : ((double) x <= -(double) lowerDeadZone ? ((double) x >= -(double) upperDeadZone ? (x + lowerDeadZone) / num1 : -1f) : 0.0f);
    float num3 = (double) y >= 0.0 ? ((double) y >= (double) lowerDeadZone ? ((double) y <= (double) upperDeadZone ? (y - lowerDeadZone) / num1 : 1f) : 0.0f) : ((double) y <= -(double) lowerDeadZone ? ((double) y >= -(double) upperDeadZone ? (y + lowerDeadZone) / num1 : -1f) : 0.0f);
    float num4 = (float) Math.Sqrt((double) num2 * (double) num2 + (double) num3 * (double) num3);
    return (double) num4 < 9.9999997473787516E-06 ? Vector2.zero : new Vector2(num2 / num4, num3 / num4);
  }

  public static Vector2 Circular(float x, float y, float lowerDeadZone, float upperDeadZone)
  {
    float num = (float) Math.Sqrt((double) x * (double) x + (double) y * (double) y);
    if ((double) num < (double) lowerDeadZone || (double) num < 9.9999997473787516E-06)
      return Vector2.zero;
    Vector2 vector2 = new Vector2(x / num, y / num);
    return (double) num > (double) upperDeadZone ? vector2 : vector2 * (float) (((double) num - (double) lowerDeadZone) / ((double) upperDeadZone - (double) lowerDeadZone));
  }
}
