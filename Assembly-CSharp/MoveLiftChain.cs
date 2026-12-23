// Decompiled with JetBrains decompiler
// Type: MoveLiftChain
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight")]
public class MoveLiftChain : LiftChainAction
{
  public FsmBool goUp = new FsmBool();

  protected override void Apply(LiftChain liftChain)
  {
    if (this.goUp.IsNone)
      return;
    if (this.goUp.Value)
      liftChain.GoUp();
    else
      liftChain.GoDown();
  }
}
