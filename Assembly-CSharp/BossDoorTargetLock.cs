// Decompiled with JetBrains decompiler
// Type: BossDoorTargetLock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
[DefaultExecutionOrder(1)]
public class BossDoorTargetLock : MonoBehaviour
{
  public BossDoorTargetLock.BossDoorTarget[] targets;
  public string playerData = "finalBossDoorUnlocked";
  public TriggerEnterEvent unlockTrigger;
  public string unlockAnimation = "Unlock";
  public string unlockedAnimation = "Unlocked";
  private Animator animator;

  private bool IsUnlocked
  {
    get
    {
      return !string.IsNullOrEmpty(this.playerData) && GameManager.instance.GetPlayerDataBool(this.playerData);
    }
    set
    {
      if (!string.IsNullOrEmpty(this.playerData))
        GameManager.instance.SetPlayerDataBool(this.playerData, value);
      else
        Debug.LogError((object) "Can't save an empty PlayerData bool!", (UnityEngine.Object) this);
    }
  }

  private void Awake() => this.animator = this.GetComponent<Animator>();

  private void Start()
  {
    bool flag = true;
    foreach (BossDoorTargetLock.BossDoorTarget target in this.targets)
    {
      if (!target.Evaluate())
        flag = false;
    }
    if (this.IsUnlocked)
    {
      if (!(bool) (UnityEngine.Object) this.animator)
        return;
      this.animator.Play(this.unlockedAnimation);
    }
    else
    {
      if (!flag || !(bool) (UnityEngine.Object) this.unlockTrigger)
        return;
      TriggerEnterEvent.CollisionEvent temp = (TriggerEnterEvent.CollisionEvent) null;
      temp = (TriggerEnterEvent.CollisionEvent) ((collider, sender) =>
      {
        this.StartCoroutine((IEnumerator) this.UnlockSequence());
        this.unlockTrigger.OnTriggerEntered -= temp;
      });
      this.unlockTrigger.OnTriggerEntered += temp;
    }
  }

  private IEnumerator UnlockSequence()
  {
    if ((bool) (UnityEngine.Object) this.animator)
    {
      this.animator.Play(this.unlockAnimation);
      yield return (object) null;
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
    }
    this.IsUnlocked = true;
  }

  private void StartRoarLock()
  {
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(HeroController.instance.gameObject, "Roar Lock");
    if ((bool) (UnityEngine.Object) fsmOnGameObject)
      fsmOnGameObject.FsmVariables.FindFsmGameObject("Roar Object").Value = this.gameObject;
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR ENTER");
  }

  private void StopRoarLock()
  {
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR EXIT");
  }

  [Serializable]
  public class BossDoorTarget
  {
    public BossSequenceDoor door;
    public GameObject indicator;

    public bool Evaluate()
    {
      if (!(bool) (UnityEngine.Object) this.door || !(bool) (UnityEngine.Object) this.indicator)
        return false;
      bool completed = this.door.CurrentCompletion.completed;
      this.indicator.SetActive(completed);
      return completed;
    }
  }
}
