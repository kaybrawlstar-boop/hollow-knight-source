// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutIntField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[HutongGames.PlayMaker.Tooltip("GUILayout Text Field to edit an Int Variable. Optionally send an event if the text has been edited.")]
public class GUILayoutIntField : GUILayoutAction
{
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Int Variable to show in the edit field.")]
  public FsmInt intVariable;
  [HutongGames.PlayMaker.Tooltip("Optional GUIStyle in the active GUISKin.")]
  public FsmString style;
  [HutongGames.PlayMaker.Tooltip("Optional event to send when the value changes.")]
  public FsmEvent changedEvent;

  public override void Reset()
  {
    base.Reset();
    this.intVariable = (FsmInt) null;
    this.style = (FsmString) "";
    this.changedEvent = (FsmEvent) null;
  }

  public override void OnGUI()
  {
    bool changed = GUI.changed;
    GUI.changed = false;
    this.intVariable.Value = string.IsNullOrEmpty(this.style.Value) ? int.Parse(GUILayout.TextField(this.intVariable.Value.ToString(), this.LayoutOptions)) : int.Parse(GUILayout.TextField(this.intVariable.Value.ToString(), (GUIStyle) this.style.Value, this.LayoutOptions));
    if (GUI.changed)
    {
      this.Fsm.Event(this.changedEvent);
      GUIUtility.ExitGUI();
    }
    else
      GUI.changed = changed;
  }
}
