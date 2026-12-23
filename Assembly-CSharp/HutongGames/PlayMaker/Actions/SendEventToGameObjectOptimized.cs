// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendEventToGameObjectOptimized
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
public class SendEventToGameObjectOptimized : FsmStateAction
{
  public FsmOwnerDefault target;
  [RequiredField]
  public FsmString sendEvent;
  public bool everyFrame;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.sendEvent = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
      FSMUtility.SendEventToGameObject(safe, this.sendEvent.Value);
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if (!((Object) safe != (Object) null))
      return;
    FSMUtility.SendEventToGameObject(safe, this.sendEvent.Value);
  }
}
