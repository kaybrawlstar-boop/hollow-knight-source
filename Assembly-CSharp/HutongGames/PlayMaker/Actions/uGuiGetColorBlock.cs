// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiGetColorBlock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the Color Block of a Selectable Ugui component.")]
public class uGuiGetColorBlock : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The fade duration value. Leave to none for no effect")]
  [UIHint(UIHint.Variable)]
  public FsmFloat fadeDuration;
  [HutongGames.PlayMaker.Tooltip("The color multiplier value. Leave to none for no effect")]
  [UIHint(UIHint.Variable)]
  public FsmFloat colorMultiplier;
  [HutongGames.PlayMaker.Tooltip("The normal color value. Leave to none for no effect")]
  [UIHint(UIHint.Variable)]
  public FsmColor normalColor;
  [HutongGames.PlayMaker.Tooltip("The pressed color value. Leave to none for no effect")]
  [UIHint(UIHint.Variable)]
  public FsmColor pressedColor;
  [HutongGames.PlayMaker.Tooltip("The highlighted color value. Leave to none for no effect")]
  [UIHint(UIHint.Variable)]
  public FsmColor highlightedColor;
  [HutongGames.PlayMaker.Tooltip("The disabled color value. Leave to none for no effect")]
  [UIHint(UIHint.Variable)]
  public FsmColor disabledColor;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame, useful for animation")]
  public bool everyFrame;
  private Selectable _selectable;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.fadeDuration = (FsmFloat) null;
    this.colorMultiplier = (FsmFloat) null;
    this.normalColor = (FsmColor) null;
    this.highlightedColor = (FsmColor) null;
    this.pressedColor = (FsmColor) null;
    this.disabledColor = (FsmColor) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._selectable = ownerDefaultTarget.GetComponent<Selectable>();
    this.DoGetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetValue();

  private void DoGetValue()
  {
    if ((Object) this._selectable == (Object) null)
      return;
    ColorBlock colors;
    if (!this.colorMultiplier.IsNone)
    {
      FsmFloat colorMultiplier1 = this.colorMultiplier;
      colors = this._selectable.colors;
      double colorMultiplier2 = (double) colors.colorMultiplier;
      colorMultiplier1.Value = (float) colorMultiplier2;
    }
    if (!this.fadeDuration.IsNone)
    {
      FsmFloat fadeDuration1 = this.fadeDuration;
      colors = this._selectable.colors;
      double fadeDuration2 = (double) colors.fadeDuration;
      fadeDuration1.Value = (float) fadeDuration2;
    }
    if (!this.normalColor.IsNone)
    {
      FsmColor normalColor1 = this.normalColor;
      colors = this._selectable.colors;
      Color normalColor2 = colors.normalColor;
      normalColor1.Value = normalColor2;
    }
    if (!this.pressedColor.IsNone)
    {
      FsmColor pressedColor1 = this.pressedColor;
      colors = this._selectable.colors;
      Color pressedColor2 = colors.pressedColor;
      pressedColor1.Value = pressedColor2;
    }
    if (!this.highlightedColor.IsNone)
    {
      FsmColor highlightedColor1 = this.highlightedColor;
      colors = this._selectable.colors;
      Color highlightedColor2 = colors.highlightedColor;
      highlightedColor1.Value = highlightedColor2;
    }
    if (this.disabledColor.IsNone)
      return;
    FsmColor disabledColor1 = this.disabledColor;
    colors = this._selectable.colors;
    Color disabledColor2 = colors.disabledColor;
    disabledColor1.Value = disabledColor2;
  }
}
