// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GotoPreviousState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Immediately return to the previously active state.")]
public class GotoPreviousState : FsmStateAction
{
  public override void Reset()
  {
  }

  public override void OnEnter()
  {
    if (this.Fsm.PreviousActiveState != null)
    {
      this.Log("Goto Previous State: " + this.Fsm.PreviousActiveState.Name);
      this.Fsm.GotoPreviousState();
    }
    this.Finish();
  }
}
