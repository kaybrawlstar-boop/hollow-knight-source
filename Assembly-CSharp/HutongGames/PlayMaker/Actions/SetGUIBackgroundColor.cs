// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetGUIBackgroundColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[HutongGames.PlayMaker.Tooltip("Sets the Tinting Color for all background elements rendered by the GUI. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
public class SetGUIBackgroundColor : FsmStateAction
{
  [RequiredField]
  public FsmColor backgroundColor;
  public FsmBool applyGlobally;

  public override void Reset() => this.backgroundColor = (FsmColor) Color.white;

  public override void OnGUI()
  {
    GUI.backgroundColor = this.backgroundColor.Value;
    if (!this.applyGlobally.Value)
      return;
    PlayMakerGUI.GUIBackgroundColor = GUI.backgroundColor;
  }
}
