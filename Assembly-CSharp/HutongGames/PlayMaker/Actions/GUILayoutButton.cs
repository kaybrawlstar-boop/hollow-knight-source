// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[HutongGames.PlayMaker.Tooltip("GUILayout Button. Sends an Event when pressed. Optionally stores the button state in a Bool Variable.")]
public class GUILayoutButton : GUILayoutAction
{
  public FsmEvent sendEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool storeButtonState;
  public FsmTexture image;
  public FsmString text;
  public FsmString tooltip;
  public FsmString style;

  public override void Reset()
  {
    base.Reset();
    this.sendEvent = (FsmEvent) null;
    this.storeButtonState = (FsmBool) null;
    this.text = (FsmString) "";
    this.image = (FsmTexture) null;
    this.tooltip = (FsmString) "";
    this.style = (FsmString) "";
  }

  public override void OnGUI()
  {
    bool flag = !string.IsNullOrEmpty(this.style.Value) ? GUILayout.Button(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), (GUIStyle) this.style.Value, this.LayoutOptions) : GUILayout.Button(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.LayoutOptions);
    if (flag)
      this.Fsm.Event(this.sendEvent);
    if (this.storeButtonState == null)
      return;
    this.storeButtonState.Value = flag;
  }
}
