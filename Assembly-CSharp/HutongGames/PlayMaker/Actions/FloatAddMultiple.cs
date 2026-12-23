// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatAddMultiple
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Adds multipe float variables to float variable.")]
public class FloatAddMultiple : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("The float variables to add.")]
  public FsmFloat[] floatVariables;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Add to this variable.")]
  public FsmFloat addTo;
  [Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.floatVariables = (FsmFloat[]) null;
    this.addTo = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoFloatAdd();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFloatAdd();

  private void DoFloatAdd()
  {
    for (int index = 0; index < this.floatVariables.Length; ++index)
      this.addTo.Value += this.floatVariables[index].Value;
  }
}
