// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiToggleGetIsOn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the isOn value of a UGui Toggle component. Optionally send events")]
public class uGuiToggleGetIsOn : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Toggle))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Toggle UGui component.")]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The isOn Value of the UGui slider component.")]
  public FsmBool value;
  [HutongGames.PlayMaker.Tooltip("Event sent when isOn Value is true.")]
  public FsmEvent isOnEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent when isOn Value is false.")]
  public FsmEvent isOffEvent;
  [HutongGames.PlayMaker.Tooltip("Repeats every frame")]
  public bool everyFrame;
  private Toggle _toggle;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.value = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._toggle = ownerDefaultTarget.GetComponent<Toggle>();
    this.DoGetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetValue();

  private void DoGetValue()
  {
    if (!((Object) this._toggle != (Object) null))
      return;
    this.value.Value = this._toggle.isOn;
    if (this._toggle.isOn)
    {
      if (this.isOnEvent == null)
        return;
      this.Fsm.Event(this.isOnEvent);
    }
    else
    {
      if (this.isOnEvent == null)
        return;
      this.Fsm.Event(this.isOffEvent);
    }
  }
}
