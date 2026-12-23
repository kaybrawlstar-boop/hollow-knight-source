// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmEventTarget
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmEventTarget
{
  private static FsmEventTarget self;
  public FsmEventTarget.EventTarget target;
  public FsmBool excludeSelf;
  public FsmOwnerDefault gameObject;
  public FsmString fsmName;
  public FsmBool sendToChildren;
  public PlayMakerFSM fsmComponent;

  public static FsmEventTarget Self
  {
    get => FsmEventTarget.self ?? (FsmEventTarget.self = new FsmEventTarget());
  }

  public FsmEventTarget() => this.ResetParameters();

  public FsmEventTarget(FsmEventTarget source)
  {
    this.target = source.target;
    this.excludeSelf = new FsmBool(source.excludeSelf);
    this.gameObject = new FsmOwnerDefault(source.gameObject);
    this.fsmName = new FsmString(source.fsmName);
    this.sendToChildren = new FsmBool(source.sendToChildren);
    this.fsmComponent = source.fsmComponent;
  }

  public void ResetParameters()
  {
    this.excludeSelf = (FsmBool) false;
    this.gameObject = (FsmOwnerDefault) null;
    this.fsmName = (FsmString) "";
    this.sendToChildren = (FsmBool) false;
    this.fsmComponent = (PlayMakerFSM) null;
  }

  public enum EventTarget
  {
    Self,
    GameObject,
    GameObjectFSM,
    FSMComponent,
    BroadcastAll,
    HostFSM,
    SubFSMs,
  }
}
