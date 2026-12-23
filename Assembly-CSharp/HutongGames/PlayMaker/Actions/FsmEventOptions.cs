// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FsmEventOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Sets how subsequent events sent in this state are handled.")]
public class FsmEventOptions : FsmStateAction
{
  public PlayMakerFSM sendToFsmComponent;
  public FsmGameObject sendToGameObject;
  public FsmString fsmName;
  public FsmBool sendToChildren;
  public FsmBool broadcastToAll;

  public override void Reset()
  {
    this.sendToFsmComponent = (PlayMakerFSM) null;
    this.sendToGameObject = (FsmGameObject) null;
    this.fsmName = (FsmString) "";
    this.sendToChildren = (FsmBool) false;
    this.broadcastToAll = (FsmBool) false;
  }

  public override void OnUpdate()
  {
  }
}
