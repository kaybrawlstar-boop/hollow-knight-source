// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Gets a Game Object's Transform and stores it in an Object Variable.")]
public class GetTransform : FsmStateAction
{
  [RequiredField]
  public FsmGameObject gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [ObjectType(typeof (Transform))]
  public FsmObject storeTransform;
  public bool everyFrame;

  public override void Reset()
  {
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.gameObject = fsmGameObject;
    this.storeTransform = (FsmObject) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetGameObjectName();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetGameObjectName();

  private void DoGetGameObjectName()
  {
    GameObject gameObject = this.gameObject.Value;
    this.storeTransform.Value = (Object) gameObject != (Object) null ? (Object) gameObject.transform : (Object) null;
  }
}
