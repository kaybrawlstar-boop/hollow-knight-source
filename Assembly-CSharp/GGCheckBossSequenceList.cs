// Decompiled with JetBrains decompiler
// Type: GGCheckBossSequenceList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class GGCheckBossSequenceList : FSMUtility.CheckFsmStateAction
{
  [ObjectType(typeof (BossSequence))]
  public FsmObject tierList;

  public override void Reset()
  {
    this.tierList = (FsmObject) null;
    base.Reset();
  }

  public override bool IsTrue
  {
    get => BossSequenceController.CheckIfSequence((BossSequence) this.tierList.Value);
  }
}
