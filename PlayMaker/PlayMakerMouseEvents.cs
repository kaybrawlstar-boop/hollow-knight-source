// Decompiled with JetBrains decompiler
// Type: PlayMakerMouseEvents
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[AddComponentMenu("PlayMaker/Event Handlers/Mouse Events")]
public class PlayMakerMouseEvents : PlayMakerProxyBase
{
  public void OnMouseEnter()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.MouseEvents)
        targetFsM.Fsm.Event(FsmEvent.MouseEnter);
    }
  }

  public void OnMouseDown()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.MouseEvents)
        targetFsM.Fsm.Event(FsmEvent.MouseDown);
    }
  }

  public void OnMouseUp()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.MouseEvents)
      {
        targetFsM.Fsm.Event(FsmEvent.MouseUp);
        Fsm.LastClickedObject = this.gameObject;
      }
    }
  }

  public void OnMouseUpAsButton()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.MouseEvents)
      {
        targetFsM.Fsm.Event(FsmEvent.MouseUpAsButton);
        Fsm.LastClickedObject = this.gameObject;
      }
    }
  }

  public void OnMouseExit()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.MouseEvents)
        targetFsM.Fsm.Event(FsmEvent.MouseExit);
    }
  }

  public void OnMouseDrag()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.MouseEvents)
        targetFsM.Fsm.Event(FsmEvent.MouseDrag);
    }
  }

  public void OnMouseOver()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.MouseEvents)
        targetFsM.Fsm.Event(FsmEvent.MouseOver);
    }
  }
}
