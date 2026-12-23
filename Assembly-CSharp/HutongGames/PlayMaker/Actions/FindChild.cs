// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FindChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Finds the Child of a GameObject by Name.\nNote, you can specify a path to the child, e.g., LeftShoulder/Arm/Hand/Finger. If you need to specify a tag, use GetChild.")]
public class FindChild : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to search.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The name of the child. Note, you can specify a path to the child, e.g., LeftShoulder/Arm/Hand/Finger")]
  public FsmString childName;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the child in a GameObject variable.")]
  public FsmGameObject storeResult;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.childName = (FsmString) "";
    this.storeResult = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    this.DoFindChild();
    this.Finish();
  }

  private void DoFindChild()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    Transform transform = ownerDefaultTarget.transform.Find(this.childName.Value);
    this.storeResult.Value = (Object) transform != (Object) null ? transform.gameObject : (GameObject) null;
  }
}
