// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetIsKinematic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Controls whether physics affects the Game Object.")]
public class SetIsKinematic : ComponentAction<Rigidbody>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmBool isKinematic;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isKinematic = (FsmBool) false;
  }

  public override void OnEnter()
  {
    this.DoSetIsKinematic();
    this.Finish();
  }

  private void DoSetIsKinematic()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.rigidbody.isKinematic = this.isKinematic.Value;
  }
}
