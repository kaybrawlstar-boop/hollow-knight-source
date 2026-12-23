// Decompiled with JetBrains decompiler
// Type: ShowBossDoorChallengeUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class ShowBossDoorChallengeUI : FsmStateAction
{
  private static BossDoorChallengeUI spawnedUI;
  public FsmOwnerDefault targetDoor;
  public FsmGameObject prefab;
  public FsmEvent cancelEvent;
  public FsmEvent challengeEvent;

  public override void Reset()
  {
    this.targetDoor = (FsmOwnerDefault) null;
    this.prefab = (FsmGameObject) null;
    this.challengeEvent = (FsmEvent) null;
    this.cancelEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if ((Object) ShowBossDoorChallengeUI.spawnedUI == (Object) null && (bool) (Object) this.prefab.Value)
    {
      GameObject gameObject = Object.Instantiate<GameObject>(this.prefab.Value);
      ShowBossDoorChallengeUI.spawnedUI = gameObject.GetComponent<BossDoorChallengeUI>();
      gameObject.SetActive(false);
    }
    if (!(bool) (Object) ShowBossDoorChallengeUI.spawnedUI)
      return;
    GameObject safe = this.targetDoor.GetSafe((FsmStateAction) this);
    BossSequenceDoor component = (bool) (Object) safe ? safe.GetComponent<BossSequenceDoor>() : (BossSequenceDoor) null;
    ShowBossDoorChallengeUI.spawnedUI.Setup(component);
    ShowBossDoorChallengeUI.spawnedUI.Show();
    BossDoorChallengeUI.HideEvent temp1 = (BossDoorChallengeUI.HideEvent) null;
    temp1 = (BossDoorChallengeUI.HideEvent) (() =>
    {
      this.Fsm.Event(this.cancelEvent);
      ShowBossDoorChallengeUI.spawnedUI.OnHidden -= temp1;
    });
    ShowBossDoorChallengeUI.spawnedUI.OnHidden += temp1;
    BossDoorChallengeUI.BeginEvent temp2 = (BossDoorChallengeUI.BeginEvent) null;
    temp2 = (BossDoorChallengeUI.BeginEvent) (() =>
    {
      this.Fsm.Event(this.challengeEvent);
      ShowBossDoorChallengeUI.spawnedUI.OnBegin -= temp2;
    });
    ShowBossDoorChallengeUI.spawnedUI.OnBegin += temp2;
  }
}
