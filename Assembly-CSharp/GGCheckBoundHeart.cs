// Decompiled with JetBrains decompiler
// Type: GGCheckBoundHeart
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class GGCheckBoundHeart : FSMUtility.CheckFsmStateAction
{
  public FsmInt healthNumber;
  public GGCheckBoundHeart.CheckSource checkSource;

  public override void Reset()
  {
    this.healthNumber = (FsmInt) null;
    this.checkSource = GGCheckBoundHeart.CheckSource.Regular;
    base.Reset();
  }

  public override bool IsTrue
  {
    get
    {
      int num = -1;
      switch (this.checkSource)
      {
        case GGCheckBoundHeart.CheckSource.Regular:
          num = this.healthNumber.Value;
          break;
        case GGCheckBoundHeart.CheckSource.Joni:
          num = (int) ((double) this.healthNumber.Value * 0.71428573131561279) + 1;
          break;
      }
      return BossSequenceController.BoundShell && num > BossSequenceController.BoundMaxHealth;
    }
  }

  public enum CheckSource
  {
    Regular,
    Joni,
  }
}
