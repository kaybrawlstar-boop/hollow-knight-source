// Decompiled with JetBrains decompiler
// Type: StartWalker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight")]
public class StartWalker : WalkerAction
{
  public FsmBool walkRight;

  public override void Reset()
  {
    base.Reset();
    FsmBool fsmBool = new FsmBool();
    fsmBool.UseVariable = true;
    this.walkRight = fsmBool;
  }

  protected override void Apply(Walker walker)
  {
    if (this.walkRight.IsNone)
      walker.StartMoving();
    else
      walker.Go(this.walkRight.Value ? 1 : -1);
    walker.ClearTurnCooldown();
  }
}
