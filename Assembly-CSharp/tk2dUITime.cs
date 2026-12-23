// Decompiled with JetBrains decompiler
// Type: tk2dUITime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class tk2dUITime
{
  private static double lastRealTime = 0.0;
  private static float _deltaTime = 0.0166666675f;

  public static float deltaTime => tk2dUITime._deltaTime;

  public static void Init()
  {
    tk2dUITime.lastRealTime = (double) Time.realtimeSinceStartup;
    tk2dUITime._deltaTime = Time.maximumDeltaTime;
  }

  public static void Update()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    tk2dUITime._deltaTime = (double) Time.timeScale >= 1.0 / 1000.0 ? Time.deltaTime / Time.timeScale : Mathf.Min(0.06666667f, realtimeSinceStartup - (float) tk2dUITime.lastRealTime);
    tk2dUITime.lastRealTime = (double) realtimeSinceStartup;
  }
}
