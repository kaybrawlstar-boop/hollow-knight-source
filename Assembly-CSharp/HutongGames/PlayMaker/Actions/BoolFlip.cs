// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BoolFlip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Flips the value of a Bool Variable.")]
public class BoolFlip : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Bool variable to flip.")]
  public FsmBool boolVariable;

  public override void Reset() => this.boolVariable = (FsmBool) null;

  public override void OnEnter()
  {
    this.boolVariable.Value = !this.boolVariable.Value;
    this.Finish();
  }
}
