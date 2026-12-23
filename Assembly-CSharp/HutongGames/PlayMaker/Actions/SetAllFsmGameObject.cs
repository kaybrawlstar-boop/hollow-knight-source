// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAllFsmGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Set the value of a Game Object Variable in another All FSM. Accept null reference")]
public class SetAllFsmGameObject : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  public bool everyFrame;

  public override void Reset()
  {
  }

  public override void OnEnter()
  {
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoSetFsmGameObject()
  {
  }
}
