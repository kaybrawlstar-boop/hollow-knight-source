// Decompiled with JetBrains decompiler
// Type: BossDoorCage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Animator))]
public class BossDoorCage : MonoBehaviour
{
  public BossSequenceDoor[] requiredComplete;
  public TriggerEnterEvent unlockTrigger;
  public string playerData = "bossDoorCageUnlocked";
  private Animator animator;
  private CameraControlAnimationEvents cameraShake;

  private void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.cameraShake = this.GetComponent<CameraControlAnimationEvents>();
  }

  private void Start()
  {
    if (GameManager.instance.GetPlayerDataBool(this.playerData))
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      if (!(bool) (Object) this.unlockTrigger)
        return;
      this.unlockTrigger.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collision, sender) => this.Unlock());
    }
  }

  private void Unlock()
  {
    if (GameManager.instance.GetPlayerDataBool(this.playerData))
      return;
    foreach (BossSequenceDoor bossSequenceDoor in this.requiredComplete)
    {
      if (!bossSequenceDoor.CurrentCompletion.completed)
        return;
    }
    GameManager.instance.SetPlayerDataBool(this.playerData, true);
    this.StartCoroutine((IEnumerator) this.UnlockRoutine());
  }

  private IEnumerator UnlockRoutine()
  {
    this.animator.Play("Unlock");
    yield return (object) null;
    yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
  }

  public void StartShakeLock()
  {
    if ((bool) (Object) this.cameraShake)
      this.cameraShake.SmallRumble();
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(HeroController.instance.gameObject, "Roar Lock");
    if ((bool) (Object) fsmOnGameObject)
      fsmOnGameObject.FsmVariables.FindFsmGameObject("Roar Object").Value = this.gameObject;
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR ENTER");
  }

  public void StopShakeLock()
  {
    if ((bool) (Object) this.cameraShake)
      this.cameraShake.StopRumble();
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR EXIT");
  }
}
