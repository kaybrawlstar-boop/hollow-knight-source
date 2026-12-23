// Decompiled with JetBrains decompiler
// Type: CoroutineQueue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CoroutineQueue
{
  private readonly List<IEnumerator> pendingCoroutines;
  private readonly MonoBehaviour runner;
  private bool isRunning;

  public CoroutineQueue(MonoBehaviour runner)
  {
    this.runner = runner;
    this.pendingCoroutines = new List<IEnumerator>();
  }

  public void Enqueue(IEnumerator coroutine)
  {
    this.pendingCoroutines.Add(coroutine);
    if (this.isRunning)
      return;
    this.runner.StartCoroutine((IEnumerator) this.Run());
  }

  public IEnumerator Run()
  {
    this.isRunning = true;
    while (this.pendingCoroutines.Count > 0)
    {
      IEnumerator coroutine = this.pendingCoroutines[0];
      this.pendingCoroutines.RemoveAt(0);
      while (true)
      {
        bool flag;
        try
        {
          flag = coroutine.MoveNext();
        }
        catch (Exception ex)
        {
          Debug.LogException((Exception) ex);
          break;
        }
        if (flag)
          yield return coroutine.Current;
        else
          break;
      }
      coroutine = (IEnumerator) null;
    }
    this.isRunning = false;
  }
}
