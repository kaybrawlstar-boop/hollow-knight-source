// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GameObjectIsNull
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Tests if a GameObject Variable has a null value. E.g., If the FindGameObject action failed to find an object.")]
public class GameObjectIsNull : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The GameObject variable to test.")]
  public FsmGameObject gameObject;
  [HutongGames.PlayMaker.Tooltip("Event to send if the GamObject is null.")]
  public FsmEvent isNull;
  [HutongGames.PlayMaker.Tooltip("Event to send if the GamObject is NOT null.")]
  public FsmEvent isNotNull;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a bool variable.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.isNull = (FsmEvent) null;
    this.isNotNull = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoIsGameObjectNull();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoIsGameObjectNull();

  private void DoIsGameObjectNull()
  {
    bool flag = (Object) this.gameObject.Value == (Object) null;
    if (this.storeResult != null)
      this.storeResult.Value = flag;
    this.Fsm.Event(flag ? this.isNull : this.isNotNull);
  }
}
