// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Vector2Multiply
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[Tooltip("Multiplies a Vector2 variable by a Float.")]
public class Vector2Multiply : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector2 vector2Variable;
  [RequiredField]
  public FsmFloat multiplyBy;
  public bool everyFrame;

  public override void Reset()
  {
    this.vector2Variable = (FsmVector2) null;
    this.multiplyBy = (FsmFloat) 1f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.vector2Variable.Value *= this.multiplyBy.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.vector2Variable.Value *= this.multiplyBy.Value;
}
