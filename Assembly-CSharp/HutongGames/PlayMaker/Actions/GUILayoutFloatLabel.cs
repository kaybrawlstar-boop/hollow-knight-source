// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutFloatLabel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[HutongGames.PlayMaker.Tooltip("GUILayout Label for a Float Variable.")]
public class GUILayoutFloatLabel : GUILayoutAction
{
  [HutongGames.PlayMaker.Tooltip("Text to put before the float variable.")]
  public FsmString prefix;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Float variable to display.")]
  public FsmFloat floatVariable;
  [HutongGames.PlayMaker.Tooltip("Optional GUIStyle in the active GUISKin.")]
  public FsmString style;

  public override void Reset()
  {
    base.Reset();
    this.prefix = (FsmString) "";
    this.style = (FsmString) "";
    this.floatVariable = (FsmFloat) null;
  }

  public override void OnGUI()
  {
    if (string.IsNullOrEmpty(this.style.Value))
      GUILayout.Label(new GUIContent(this.prefix.Value + this.floatVariable.Value.ToString()), this.LayoutOptions);
    else
      GUILayout.Label(new GUIContent(this.prefix.Value + this.floatVariable.Value.ToString()), (GUIStyle) this.style.Value, this.LayoutOptions);
  }
}
