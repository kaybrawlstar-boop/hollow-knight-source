// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Gets the Mass of a Game Object's Rigid Body.")]
public class GetMass : ComponentAction<Rigidbody>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody))]
  [HutongGames.PlayMaker.Tooltip("The GameObject that owns the Rigidbody")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the mass in a float variable.")]
  public FsmFloat storeResult;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.storeResult = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.DoGetMass();
    this.Finish();
  }

  private void DoGetMass()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.storeResult.Value = this.rigidbody.mass;
  }
}
