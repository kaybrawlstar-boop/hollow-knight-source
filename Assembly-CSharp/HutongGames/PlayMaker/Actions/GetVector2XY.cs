// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetVector2XY
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector2)]
[Tooltip("Get the XYZ channels of a Vector3 Variable and storew them in Float Variables.")]
public class GetVector2XY : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector2 vector2Variable;
  [UIHint(UIHint.Variable)]
  public FsmFloat storeX;
  [UIHint(UIHint.Variable)]
  public FsmFloat storeY;
  public bool everyFrame;

  public override void Reset()
  {
    this.vector2Variable = (FsmVector2) null;
    this.storeX = (FsmFloat) null;
    this.storeY = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetVector2XY();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetVector2XY();

  private void DoGetVector2XY()
  {
    if (this.vector2Variable == null)
      return;
    if (this.storeX != null)
      this.storeX.Value = this.vector2Variable.Value.x;
    if (this.storeY == null)
      return;
    this.storeY.Value = this.vector2Variable.Value.y;
  }
}
