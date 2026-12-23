// Decompiled with JetBrains decompiler
// Type: SetWalkerSpeed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetWalkerSpeed : WalkerAction
{
  public FsmFloat walkSpeedL;
  public FsmFloat walkSpeedR;

  public override void Reset()
  {
    base.Reset();
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.walkSpeedL = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.walkSpeedR = fsmFloat2;
  }

  protected override void Apply(Walker walker)
  {
    if (!this.walkSpeedL.IsNone)
      walker.walkSpeedL = this.walkSpeedL.Value;
    if (this.walkSpeedR.IsNone)
      return;
    walker.walkSpeedR = this.walkSpeedR.Value;
  }
}
