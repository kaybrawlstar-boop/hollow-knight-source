// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetVector2XY
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Vector2")]
[HutongGames.PlayMaker.Tooltip("Sets the XY channels of a Vector2 Variable. To leave any channel unchanged, set variable to 'None'.")]
public class SetVector2XY : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector2 vector2Variable;
  [UIHint(UIHint.Variable)]
  public FsmVector2 vector2Value;
  public FsmFloat x;
  public FsmFloat y;
  public bool everyFrame;

  public override void Reset()
  {
    this.vector2Variable = (FsmVector2) null;
    this.vector2Value = (FsmVector2) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetVector2XY();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetVector2XY();

  private void DoSetVector2XY()
  {
    if (this.vector2Variable == null)
      return;
    Vector2 vector2 = this.vector2Variable.Value;
    if (!this.vector2Value.IsNone)
      vector2 = this.vector2Value.Value;
    if (!this.x.IsNone)
      vector2.x = this.x.Value;
    if (!this.y.IsNone)
      vector2.y = this.y.Value;
    this.vector2Variable.Value = vector2;
  }
}
