// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutConfirmPasswordField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[HutongGames.PlayMaker.Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
public class GUILayoutConfirmPasswordField : GUILayoutAction
{
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The password Text")]
  public FsmString text;
  [HutongGames.PlayMaker.Tooltip("The Maximum Length of the field")]
  public FsmInt maxLength;
  [HutongGames.PlayMaker.Tooltip("The Style of the Field")]
  public FsmString style;
  [HutongGames.PlayMaker.Tooltip("Event sent when field content changed")]
  public FsmEvent changedEvent;
  [HutongGames.PlayMaker.Tooltip("Replacement character to hide the password")]
  public FsmString mask;
  [HutongGames.PlayMaker.Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
  public FsmBool confirm;
  [HutongGames.PlayMaker.Tooltip("Confirmation content")]
  public FsmString password;

  public override void Reset()
  {
    this.text = (FsmString) null;
    this.maxLength = (FsmInt) 25;
    this.style = (FsmString) "TextField";
    this.mask = (FsmString) "*";
    this.changedEvent = (FsmEvent) null;
    this.confirm = (FsmBool) false;
    this.password = (FsmString) null;
  }

  public override void OnGUI()
  {
    bool changed = GUI.changed;
    GUI.changed = false;
    this.text.Value = GUILayout.PasswordField(this.text.Value, this.mask.Value[0], (GUIStyle) this.style.Value, this.LayoutOptions);
    if (GUI.changed)
    {
      this.Fsm.Event(this.changedEvent);
      GUIUtility.ExitGUI();
    }
    else
      GUI.changed = changed;
  }
}
