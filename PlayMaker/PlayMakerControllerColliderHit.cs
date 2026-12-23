// Decompiled with JetBrains decompiler
// Type: PlayMakerControllerColliderHit
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using UnityEngine;

#nullable disable
[AddComponentMenu("PlayMaker/Event Handlers/ControllerColliderHit")]
public class PlayMakerControllerColliderHit : PlayMakerProxyBase
{
  public void OnControllerColliderHit(ControllerColliderHit hitCollider)
  {
    for (int index = 0; index < this.TargetFSMs.Count; ++index)
    {
      PlayMakerFSM targetFsM = this.TargetFSMs[index];
      if (!((Object) targetFsM == (Object) null) && targetFsM.Fsm != null && targetFsM.Active && targetFsM.Fsm.HandleControllerColliderHit)
        targetFsM.Fsm.OnControllerColliderHit(hitCollider);
    }
    this.DoControllerCollisionEventCallback(hitCollider);
  }
}
