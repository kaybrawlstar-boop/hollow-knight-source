// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiGraphicSetColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Set Graphic Color.")]
public class uGuiGraphicSetColor : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Graphic))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with an Unity UI component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The Color of the UI component. Leave to none and set the individual color values, for example to affect just the alpha channel")]
  public FsmColor color;
  [HutongGames.PlayMaker.Tooltip("The red channel Color of the UI component. Leave to none for no effect, else it overrides the color property")]
  public FsmFloat red;
  [HutongGames.PlayMaker.Tooltip("The green channel Color of the UI component. Leave to none for no effect, else it overrides the color property")]
  public FsmFloat green;
  [HutongGames.PlayMaker.Tooltip("The blue channel Color of the UI component. Leave to none for no effect, else it overrides the color property")]
  public FsmFloat blue;
  [HutongGames.PlayMaker.Tooltip("The alpha channel Color of the UI component. Leave to none for no effect, else it overrides the color property")]
  public FsmFloat alpha;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame, useful for animation")]
  public bool everyFrame;
  private Graphic _component;
  private Color _originalColor;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.color = (FsmColor) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.red = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.green = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.blue = fsmFloat3;
    FsmFloat fsmFloat4 = new FsmFloat();
    fsmFloat4.UseVariable = true;
    this.alpha = fsmFloat4;
    this.resetOnExit = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._component = ownerDefaultTarget.GetComponent<Graphic>();
    if (this.resetOnExit.Value)
      this._originalColor = this._component.color;
    this.DoSetColorValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetColorValue();

  private void DoSetColorValue()
  {
    if (!((Object) this._component != (Object) null))
      return;
    Color color = this._component.color;
    if (!this.color.IsNone)
      color = this.color.Value;
    if (!this.red.IsNone)
      color.r = this.red.Value;
    if (!this.green.IsNone)
      color.g = this.green.Value;
    if (!this.blue.IsNone)
      color.b = this.blue.Value;
    if (!this.alpha.IsNone)
      color.a = this.alpha.Value;
    this._component.color = color;
  }

  public override void OnExit()
  {
    if ((Object) this._component == (Object) null || !this.resetOnExit.Value)
      return;
    this._component.color = this._originalColor;
  }
}
