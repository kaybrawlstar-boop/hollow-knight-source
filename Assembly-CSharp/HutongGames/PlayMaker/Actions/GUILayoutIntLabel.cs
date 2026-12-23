// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutIntLabel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[HutongGames.PlayMaker.Tooltip("GUILayout Label for an Int Variable.")]
public class GUILayoutIntLabel : GUILayoutAction
{
  [HutongGames.PlayMaker.Tooltip("Text to put before the int variable.")]
  public FsmString prefix;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Int variable to display.")]
  public FsmInt intVariable;
  [HutongGames.PlayMaker.Tooltip("Optional GUIStyle in the active GUISKin.")]
  public FsmString style;

  public override void Reset()
  {
    base.Reset();
    this.prefix = (FsmString) "";
    this.style = (FsmString) "";
    this.intVariable = (FsmInt) null;
  }

  public override void OnGUI()
  {
    if (string.IsNullOrEmpty(this.style.Value))
      GUILayout.Label(new GUIContent(this.prefix.Value + this.intVariable.Value.ToString()), this.LayoutOptions);
    else
      GUILayout.Label(new GUIContent(this.prefix.Value + this.intVariable.Value.ToString()), (GUIStyle) this.style.Value, this.LayoutOptions);
  }
}
