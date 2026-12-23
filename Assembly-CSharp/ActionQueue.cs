// Decompiled with JetBrains decompiler
// Type: ActionQueue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ActionQueue
{
  private readonly List<ActionQueue.ActionQueueCallback> pendingActions;
  private bool isRunning;

  public ActionQueue()
  {
    this.pendingActions = new List<ActionQueue.ActionQueueCallback>();
    this.isRunning = false;
  }

  public void Next()
  {
    while (this.pendingActions.Count > 0)
    {
      ActionQueue.ActionQueueCallback pendingAction = this.pendingActions[0];
      this.pendingActions.RemoveAt(0);
      try
      {
        pendingAction(new Action(this.Next));
        return;
      }
      catch (Exception ex)
      {
        Debug.LogException((Exception) ex);
      }
    }
    this.isRunning = false;
  }

  public void Enqueue(ActionQueue.ActionQueueCallback action)
  {
    if (action == null)
      return;
    this.pendingActions.Add(action);
    if (this.isRunning)
      return;
    this.isRunning = true;
    this.Next();
  }

  public delegate void ActionQueueCallback(Action next);
}
