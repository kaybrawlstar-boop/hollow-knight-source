// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ReflectAngle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Reflect the selected angle horizontally or vertically.")]
public class ReflectAngle : FsmStateAction
{
  [RequiredField]
  [Tooltip("The angle to reflect. Must be expressed in degrees, ")]
  public FsmFloat angle;
  public bool reflectHorizontally;
  public bool reflectVertically;
  [Tooltip("Float to store the reflected angle in.")]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeResult;

  public override void Reset()
  {
    this.angle = (FsmFloat) null;
    this.reflectHorizontally = false;
    this.reflectVertically = false;
    this.storeResult = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.DoReflectAngle();
    this.Finish();
  }

  private void DoReflectAngle()
  {
    float num = this.angle.Value;
    if (this.reflectHorizontally)
      num = 180f - num;
    if (this.reflectVertically)
      num = -num;
    while ((double) num > 360.0)
      num -= 360f;
    while ((double) num < -360.0)
      num += 360f;
    this.storeResult.Value = num;
  }
}
