// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetDrag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HelpUrl("http://hutonggames.com/playmakerforum/index.php?topic=4734.0")]
[HutongGames.PlayMaker.Tooltip("Sets the Drag of a Game Object's Rigid Body.")]
public class SetDrag : ComponentAction<Rigidbody>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HasFloatSlider(0.0f, 10f)]
  public FsmFloat drag;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Typically this would be set to True.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.drag = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    this.DoSetDrag();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetDrag();

  private void DoSetDrag()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.rigidbody.drag = this.drag.Value;
  }
}
