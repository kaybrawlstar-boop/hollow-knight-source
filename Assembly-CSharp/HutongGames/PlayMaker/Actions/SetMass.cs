// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetMass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Sets the Mass of a Game Object's Rigid Body.")]
public class SetMass : ComponentAction<Rigidbody>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HasFloatSlider(0.1f, 10f)]
  public FsmFloat mass;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.mass = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    this.DoSetMass();
    this.Finish();
  }

  private void DoSetMass()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.rigidbody.mass = this.mass.Value;
  }
}
