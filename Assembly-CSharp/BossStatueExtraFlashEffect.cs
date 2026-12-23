// Decompiled with JetBrains decompiler
// Type: BossStatueExtraFlashEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BossStatueExtraFlashEffect : MonoBehaviour
{
  public BossStatueFlashEffect mainEffect;
  public float flashSequenceDelay = 2f;
  public TriggerEnterEvent triggerUnlockEvent;
  public float toggleEnableTime = 1.35f;
  public GameObject toggle;

  private void Start()
  {
    BossStatue componentInParent = this.GetComponentInParent<BossStatue>();
    if ((bool) (Object) componentInParent && !componentInParent.DreamStatueState.hasBeenSeen && !componentInParent.isAlwaysUnlockedDream)
    {
      this.toggle.SetActive(false);
      if (componentInParent.DreamStatueState.isUnlocked)
      {
        if (componentInParent.StatueState.isUnlocked && !componentInParent.StatueState.hasBeenSeen && (bool) (Object) this.mainEffect)
          this.mainEffect.OnFlashBegin += (BossStatueFlashEffect.FlashCompleteDelegate) (() => this.Invoke("DoAppear", this.flashSequenceDelay));
        else if ((bool) (Object) this.triggerUnlockEvent)
        {
          TriggerEnterEvent.CollisionEvent temp = (TriggerEnterEvent.CollisionEvent) null;
          temp += (TriggerEnterEvent.CollisionEvent) ((collision, sender) =>
          {
            this.DoAppear();
            this.triggerUnlockEvent.OnTriggerEntered -= temp;
          });
          this.triggerUnlockEvent.OnTriggerEntered += temp;
        }
      }
    }
    this.gameObject.SetActive(false);
  }

  private void DoAppear()
  {
    this.gameObject.SetActive(true);
    this.StartCoroutine((IEnumerator) this.AppearRoutine(this.toggle));
  }

  private IEnumerator AppearRoutine(GameObject toggle)
  {
    yield return (object) new WaitForSeconds(this.toggleEnableTime);
    toggle.SetActive(true);
  }
}
