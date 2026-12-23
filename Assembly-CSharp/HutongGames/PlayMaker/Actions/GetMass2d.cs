// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMass2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Gets the Mass of a Game Object's Rigid Body 2D.")]
public class GetMass2d : ComponentAction<Rigidbody2D>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with a Rigidbody2D attached.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the mass of gameObject.")]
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
    this.storeResult.Value = this.rigidbody2d.mass;
  }
}
