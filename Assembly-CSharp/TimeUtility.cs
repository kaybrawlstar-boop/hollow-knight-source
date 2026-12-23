// Decompiled with JetBrains decompiler
// Type: TimeUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public static class TimeUtility
{
  public static IEnumerator Wait(float duration)
  {
    for (float timer = 0.0f; (double) timer < (double) duration; timer += Time.deltaTime)
      yield return (object) null;
  }

  public static IEnumerator WaitForRealSeconds(float time)
  {
    float start = Time.realtimeSinceStartup;
    while ((double) Time.realtimeSinceStartup < (double) start + (double) time)
      yield return (object) null;
  }
}
