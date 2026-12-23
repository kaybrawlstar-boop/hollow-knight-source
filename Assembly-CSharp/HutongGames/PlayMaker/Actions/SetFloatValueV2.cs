// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetFloatValueV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Sets the value of a Float Variable.")]
public class SetFloatValueV2 : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat floatVariable;
  [RequiredField]
  public FsmFloat floatValue;
  public bool everyFrame;
  public FsmBool activeBool;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.floatValue = (FsmFloat) null;
    this.everyFrame = false;
    this.activeBool = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.activeBool.IsNone || this.activeBool.Value)
      this.floatVariable.Value = this.floatValue.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (!this.activeBool.IsNone && !this.activeBool.Value)
      return;
    this.floatVariable.Value = this.floatValue.Value;
  }
}
