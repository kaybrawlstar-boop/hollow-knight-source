// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiSetButtonNormalColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the button normal color value of a UGui button component. With reset on exit option ")]
public class uGuiSetButtonNormalColor : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Button))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the button ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.TextArea)]
  [HutongGames.PlayMaker.Tooltip("The new color of the UGui Button component.")]
  public FsmColor normalColor;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public bool resetOnExit;
  [HutongGames.PlayMaker.Tooltip("Bypass button to drive the action by bool. Action will not be performed if False")]
  public FsmBool enabled = (FsmBool) true;
  [HutongGames.PlayMaker.Tooltip("Runs everyframe. Useful to animate values over time.")]
  public bool everyFrame;
  private Button _Button;
  private Color _OriginalNormalColor;

  public override void Reset()
  {
    this.normalColor = (FsmColor) null;
    this.resetOnExit = false;
    this.everyFrame = false;
    this.enabled = (FsmBool) true;
  }

  public override void OnEnter()
  {
    this.Initialize(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    if ((Object) this._Button != (Object) null && this.resetOnExit)
      this._OriginalNormalColor = this._Button.colors.normalColor;
    this.DoSetButtonColor();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetButtonColor();

  public override void OnExit()
  {
    if (!this.resetOnExit)
      return;
    this.DoSetOldColorValue();
  }

  private void Initialize(GameObject go)
  {
    if ((Object) go == (Object) null)
    {
      this.LogError("Missing Button Component!");
    }
    else
    {
      this._Button = go.GetComponent<Button>();
      if (!((Object) this._Button == (Object) null))
        return;
      this.LogError("Missing UI.Button on " + go.name);
    }
  }

  private void DoSetButtonColor()
  {
    if (!((Object) this._Button != (Object) null) || !this.enabled.Value)
      return;
    this._Button.colors = this._Button.colors with
    {
      normalColor = this.normalColor.Value
    };
  }

  private void DoSetOldColorValue()
  {
    if (!((Object) this._Button != (Object) null) || !this.enabled.Value)
      return;
    this._Button.colors = this._Button.colors with
    {
      normalColor = this._OriginalNormalColor
    };
  }
}
