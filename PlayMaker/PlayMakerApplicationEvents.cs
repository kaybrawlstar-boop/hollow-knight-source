// Decompiled with JetBrains decompiler
// Type: PlayMakerApplicationEvents
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[AddComponentMenu("PlayMaker/Event Handlers/Application Events")]
public class PlayMakerApplicationEvents : PlayMakerProxyBase
{
  public void OnApplicationFocus()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.HandleApplicationEvents)
        targetFsM.Fsm.Event(FsmEvent.ApplicationFocus);
    }
  }

  public void OnApplicationPause()
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Fsm.HandleApplicationEvents)
        targetFsM.Fsm.Event(FsmEvent.ApplicationPause);
    }
  }
}
