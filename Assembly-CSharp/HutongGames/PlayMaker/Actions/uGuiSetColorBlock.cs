// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSetColorBlock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the Color Block of a Selectable Ugui component. Modifications will not be visible if transition is not ColorTint")]
public class uGuiSetColorBlock : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The fade duration value. Leave to none for no effect")]
  public FsmFloat fadeDuration;
  [HutongGames.PlayMaker.Tooltip("The color multiplier value. Leave to none for no effect")]
  public FsmFloat colorMultiplier;
  [HutongGames.PlayMaker.Tooltip("The normal color value. Leave to none for no effect")]
  public FsmColor normalColor;
  [HutongGames.PlayMaker.Tooltip("The pressed color value. Leave to none for no effect")]
  public FsmColor pressedColor;
  [HutongGames.PlayMaker.Tooltip("The highlighted color value. Leave to none for no effect")]
  public FsmColor highlightedColor;
  [HutongGames.PlayMaker.Tooltip("The disabled color value. Leave to none for no effect")]
  public FsmColor disabledColor;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame, useful for animation")]
  public bool everyFrame;
  private Selectable _selectable;
  private ColorBlock _colorBlock;
  private ColorBlock _originalColorBlock;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.fadeDuration = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.colorMultiplier = fsmFloat2;
    FsmColor fsmColor1 = new FsmColor();
    fsmColor1.UseVariable = true;
    this.normalColor = fsmColor1;
    FsmColor fsmColor2 = new FsmColor();
    fsmColor2.UseVariable = true;
    this.highlightedColor = fsmColor2;
    FsmColor fsmColor3 = new FsmColor();
    fsmColor3.UseVariable = true;
    this.pressedColor = fsmColor3;
    FsmColor fsmColor4 = new FsmColor();
    fsmColor4.UseVariable = true;
    this.disabledColor = fsmColor4;
    this.resetOnExit = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._selectable = ownerDefaultTarget.GetComponent<Selectable>();
    if ((Object) this._selectable != (Object) null && this.resetOnExit.Value)
      this._originalColorBlock = this._selectable.colors;
    this.DoSetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetValue();

  private void DoSetValue()
  {
    if ((Object) this._selectable == (Object) null)
      return;
    this._colorBlock = this._selectable.colors;
    if (!this.colorMultiplier.IsNone)
      this._colorBlock.colorMultiplier = this.colorMultiplier.Value;
    if (!this.fadeDuration.IsNone)
      this._colorBlock.fadeDuration = this.fadeDuration.Value;
    if (!this.normalColor.IsNone)
      this._colorBlock.normalColor = this.normalColor.Value;
    if (!this.pressedColor.IsNone)
      this._colorBlock.pressedColor = this.pressedColor.Value;
    if (!this.highlightedColor.IsNone)
      this._colorBlock.highlightedColor = this.highlightedColor.Value;
    if (!this.disabledColor.IsNone)
      this._colorBlock.disabledColor = this.disabledColor.Value;
    this._selectable.colors = this._colorBlock;
  }

  public override void OnExit()
  {
    if ((Object) this._selectable == (Object) null || !this.resetOnExit.Value)
      return;
    this._selectable.colors = this._originalColorBlock;
  }
}
