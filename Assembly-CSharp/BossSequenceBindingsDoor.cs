// Decompiled with JetBrains decompiler
// Type: BossSequenceBindingsDoor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BossSequenceBindingsDoor : MonoBehaviour
{
  public string playerData = "blueRoomDoorUnlocked";
  public GameObject[] bindingIcons;
  public GameObject transitionPointDoor;
  public float doorEnableAnimDelay = 1f;
  public string unlockAnimation = "Unlock";
  public string unlockedAnimation = "Unlocked";
  private bool isUnlocked;
  private bool shouldBeUnlocked;
  private Animator animator;

  private void Awake() => this.animator = this.GetComponent<Animator>();

  private void Start()
  {
    if (GameManager.instance.GetPlayerDataBool(this.playerData))
    {
      this.SetUnlocked(true);
    }
    else
    {
      this.SetUnlocked(false);
      int num = BossSequenceBindingsDisplay.CountCompletedBindings();
      for (int index = 0; index < this.bindingIcons.Length; ++index)
        this.bindingIcons[index].SetActive(index < num);
      if (num < this.bindingIcons.Length)
        return;
      this.shouldBeUnlocked = true;
    }
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.isUnlocked || !this.shouldBeUnlocked)
      return;
    GameManager.instance.SetPlayerDataBool(this.playerData, true);
    this.SetUnlocked(true, true);
  }

  private void SetUnlocked(bool value, bool doUnlockAnimation = false)
  {
    this.isUnlocked = value;
    if (value)
    {
      if (doUnlockAnimation && (bool) (Object) this.animator)
      {
        this.StartCoroutine((IEnumerator) this.DoUnlockAnimation());
      }
      else
      {
        this.animator.Play(this.unlockedAnimation);
        if (!(bool) (Object) this.transitionPointDoor)
          return;
        this.transitionPointDoor.SetActive(true);
      }
    }
    else
    {
      if (!(bool) (Object) this.transitionPointDoor)
        return;
      this.transitionPointDoor.SetActive(false);
    }
  }

  private IEnumerator DoUnlockAnimation()
  {
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(HeroController.instance.gameObject, "Roar Lock");
    if ((bool) (Object) fsmOnGameObject)
      fsmOnGameObject.FsmVariables.FindFsmGameObject("Roar Object").Value = this.gameObject;
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR ENTER");
    this.animator.Play(this.unlockAnimation);
    yield return (object) null;
    yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR EXIT");
    if ((bool) (Object) this.transitionPointDoor)
      this.transitionPointDoor.SetActive(true);
  }
}
