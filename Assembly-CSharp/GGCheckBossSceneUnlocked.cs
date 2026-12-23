// Decompiled with JetBrains decompiler
// Type: GGCheckBossSceneUnlocked
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GGCheckBossSceneUnlocked : FSMUtility.CheckFsmStateAction
{
  [ObjectType(typeof (BossScene))]
  public FsmObject bossScene;
  public BossSceneCheckSource checkSource;

  public override void Reset()
  {
    base.Reset();
    this.bossScene = (FsmObject) null;
  }

  public override bool IsTrue
  {
    get
    {
      return !this.bossScene.IsNone && ((BossScene) this.bossScene.Value).IsUnlocked(this.checkSource);
    }
  }
}
