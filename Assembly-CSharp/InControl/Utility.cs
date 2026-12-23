// Decompiled with JetBrains decompiler
// Type: InControl.Utility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace InControl;

public static class Utility
{
  public const float Epsilon = 1E-07f;
  private static readonly Vector2[] circleVertexList = new Vector2[25]
  {
    new Vector2(0.0f, 1f),
    new Vector2(0.2588f, 0.9659f),
    new Vector2(0.5f, 0.866f),
    new Vector2(0.7071f, 0.7071f),
    new Vector2(0.866f, 0.5f),
    new Vector2(0.9659f, 0.2588f),
    new Vector2(1f, 0.0f),
    new Vector2(0.9659f, -0.2588f),
    new Vector2(0.866f, -0.5f),
    new Vector2(0.7071f, -0.7071f),
    new Vector2(0.5f, -0.866f),
    new Vector2(0.2588f, -0.9659f),
    new Vector2(0.0f, -1f),
    new Vector2(-0.2588f, -0.9659f),
    new Vector2(-0.5f, -0.866f),
    new Vector2(-0.7071f, -0.7071f),
    new Vector2(-0.866f, -0.5f),
    new Vector2(-0.9659f, -0.2588f),
    new Vector2(-1f, -0.0f),
    new Vector2(-0.9659f, 0.2588f),
    new Vector2(-0.866f, 0.5f),
    new Vector2(-0.7071f, 0.7071f),
    new Vector2(-0.5f, 0.866f),
    new Vector2(-0.2588f, 0.9659f),
    new Vector2(0.0f, 1f)
  };

  public static void DrawCircleGizmo(Vector2 center, float radius)
  {
    Vector2 from = Utility.circleVertexList[0] * radius + center;
    int length = Utility.circleVertexList.Length;
    for (int index = 1; index < length; ++index)
      Gizmos.DrawLine((Vector3) from, (Vector3) (from = Utility.circleVertexList[index] * radius + center));
  }

  public static void DrawCircleGizmo(Vector2 center, float radius, Color color)
  {
    Gizmos.color = color;
    Utility.DrawCircleGizmo(center, radius);
  }

  public static void DrawOvalGizmo(Vector2 center, Vector2 size)
  {
    Vector2 b = size / 2f;
    Vector2 from = Vector2.Scale(Utility.circleVertexList[0], b) + center;
    int length = Utility.circleVertexList.Length;
    for (int index = 1; index < length; ++index)
      Gizmos.DrawLine((Vector3) from, (Vector3) (from = Vector2.Scale(Utility.circleVertexList[index], b) + center));
  }

  public static void DrawOvalGizmo(Vector2 center, Vector2 size, Color color)
  {
    Gizmos.color = color;
    Utility.DrawOvalGizmo(center, size);
  }

  public static void DrawRectGizmo(Rect rect)
  {
    Vector3 vector3_1 = new Vector3(rect.xMin, rect.yMin);
    Vector3 vector3_2 = new Vector3(rect.xMax, rect.yMin);
    Vector3 vector3_3 = new Vector3(rect.xMax, rect.yMax);
    Vector3 vector3_4 = new Vector3(rect.xMin, rect.yMax);
    Gizmos.DrawLine(vector3_1, vector3_2);
    Gizmos.DrawLine(vector3_2, vector3_3);
    Gizmos.DrawLine(vector3_3, vector3_4);
    Gizmos.DrawLine(vector3_4, vector3_1);
  }

  public static void DrawRectGizmo(Rect rect, Color color)
  {
    Gizmos.color = color;
    Utility.DrawRectGizmo(rect);
  }

  public static void DrawRectGizmo(Vector2 center, Vector2 size)
  {
    float num1 = size.x / 2f;
    float num2 = size.y / 2f;
    Vector3 vector3_1 = new Vector3(center.x - num1, center.y - num2);
    Vector3 vector3_2 = new Vector3(center.x + num1, center.y - num2);
    Vector3 vector3_3 = new Vector3(center.x + num1, center.y + num2);
    Vector3 vector3_4 = new Vector3(center.x - num1, center.y + num2);
    Gizmos.DrawLine(vector3_1, vector3_2);
    Gizmos.DrawLine(vector3_2, vector3_3);
    Gizmos.DrawLine(vector3_3, vector3_4);
    Gizmos.DrawLine(vector3_4, vector3_1);
  }

  public static void DrawRectGizmo(Vector2 center, Vector2 size, Color color)
  {
    Gizmos.color = color;
    Utility.DrawRectGizmo(center, size);
  }

  public static bool GameObjectIsCulledOnCurrentCamera(GameObject gameObject)
  {
    return (Camera.current.cullingMask & 1 << gameObject.layer) == 0;
  }

  public static Color MoveColorTowards(Color color0, Color color1, float maxDelta)
  {
    double r = (double) Mathf.MoveTowards(color0.r, color1.r, maxDelta);
    float num1 = Mathf.MoveTowards(color0.g, color1.g, maxDelta);
    float num2 = Mathf.MoveTowards(color0.b, color1.b, maxDelta);
    float num3 = Mathf.MoveTowards(color0.a, color1.a, maxDelta);
    double g = (double) num1;
    double b = (double) num2;
    double a = (double) num3;
    return new Color((float) r, (float) g, (float) b, (float) a);
  }

  public static float ApplyDeadZone(float value, float lowerDeadZone, float upperDeadZone)
  {
    float num = upperDeadZone - lowerDeadZone;
    if ((double) value < 0.0)
    {
      if ((double) value > -(double) lowerDeadZone)
        return 0.0f;
      return (double) value < -(double) upperDeadZone ? -1f : (value + lowerDeadZone) / num;
    }
    if ((double) value < (double) lowerDeadZone)
      return 0.0f;
    return (double) value > (double) upperDeadZone ? 1f : (value - lowerDeadZone) / num;
  }

  public static float ApplySmoothing(
    float thisValue,
    float lastValue,
    float deltaTime,
    float sensitivity)
  {
    if (Utility.Approximately(sensitivity, 1f))
      return thisValue;
    float maxDelta = (float) ((double) deltaTime * (double) sensitivity * 100.0);
    if (Utility.IsNotZero(thisValue) && Utility.Sign(lastValue) != Utility.Sign(thisValue))
      lastValue = 0.0f;
    return Mathf.MoveTowards(lastValue, thisValue, maxDelta);
  }

  public static float ApplySnapping(float value, float threshold)
  {
    if ((double) value < -(double) threshold)
      return -1f;
    return (double) value > (double) threshold ? 1f : 0.0f;
  }

  internal static bool TargetIsButton(InputControlType target)
  {
    if (target >= InputControlType.Action1 && target <= InputControlType.Action12)
      return true;
    return target >= InputControlType.Button0 && target <= InputControlType.Button19;
  }

  internal static bool TargetIsStandard(InputControlType target)
  {
    if (target >= InputControlType.LeftStickUp && target <= InputControlType.Action12)
      return true;
    return target >= InputControlType.Command && target <= InputControlType.DPadY;
  }

  internal static bool TargetIsAlias(InputControlType target)
  {
    return target >= InputControlType.Command && target <= InputControlType.RightCommand;
  }

  public static string ReadFromFile(string path)
  {
    StreamReader streamReader = new StreamReader(path);
    string end = streamReader.ReadToEnd();
    streamReader.Close();
    return end;
  }

  public static void WriteToFile(string path, string data)
  {
    StreamWriter streamWriter = new StreamWriter(path);
    streamWriter.Write(data);
    streamWriter.Flush();
    streamWriter.Close();
  }

  public static float Abs(float value) => (double) value >= 0.0 ? value : -value;

  public static bool Approximately(float v1, float v2)
  {
    float num = v1 - v2;
    return (double) num >= -1.0000000116860974E-07 && (double) num <= 1.0000000116860974E-07;
  }

  public static bool Approximately(Vector2 v1, Vector2 v2)
  {
    return Utility.Approximately(v1.x, v2.x) && Utility.Approximately(v1.y, v2.y);
  }

  public static bool IsNotZero(float value)
  {
    return (double) value < -1.0000000116860974E-07 || (double) value > 1.0000000116860974E-07;
  }

  public static bool IsZero(float value)
  {
    return (double) value >= -1.0000000116860974E-07 && (double) value <= 1.0000000116860974E-07;
  }

  public static int Sign(float f) => (double) f >= 0.0 ? 1 : -1;

  public static bool AbsoluteIsOverThreshold(float value, float threshold)
  {
    return (double) value < -(double) threshold || (double) value > (double) threshold;
  }

  public static float NormalizeAngle(float angle)
  {
    while ((double) angle < 0.0)
      angle += 360f;
    while ((double) angle > 360.0)
      angle -= 360f;
    return angle;
  }

  public static float VectorToAngle(Vector2 vector)
  {
    return Utility.IsZero(vector.x) && Utility.IsZero(vector.y) ? 0.0f : Utility.NormalizeAngle(Mathf.Atan2(vector.x, vector.y) * 57.29578f);
  }

  public static float Min(float v0, float v1) => (double) v0 < (double) v1 ? v0 : v1;

  public static float Max(float v0, float v1) => (double) v0 > (double) v1 ? v0 : v1;

  public static float Min(float v0, float v1, float v2, float v3)
  {
    float num1 = (double) v0 >= (double) v1 ? v1 : v0;
    float num2 = (double) v2 >= (double) v3 ? v3 : v2;
    return (double) num1 < (double) num2 ? num1 : num2;
  }

  public static float Max(float v0, float v1, float v2, float v3)
  {
    float num1 = (double) v0 <= (double) v1 ? v1 : v0;
    float num2 = (double) v2 <= (double) v3 ? v3 : v2;
    return (double) num1 > (double) num2 ? num1 : num2;
  }

  internal static float ValueFromSides(float negativeSide, float positiveSide)
  {
    float v1 = Utility.Abs(negativeSide);
    float v2 = Utility.Abs(positiveSide);
    if (Utility.Approximately(v1, v2))
      return 0.0f;
    return (double) v1 <= (double) v2 ? v2 : -v1;
  }

  internal static float ValueFromSides(float negativeSide, float positiveSide, bool invertSides)
  {
    return invertSides ? Utility.ValueFromSides(positiveSide, negativeSide) : Utility.ValueFromSides(negativeSide, positiveSide);
  }

  public static void ArrayResize<T>(ref T[] array, int capacity)
  {
    if (array != null && capacity <= array.Length)
      return;
    Array.Resize<T>(ref array, Utility.NextPowerOfTwo(capacity));
  }

  public static void ArrayExpand<T>(ref T[] array, int capacity)
  {
    if (array != null && capacity <= array.Length)
      return;
    array = new T[Utility.NextPowerOfTwo(capacity)];
  }

  public static void ArrayAppend<T>(ref T[] array, T item)
  {
    if (array == null)
    {
      array = new T[1];
      array[0] = item;
    }
    else
    {
      Array.Resize<T>(ref array, array.Length + 1);
      array[array.Length - 1] = item;
    }
  }

  public static void ArrayAppend<T>(ref T[] array, T[] items)
  {
    if (array == null)
    {
      array = new T[items.Length];
      Array.Copy((Array) items, (Array) array, items.Length);
    }
    else
    {
      Array.Resize<T>(ref array, array.Length + items.Length);
      Array.ConstrainedCopy((Array) items, 0, (Array) array, array.Length - items.Length, items.Length);
    }
  }

  public static int NextPowerOfTwo(int value)
  {
    if (value <= 0)
      return 0;
    --value;
    value |= value >> 1;
    value |= value >> 2;
    value |= value >> 4;
    value |= value >> 8;
    value |= value >> 16 /*0x10*/;
    ++value;
    return value;
  }

  internal static bool Is32Bit => IntPtr.Size == 4;

  internal static bool Is64Bit => IntPtr.Size == 8;

  public static string GetPlatformName(bool uppercase = true)
  {
    string windowsVersion = Utility.GetWindowsVersion();
    return !uppercase ? windowsVersion : windowsVersion.ToUpper();
  }

  private static string GetHumanUnderstandableWindowsVersion()
  {
    Version version = Environment.OSVersion.Version;
    if (version.Major == 6)
    {
      switch (version.Minor)
      {
        case 1:
          return "7";
        case 2:
          return "8";
        case 3:
          return "8.1";
        default:
          return "Vista";
      }
    }
    else
    {
      if (version.Major != 5)
        return version.Major.ToString();
      switch (version.Minor)
      {
        case 1:
        case 2:
          return "XP";
        default:
          return "2000";
      }
    }
  }

  public static string GetWindowsVersion()
  {
    return $"Windows {Utility.GetHumanUnderstandableWindowsVersion()} {(Utility.Is32Bit ? "32Bit" : "64Bit")} Build {Utility.GetSystemBuildNumber().ToString()}";
  }

  public static int GetSystemBuildNumber() => Environment.OSVersion.Version.Build;

  public static void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

  internal static string PluginFileExtension() => ".dll";
}
