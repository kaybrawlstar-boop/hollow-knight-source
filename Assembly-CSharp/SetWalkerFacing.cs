// Decompiled with JetBrains decompiler
// Type: SetWalkerFacing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetWalkerFacing : WalkerAction
{
  public FsmBool walkRight;
  public FsmBool randomStartDir;

  public override void Reset()
  {
    base.Reset();
    FsmBool fsmBool = new FsmBool();
    fsmBool.UseVariable = true;
    this.walkRight = fsmBool;
    this.randomStartDir = new FsmBool();
  }

  protected override void Apply(Walker walker)
  {
    if (this.randomStartDir.Value)
    {
      walker.ChangeFacing(Random.Range(0, 2) == 0 ? -1 : 1);
    }
    else
    {
      if (this.walkRight.IsNone)
        return;
      walker.ChangeFacing(this.walkRight.Value ? 1 : -1);
    }
  }
}
