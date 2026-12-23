// Decompiled with JetBrains decompiler
// Type: TMPro.TMPro_ExtensionMethods
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TMPro;

public static class TMPro_ExtensionMethods
{
  public static string ArrayToString(this char[] chars)
  {
    string empty = string.Empty;
    for (int index = 0; index < chars.Length && chars[index] != char.MinValue; ++index)
      empty += chars[index].ToString();
    return empty;
  }

  public static int FindInstanceID<T>(this List<T> list, T target) where T : Object
  {
    int instanceId = target.GetInstanceID();
    for (int index = 0; index < list.Count; ++index)
    {
      if (list[index].GetInstanceID() == instanceId)
        return index;
    }
    return -1;
  }

  public static bool Compare(this Color32 a, Color32 b)
  {
    return (int) a.r == (int) b.r && (int) a.g == (int) b.g && (int) a.b == (int) b.b && (int) a.a == (int) b.a;
  }

  public static bool CompareRGB(this Color32 a, Color32 b)
  {
    return (int) a.r == (int) b.r && (int) a.g == (int) b.g && (int) a.b == (int) b.b;
  }

  public static bool Compare(this Color a, Color b)
  {
    return (double) a.r == (double) b.r && (double) a.g == (double) b.g && (double) a.b == (double) b.b && (double) a.a == (double) b.a;
  }

  public static bool CompareRGB(this Color a, Color b)
  {
    return (double) a.r == (double) b.r && (double) a.g == (double) b.g && (double) a.b == (double) b.b;
  }

  public static Color32 Multiply(this Color32 c1, Color32 c2)
  {
    int r = (int) (byte) ((double) c1.r / (double) byte.MaxValue * ((double) c2.r / (double) byte.MaxValue) * (double) byte.MaxValue);
    byte num1 = (byte) ((double) c1.g / (double) byte.MaxValue * ((double) c2.g / (double) byte.MaxValue) * (double) byte.MaxValue);
    byte num2 = (byte) ((double) c1.b / (double) byte.MaxValue * ((double) c2.b / (double) byte.MaxValue) * (double) byte.MaxValue);
    byte num3 = (byte) ((double) c1.a / (double) byte.MaxValue * ((double) c2.a / (double) byte.MaxValue) * (double) byte.MaxValue);
    int g = (int) num1;
    int b = (int) num2;
    int a = (int) num3;
    return new Color32((byte) r, (byte) g, (byte) b, (byte) a);
  }

  public static Color32 Tint(this Color32 c1, Color32 c2)
  {
    int r = (int) (byte) ((double) c1.r / (double) byte.MaxValue * ((double) c2.r / (double) byte.MaxValue) * (double) byte.MaxValue);
    byte num1 = (byte) ((double) c1.g / (double) byte.MaxValue * ((double) c2.g / (double) byte.MaxValue) * (double) byte.MaxValue);
    byte num2 = (byte) ((double) c1.b / (double) byte.MaxValue * ((double) c2.b / (double) byte.MaxValue) * (double) byte.MaxValue);
    byte num3 = (byte) ((double) c1.a / (double) byte.MaxValue * ((double) c2.a / (double) byte.MaxValue) * (double) byte.MaxValue);
    int g = (int) num1;
    int b = (int) num2;
    int a = (int) num3;
    return new Color32((byte) r, (byte) g, (byte) b, (byte) a);
  }

  public static Color32 Tint(this Color32 c1, float tint)
  {
    int r = (int) (byte) Mathf.Clamp((float) ((double) c1.r / (double) byte.MaxValue * (double) tint * (double) byte.MaxValue), 0.0f, (float) byte.MaxValue);
    byte num1 = (byte) Mathf.Clamp((float) ((double) c1.g / (double) byte.MaxValue * (double) tint * (double) byte.MaxValue), 0.0f, (float) byte.MaxValue);
    byte num2 = (byte) Mathf.Clamp((float) ((double) c1.b / (double) byte.MaxValue * (double) tint * (double) byte.MaxValue), 0.0f, (float) byte.MaxValue);
    byte num3 = (byte) Mathf.Clamp((float) ((double) c1.a / (double) byte.MaxValue * (double) tint * (double) byte.MaxValue), 0.0f, (float) byte.MaxValue);
    int g = (int) num1;
    int b = (int) num2;
    int a = (int) num3;
    return new Color32((byte) r, (byte) g, (byte) b, (byte) a);
  }

  public static bool Compare(this Vector3 v1, Vector3 v2, int accuracy)
  {
    int num1 = (int) ((double) v1.x * (double) accuracy) == (int) ((double) v2.x * (double) accuracy) ? 1 : 0;
    bool flag1 = (int) ((double) v1.y * (double) accuracy) == (int) ((double) v2.y * (double) accuracy);
    bool flag2 = (int) ((double) v1.z * (double) accuracy) == (int) ((double) v2.z * (double) accuracy);
    int num2 = flag1 ? 1 : 0;
    return (num1 & num2 & (flag2 ? 1 : 0)) != 0;
  }

  public static bool Compare(this Quaternion q1, Quaternion q2, int accuracy)
  {
    int num1 = (int) ((double) q1.x * (double) accuracy) == (int) ((double) q2.x * (double) accuracy) ? 1 : 0;
    bool flag1 = (int) ((double) q1.y * (double) accuracy) == (int) ((double) q2.y * (double) accuracy);
    bool flag2 = (int) ((double) q1.z * (double) accuracy) == (int) ((double) q2.z * (double) accuracy);
    bool flag3 = (int) ((double) q1.w * (double) accuracy) == (int) ((double) q2.w * (double) accuracy);
    int num2 = flag1 ? 1 : 0;
    return (num1 & num2 & (flag2 ? 1 : 0) & (flag3 ? 1 : 0)) != 0;
  }
}
