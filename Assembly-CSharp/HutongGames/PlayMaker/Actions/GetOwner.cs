// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetOwner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[Tooltip("Gets the Game Object that owns the FSM and stores it in a game object variable.")]
public class GetOwner : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeGameObject;

  public override void Reset() => this.storeGameObject = (FsmGameObject) null;

  public override void OnEnter()
  {
    this.storeGameObject.Value = this.Owner;
    this.Finish();
  }
}
