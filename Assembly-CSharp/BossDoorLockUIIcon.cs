// Decompiled with JetBrains decompiler
// Type: BossDoorLockUIIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Animator))]
public class BossDoorLockUIIcon : MonoBehaviour
{
  public Image bossIcon;
  public float unlockAnimDelay = 1f;
  public float indexOffsetDelay = 0.25f;
  public AudioSource audioSourcePrefab;
  public AudioEvent unlockSound;
  private Animator animator;

  private void Awake() => this.animator = this.GetComponent<Animator>();

  public void SetUnlocked(bool unlocked, bool doUnlockAnim = false, int indexAnimOffset = 0)
  {
    if (unlocked)
      this.StartCoroutine((IEnumerator) this.PlayAnimWithDelay("Unlock", doUnlockAnim, doUnlockAnim ? this.unlockAnimDelay + this.indexOffsetDelay * (float) indexAnimOffset : 0.0f));
    else
      this.animator.Play("Locked");
  }

  private IEnumerator PlayAnimWithDelay(string anim, bool doAnim, float delay)
  {
    yield return (object) new WaitForSeconds(delay);
    if (doAnim)
    {
      this.animator.Play(anim);
      this.unlockSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    }
    else
      this.animator.Play(anim, 0, 1f);
  }
}
