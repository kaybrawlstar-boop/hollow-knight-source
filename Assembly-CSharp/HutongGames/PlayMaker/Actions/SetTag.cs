// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Sets a Game Object's Tag.")]
public class SetTag : FsmStateAction
{
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Tag)]
  public FsmString tag;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.tag = (FsmString) "Untagged";
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      ownerDefaultTarget.tag = this.tag.Value;
    this.Finish();
  }
}
