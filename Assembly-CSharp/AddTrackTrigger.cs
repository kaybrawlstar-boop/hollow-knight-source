// Decompiled with JetBrains decompiler
// Type: AddTrackTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class AddTrackTrigger : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmBool skipIfPresent;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.skipIfPresent = (FsmBool) true;
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe && !(bool) (Object) safe.GetComponent<TrackTriggerObjects>())
      safe.AddComponent<TrackTriggerObjects>();
    this.Finish();
  }
}
