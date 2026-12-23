// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[HutongGames.PlayMaker.Tooltip("GUILayout Box.")]
public class GUILayoutBox : GUILayoutAction
{
  [HutongGames.PlayMaker.Tooltip("Image to display in the Box.")]
  public FsmTexture image;
  [HutongGames.PlayMaker.Tooltip("Text to display in the Box.")]
  public FsmString text;
  [HutongGames.PlayMaker.Tooltip("Optional Tooltip string.")]
  public FsmString tooltip;
  [HutongGames.PlayMaker.Tooltip("Optional GUIStyle in the active GUISkin.")]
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
    if (string.IsNullOrEmpty(this.style.Value))
      GUILayout.Box(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.LayoutOptions);
    else
      GUILayout.Box(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), (GUIStyle) this.style.Value, this.LayoutOptions);
  }
}
