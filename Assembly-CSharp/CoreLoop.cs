// Decompiled with JetBrains decompiler
// Type: CoreLoop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CoreLoop : MonoBehaviour
{
  private static CoreLoop instance;
  private static List<Action> invokeNextActions;
  private static List<Action> invokeNextActionsBuffer;
  private static bool isFiringInvokeNext;
  private static List<CoreLoop.DelayedInvoke> delayedInvokes;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init()
  {
    GameObject target = new GameObject(nameof (CoreLoop));
    CoreLoop.instance = target.AddComponent<CoreLoop>();
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
    CoreLoop.invokeNextActions = new List<Action>();
    CoreLoop.invokeNextActionsBuffer = new List<Action>();
    CoreLoop.isFiringInvokeNext = false;
    CoreLoop.delayedInvokes = new List<CoreLoop.DelayedInvoke>();
  }

  public static void InvokeNext(Action action)
  {
    CoreLoop.invokeNextActions.Add(action);
    CoreLoop.EnqueueInvokeNext();
  }

  private static void EnqueueInvokeNext()
  {
    if (CoreLoop.isFiringInvokeNext)
      return;
    CoreLoop.isFiringInvokeNext = true;
    CoreLoop.instance.Invoke("FireInvokeNext", 0.0f);
  }

  protected void FireInvokeNext()
  {
    CoreLoop.isFiringInvokeNext = false;
    for (int index = 0; index < CoreLoop.invokeNextActions.Count; ++index)
      CoreLoop.invokeNextActionsBuffer.Add(CoreLoop.invokeNextActions[index]);
    CoreLoop.invokeNextActions.Clear();
    for (int index = 0; index < CoreLoop.invokeNextActionsBuffer.Count; ++index)
    {
      Action action = CoreLoop.invokeNextActionsBuffer[index];
      if (action != null)
      {
        try
        {
          action();
        }
        catch (Exception ex)
        {
          Debug.LogException((Exception) ex);
        }
      }
    }
    CoreLoop.invokeNextActionsBuffer.Clear();
  }

  protected void Update()
  {
    for (int index = 0; index < CoreLoop.delayedInvokes.Count; ++index)
    {
      CoreLoop.DelayedInvoke delayedInvoke = CoreLoop.delayedInvokes[index];
      delayedInvoke.TimeRemaining -= Time.unscaledDeltaTime;
      if ((double) delayedInvoke.TimeRemaining <= 0.0)
      {
        CoreLoop.delayedInvokes.RemoveAt(index--);
        CoreLoop.InvokeNext(delayedInvoke.Action);
      }
    }
  }

  private class DelayedInvoke
  {
    public float TimeRemaining;
    public Action Action;
  }
}
