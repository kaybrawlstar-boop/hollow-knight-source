// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUIButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[HutongGames.PlayMaker.Tooltip("GUI button. Sends an Event when pressed. Optionally store the button state in a Bool Variable.")]
public class GUIButton : GUIContentAction
{
  public FsmEvent sendEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool storeButtonState;

  public override void Reset()
  {
    base.Reset();
    this.sendEvent = (FsmEvent) null;
    this.storeButtonState = (FsmBool) null;
    this.style = (FsmString) "Button";
  }

  public override void OnGUI()
  {
    base.OnGUI();
    bool flag = false;
    if (GUI.Button(this.rect, this.content, (GUIStyle) this.style.Value))
    {
      this.Fsm.Event(this.sendEvent);
      flag = true;
    }
    if (this.storeButtonState == null)
      return;
    this.storeButtonState.Value = flag;
  }
}
