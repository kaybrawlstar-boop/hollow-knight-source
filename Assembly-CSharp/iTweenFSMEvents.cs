// Decompiled with JetBrains decompiler
// Type: iTweenFSMEvents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker.Actions;
using UnityEngine;

#nullable disable
public class iTweenFSMEvents : MonoBehaviour
{
  public static int itweenIDCount;
  public int itweenID;
  public iTweenFsmAction itweenFSMAction;
  public bool donotfinish;
  public bool islooping;

  private void iTweenOnStart(int aniTweenID)
  {
    if (this.itweenID != aniTweenID)
      return;
    this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.startEvent);
  }

  private void iTweenOnComplete(int aniTweenID)
  {
    if (this.itweenID != aniTweenID)
      return;
    if (this.islooping)
    {
      if (this.donotfinish)
        return;
      this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.finishEvent);
      this.itweenFSMAction.Finish();
    }
    else
    {
      this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.finishEvent);
      this.itweenFSMAction.Finish();
    }
  }
}
