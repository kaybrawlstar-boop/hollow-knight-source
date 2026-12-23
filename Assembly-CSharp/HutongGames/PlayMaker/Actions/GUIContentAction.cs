// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUIContentAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[HutongGames.PlayMaker.Tooltip("GUI base action - don't use!")]
public abstract class GUIContentAction : GUIAction
{
  public FsmTexture image;
  public FsmString text;
  public FsmString tooltip;
  public FsmString style;
  internal GUIContent content;

  public override void Reset()
  {
    base.Reset();
    this.image = (FsmTexture) null;
    this.text = (FsmString) "";
    this.tooltip = (FsmString) "";
    this.style = (FsmString) "";
  }

  public override void OnGUI()
  {
    base.OnGUI();
    this.content = new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value);
  }
}
