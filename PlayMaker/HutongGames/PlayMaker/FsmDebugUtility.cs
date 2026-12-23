// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmDebugUtility
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

public class FsmDebugUtility
{
  public static void Log(Fsm fsm, string text, bool frameCount = false)
  {
    if ((Object) fsm.GameObject != (Object) null)
      text = $"{text} : {fsm.GameObject.name} : {fsm.Name}";
    FsmDebugUtility.Log(text, frameCount);
  }

  public static void Log(string text, bool frameCount = false)
  {
    if (frameCount)
      text = $"{(object) Time.frameCount} : {text}";
    Debug.Log((object) text);
  }

  public static void Log(Object obj, string text)
  {
    text = $"{obj.name} : {text}";
    FsmDebugUtility.Log(text);
  }
}
