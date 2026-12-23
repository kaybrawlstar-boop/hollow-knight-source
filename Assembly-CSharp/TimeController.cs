// Decompiled with JetBrains decompiler
// Type: TimeController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class TimeController
{
  private static float slowMotionTimeScale = 1f;
  private static float pauseTimeScale = 1f;
  private static float platformBackgroundTimeScale = 1f;
  private static float genericTimeScale = 1f;

  public static float SlowMotionTimeScale
  {
    get => TimeController.slowMotionTimeScale;
    set => TimeController.SetTimeScaleFactor(ref TimeController.slowMotionTimeScale, value);
  }

  public static float PauseTimeScale
  {
    get => TimeController.pauseTimeScale;
    set => TimeController.SetTimeScaleFactor(ref TimeController.pauseTimeScale, value);
  }

  public static float PlatformBackgroundTimeScale
  {
    get => TimeController.platformBackgroundTimeScale;
    set => TimeController.SetTimeScaleFactor(ref TimeController.platformBackgroundTimeScale, value);
  }

  public static float GenericTimeScale
  {
    get => TimeController.genericTimeScale;
    set => TimeController.SetTimeScaleFactor(ref TimeController.genericTimeScale, value);
  }

  private static void SetTimeScaleFactor(ref float field, float val)
  {
    if ((double) field == (double) val)
      return;
    field = val;
    float num = TimeController.slowMotionTimeScale * TimeController.pauseTimeScale * TimeController.platformBackgroundTimeScale * TimeController.genericTimeScale;
    if ((double) num < 0.0099999997764825821)
      num = 0.0f;
    Time.timeScale = num;
  }
}
