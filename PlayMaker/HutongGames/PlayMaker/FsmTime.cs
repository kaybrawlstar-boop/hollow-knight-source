// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmTime
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

public static class FsmTime
{
  private static bool firstUpdateHasHappened;
  private static float totalEditorPlayerPausedTime;
  private static float realtimeLastUpdate;
  private static int frameCountLastUpdate;

  public static float RealtimeSinceStartup
  {
    get
    {
      if (FsmTime.firstUpdateHasHappened)
      {
        if ((double) Time.realtimeSinceStartup < (double) FsmTime.totalEditorPlayerPausedTime)
          FsmTime.totalEditorPlayerPausedTime = 0.0f;
        return Time.realtimeSinceStartup - FsmTime.totalEditorPlayerPausedTime;
      }
      FsmTime.totalEditorPlayerPausedTime = Time.realtimeSinceStartup;
      return 0.0f;
    }
  }

  public static void RealtimeBugFix() => FsmTime.firstUpdateHasHappened = true;

  public static void Update()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if (Time.frameCount == FsmTime.frameCountLastUpdate)
      FsmTime.totalEditorPlayerPausedTime += realtimeSinceStartup - FsmTime.realtimeLastUpdate;
    FsmTime.frameCountLastUpdate = Time.frameCount;
    FsmTime.realtimeLastUpdate = Time.realtimeSinceStartup;
  }

  public static string FormatTime(float time)
  {
    return new DateTime((long) ((double) time * 10000000.0)).ToString("mm:ss:ff");
  }

  public static void DebugLog()
  {
    Debug.Log((object) ("LastFrameCount: " + (object) FsmTime.frameCountLastUpdate));
    Debug.Log((object) ("PausedTime: " + (object) FsmTime.totalEditorPlayerPausedTime));
    Debug.Log((object) ("Realtime: " + (object) FsmTime.RealtimeSinceStartup));
  }
}
