// Decompiled with JetBrains decompiler
// Type: ShowGodfinderIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;

#nullable disable
[ActionCategory("Hollow Knight")]
public class ShowGodfinderIcon : FsmStateAction
{
  public FsmFloat delay;
  [ObjectType(typeof (BossScene))]
  public FsmObject unlockBossScene;

  public override void Reset() => this.delay = (FsmFloat) null;

  public override void OnEnter()
  {
    GodfinderIcon.ShowIcon(this.delay.Value, this.unlockBossScene.Value as BossScene);
    if ((bool) this.unlockBossScene.Value && !GameManager.instance.playerData.GetVariable<List<string>>("unlockedBossScenes").Contains(this.unlockBossScene.Value.name))
      GameManager.instance.playerData.GetVariable<List<string>>("unlockedBossScenes").Add(this.unlockBossScene.Value.name);
    this.Finish();
  }
}
