// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUITooltip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[HutongGames.PlayMaker.Tooltip("Gets the Tooltip of the control the mouse is currently over and store it in a String Variable.")]
public class GUITooltip : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmString storeTooltip;

  public override void Reset() => this.storeTooltip = (FsmString) null;

  public override void OnGUI() => this.storeTooltip.Value = GUI.tooltip;
}
