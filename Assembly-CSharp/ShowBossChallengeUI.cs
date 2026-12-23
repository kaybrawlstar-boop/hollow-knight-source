// Decompiled with JetBrains decompiler
// Type: ShowBossChallengeUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class ShowBossChallengeUI : FsmStateAction
{
  private static GameObject spawnedUI;
  public FsmGameObject prefab;
  public FsmString bossNameSheet;
  public FsmString bossNameKey;
  public FsmString descriptionSheet;
  public FsmString descriptionKey;
  public FsmEvent levelSelectedEvent;

  public override void Reset()
  {
    this.prefab = (FsmGameObject) null;
    this.bossNameSheet = (FsmString) null;
    this.bossNameKey = (FsmString) null;
    this.descriptionSheet = (FsmString) null;
    this.descriptionKey = (FsmString) null;
    this.levelSelectedEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if ((Object) ShowBossChallengeUI.spawnedUI == (Object) null && (bool) (Object) this.prefab.Value)
    {
      ShowBossChallengeUI.spawnedUI = Object.Instantiate<GameObject>(this.prefab.Value);
      ShowBossChallengeUI.spawnedUI.SetActive(false);
    }
    if ((bool) (Object) ShowBossChallengeUI.spawnedUI)
    {
      GameObject spawnedUi = ShowBossChallengeUI.spawnedUI;
      spawnedUi.transform.position = this.prefab.Value.transform.position;
      spawnedUi.SetActive(true);
      BossChallengeUI ui = spawnedUi.GetComponent<BossChallengeUI>();
      if ((bool) (Object) ui)
      {
        BossStatue componentInParent = this.Owner.GetComponentInParent<BossStatue>();
        BossChallengeUI.HideEvent temp1 = (BossChallengeUI.HideEvent) null;
        temp1 = (BossChallengeUI.HideEvent) (() =>
        {
          this.Finish();
          ui.OnCancel -= temp1;
        });
        ui.OnCancel += temp1;
        BossChallengeUI.LevelSelectedEvent temp2 = (BossChallengeUI.LevelSelectedEvent) null;
        temp2 = (BossChallengeUI.LevelSelectedEvent) (() =>
        {
          this.Fsm.Event(this.levelSelectedEvent);
          ui.OnLevelSelected -= temp2;
        });
        ui.OnLevelSelected += temp2;
        ui.Setup(componentInParent, this.bossNameSheet.Value, this.bossNameKey.Value, this.descriptionSheet.Value, this.descriptionKey.Value);
        return;
      }
    }
    this.Finish();
  }
}
