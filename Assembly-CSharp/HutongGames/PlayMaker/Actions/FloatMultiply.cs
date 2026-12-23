// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatMultiply
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Multiplies one Float by another.")]
public class FloatMultiply : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The float variable to multiply.")]
  public FsmFloat floatVariable;
  [RequiredField]
  [Tooltip("Multiply the float variable by this value.")]
  public FsmFloat multiplyBy;
  [Tooltip("Repeat every frame. Useful if the variables are changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.multiplyBy = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.floatVariable.Value *= this.multiplyBy.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.floatVariable.Value *= this.multiplyBy.Value;
}
