// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetNamedParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
public class GetNamedParent : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to search.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The name of the parent to search for.")]
  public FsmString parentName;
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("The Tag to search for. If Parent Name is set, both name and Tag need to match.")]
  public FsmString withTag;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a GameObject variable.")]
  public FsmGameObject storeResult;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.parentName = (FsmString) "";
    this.withTag = (FsmString) null;
    this.storeResult = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    this.storeResult.Value = GetNamedParent.DoGetParentByName(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.parentName.Value, this.withTag.IsNone ? (string) null : this.withTag.Value);
    this.Finish();
  }

  private static GameObject DoGetParentByName(GameObject root, string name, string tag)
  {
    if ((Object) root == (Object) null)
      return (GameObject) null;
    Transform parent = root.transform.parent;
    if ((Object) parent == (Object) null)
      return (GameObject) null;
    return parent.name == name && (string.IsNullOrEmpty(tag) || parent.CompareTag(tag)) ? parent.gameObject : GetNamedParent.DoGetParentByName(parent.gameObject, name, tag);
  }

  public override string ErrorCheck()
  {
    return string.IsNullOrEmpty(this.parentName.Value) && string.IsNullOrEmpty(this.withTag.Value) ? "Specify Parent Name, Tag, or both." : (string) null;
  }
}
