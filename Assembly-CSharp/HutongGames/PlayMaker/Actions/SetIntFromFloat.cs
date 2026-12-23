// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetIntFromFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Sets the value of an integer variable using a float value.")]
public class SetIntFromFloat : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmInt intVariable;
  public FsmFloat floatValue;
  public bool everyFrame;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.floatValue = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.intVariable.Value = (int) this.floatValue.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.intVariable.Value = (int) this.floatValue.Value;
}
