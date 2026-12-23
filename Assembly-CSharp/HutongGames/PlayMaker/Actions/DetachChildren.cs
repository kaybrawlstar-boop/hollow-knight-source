// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DetachChildren
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Unparents all children from the Game Object.")]
public class DetachChildren : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to unparent children from.")]
  public FsmOwnerDefault gameObject;

  public override void Reset() => this.gameObject = (FsmOwnerDefault) null;

  public override void OnEnter()
  {
    DetachChildren.DoDetachChildren(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.Finish();
  }

  private static void DoDetachChildren(GameObject go)
  {
    if (!((Object) go != (Object) null))
      return;
    go.transform.DetachChildren();
  }
}
