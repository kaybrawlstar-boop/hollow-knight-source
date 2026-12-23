// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutBeginVertical
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[HutongGames.PlayMaker.Tooltip("Begins a vertical control group. The group must be closed with GUILayoutEndVertical action.")]
public class GUILayoutBeginVertical : GUILayoutAction
{
  public FsmTexture image;
  public FsmString text;
  public FsmString tooltip;
  public FsmString style;

  public override void Reset()
  {
    base.Reset();
    this.text = (FsmString) "";
    this.image = (FsmTexture) null;
    this.tooltip = (FsmString) "";
    this.style = (FsmString) "";
  }

  public override void OnGUI()
  {
    GUILayout.BeginVertical(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), (GUIStyle) this.style.Value, this.LayoutOptions);
  }
}
