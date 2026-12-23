// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Gets a Game Object's Tag and stores it in a String Variable.")]
public class GetTag : FsmStateAction
{
  [RequiredField]
  public FsmGameObject gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.storeResult = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetTag();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetTag();

  private void DoGetTag()
  {
    if ((Object) this.gameObject.Value == (Object) null)
      return;
    this.storeResult.Value = this.gameObject.Value.tag;
  }
}
