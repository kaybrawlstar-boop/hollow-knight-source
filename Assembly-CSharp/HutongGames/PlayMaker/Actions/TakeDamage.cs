// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.TakeDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public class TakeDamage : FsmStateAction
{
  public FsmGameObject Target;
  public FsmInt AttackType;
  public FsmBool CircleDirection;
  public FsmInt DamageDealt;
  public FsmFloat Direction;
  public FsmBool IgnoreInvulnerable;
  public FsmFloat MagnitudeMultiplier;
  public FsmFloat MoveAngle;
  public FsmBool MoveDirection;
  public FsmFloat Multiplier;
  public FsmInt SpecialType;

  public override void Reset()
  {
    base.Reset();
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.Target = fsmGameObject;
    FsmInt fsmInt1 = new FsmInt();
    fsmInt1.UseVariable = true;
    this.AttackType = fsmInt1;
    FsmBool fsmBool1 = new FsmBool();
    fsmBool1.UseVariable = true;
    this.CircleDirection = fsmBool1;
    FsmInt fsmInt2 = new FsmInt();
    fsmInt2.UseVariable = true;
    this.DamageDealt = fsmInt2;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.Direction = fsmFloat1;
    FsmBool fsmBool2 = new FsmBool();
    fsmBool2.UseVariable = true;
    this.IgnoreInvulnerable = fsmBool2;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.MagnitudeMultiplier = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.MoveAngle = fsmFloat3;
    FsmBool fsmBool3 = new FsmBool();
    fsmBool3.UseVariable = true;
    this.MoveDirection = fsmBool3;
    FsmFloat fsmFloat4 = new FsmFloat();
    fsmFloat4.UseVariable = true;
    this.Multiplier = fsmFloat4;
    FsmInt fsmInt3 = new FsmInt();
    fsmInt3.UseVariable = true;
    this.SpecialType = fsmInt3;
  }

  public override void OnEnter()
  {
    HitTaker.Hit(this.Target.Value, ModHooks.OnHitInstanceBeforeHit(this.Fsm, new HitInstance()
    {
      Source = this.Owner,
      AttackType = (AttackTypes) this.AttackType.Value,
      CircleDirection = this.CircleDirection.Value,
      DamageDealt = this.DamageDealt.Value,
      Direction = this.Direction.Value,
      IgnoreInvulnerable = this.IgnoreInvulnerable.Value,
      MagnitudeMultiplier = this.MagnitudeMultiplier.Value,
      MoveAngle = this.MoveAngle.Value,
      MoveDirection = this.MoveDirection.Value,
      Multiplier = !this.Multiplier.IsNone ? this.Multiplier.Value : 1f,
      SpecialType = (SpecialTypes) this.SpecialType.Value,
      IsExtraDamage = false
    }));
    this.Finish();
  }
}
