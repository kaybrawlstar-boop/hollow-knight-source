// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GameObjectIsChildOf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Tests if a GameObject is a Child of another GameObject.")]
public class GameObjectIsChildOf : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to test.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Is it a child of this GameObject?")]
  public FsmGameObject isChildOf;
  [HutongGames.PlayMaker.Tooltip("Event to send if GameObject is a child.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if GameObject is NOT a child.")]
  public FsmEvent falseEvent;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store result in a bool variable")]
  public FsmBool storeResult;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isChildOf = (FsmGameObject) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
  }

  public override void OnEnter()
  {
    this.DoIsChildOf(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.Finish();
  }

  private void DoIsChildOf(GameObject go)
  {
    if ((Object) go == (Object) null || this.isChildOf == null)
      return;
    bool flag = go.transform.IsChildOf(this.isChildOf.Value.transform);
    this.storeResult.Value = flag;
    this.Fsm.Event(flag ? this.trueEvent : this.falseEvent);
  }
}
