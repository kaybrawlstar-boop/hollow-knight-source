// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetChildNum
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Gets the Child of a GameObject by Index.\nE.g., O to get the first child. HINT: Use this with an integer variable to iterate through children.")]
public class GetChildNum : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to search.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The index of the child to find.")]
  public FsmInt childIndex;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the child in a GameObject variable.")]
  public FsmGameObject store;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.childIndex = (FsmInt) 0;
    this.store = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    this.store.Value = this.DoGetChildNum(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.Finish();
  }

  private GameObject DoGetChildNum(GameObject go)
  {
    return !((Object) go == (Object) null) ? go.transform.GetChild(this.childIndex.Value % go.transform.childCount).gameObject : (GameObject) null;
  }
}
