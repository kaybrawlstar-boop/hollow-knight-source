// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.UseGravity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Sets whether a Game Object's Rigidy Body is affected by Gravity.")]
public class UseGravity : ComponentAction<Rigidbody>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmBool useGravity;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.useGravity = (FsmBool) true;
  }

  public override void OnEnter()
  {
    this.DoUseGravity();
    this.Finish();
  }

  private void DoUseGravity()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.rigidbody.useGravity = this.useGravity.Value;
  }
}
