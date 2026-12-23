// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatDivideV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Divides one Float by another.")]
public class FloatDivideV2 : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The float variable to divide.")]
  public FsmFloat floatVariable;
  [RequiredField]
  [Tooltip("Divide the float variable by this value.")]
  public FsmFloat divideBy;
  [Tooltip("Repeate every frame. Useful if the variables are changing.")]
  public bool everyFrame;
  public bool fixedUpdate;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.divideBy = (FsmFloat) null;
    this.everyFrame = false;
    this.fixedUpdate = false;
  }

  public override void OnEnter()
  {
    this.floatVariable.Value /= this.divideBy.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnUpdate()
  {
    if (this.fixedUpdate)
      return;
    this.floatVariable.Value /= this.divideBy.Value;
  }

  public override void OnFixedUpdate()
  {
    if (!this.fixedUpdate)
      return;
    this.floatVariable.Value /= this.divideBy.Value;
  }
}
