// Decompiled with JetBrains decompiler
// Type: BossDoorLockUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BossDoorLockUI : MonoBehaviour
{
  public GameObject iconParent;
  private BossDoorLockUIIcon[] bossIcons;
  public CanvasGroup buttonPrompts;
  public float buttonPromptFadeTime = 2f;
  private Coroutine fadeRoutine;
  private Coroutine fadeButtonRoutine;
  private CanvasGroup group;
  private Animator animator;

  private void Awake()
  {
    this.group = this.GetComponent<CanvasGroup>();
    this.animator = this.GetComponent<Animator>();
    this.bossIcons = (bool) (Object) this.iconParent ? this.iconParent.GetComponentsInChildren<BossDoorLockUIIcon>() : new BossDoorLockUIIcon[0];
  }

  public void Show(BossSequenceDoor door)
  {
    this.group.alpha = 0.0f;
    this.gameObject.SetActive(true);
    if ((bool) (Object) door && (bool) (Object) door.bossSequence)
    {
      BossSequenceDoor.Completion currentCompletion = door.CurrentCompletion;
      foreach (BossDoorLockUIIcon bossIcon in this.bossIcons)
      {
        bossIcon.bossIcon.enabled = false;
        bossIcon.SetUnlocked(false);
      }
      int count = door.bossSequence.Count;
      int num1 = 0;
      int indexAnimOffset = 0;
      int num2 = 0;
      for (int index1 = 0; index1 < count; ++index1)
      {
        if (door.bossSequence.IsSceneHidden(index1))
        {
          --num1;
        }
        else
        {
          BossScene bossScene = door.bossSequence.GetBossScene(index1);
          string sceneObjectName = door.bossSequence.GetSceneObjectName(index1);
          int index2 = index1 + num1;
          num2 = index2;
          if (index2 < this.bossIcons.Length && (bool) (Object) this.bossIcons[index2])
          {
            this.bossIcons[index2].gameObject.SetActive(true);
            if ((bool) (Object) bossScene.DisplayIcon)
            {
              this.bossIcons[index2].bossIcon.enabled = true;
              this.bossIcons[index2].bossIcon.sprite = bossScene.DisplayIcon;
              this.bossIcons[index2].bossIcon.SetNativeSize();
            }
            if (bossScene.IsUnlocked(BossSceneCheckSource.Sequence))
            {
              if (currentCompletion.viewedBossSceneCompletions.Contains(sceneObjectName))
              {
                this.bossIcons[index2].SetUnlocked(true);
              }
              else
              {
                this.bossIcons[index2].SetUnlocked(true, true, indexAnimOffset);
                ++indexAnimOffset;
                currentCompletion.viewedBossSceneCompletions.Add(sceneObjectName);
              }
            }
          }
        }
      }
      for (int index = num2 + 1; index < this.bossIcons.Length; ++index)
        this.bossIcons[index].gameObject.SetActive(false);
      door.CurrentCompletion = currentCompletion;
    }
    if (this.fadeRoutine != null)
      this.StopCoroutine(this.fadeRoutine);
    this.fadeRoutine = this.StartCoroutine((IEnumerator) this.ShowRoutine());
    FSMUtility.SendEventToGameObject(GameCameras.instance.hudCanvas, "OUT");
  }

  public void Hide()
  {
    foreach (MonoBehaviour bossIcon in this.bossIcons)
      bossIcon.StopAllCoroutines();
    if (this.fadeRoutine != null)
      this.StopCoroutine(this.fadeRoutine);
    this.fadeRoutine = this.StartCoroutine((IEnumerator) this.HideRoutine());
  }

  private IEnumerator ShowRoutine()
  {
    if ((bool) (Object) this.buttonPrompts)
      this.buttonPrompts.alpha = 0.0f;
    if ((bool) (Object) this.animator)
    {
      this.animator.Play("Open");
      yield return (object) null;
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
    }
    this.group.alpha = 1f;
    if (this.fadeButtonRoutine != null)
      this.StopCoroutine(this.fadeButtonRoutine);
    this.fadeButtonRoutine = this.StartCoroutine((IEnumerator) this.FadeButtonPrompts(1f, this.buttonPromptFadeTime));
    yield return (object) this.fadeButtonRoutine;
    this.fadeRoutine = (Coroutine) null;
  }

  private IEnumerator HideRoutine()
  {
    if ((bool) (Object) this.animator)
    {
      this.animator.Play("Close");
      yield return (object) null;
      float length = this.animator.GetCurrentAnimatorStateInfo(0).length;
      if (this.fadeButtonRoutine != null)
        this.StopCoroutine(this.fadeButtonRoutine);
      this.fadeButtonRoutine = this.StartCoroutine((IEnumerator) this.FadeButtonPrompts(0.0f, length));
      yield return (object) new WaitForSeconds(length);
    }
    FSMUtility.SendEventToGameObject(GameCameras.instance.hudCanvas, "IN");
    this.gameObject.SetActive(false);
    this.fadeRoutine = (Coroutine) null;
  }

  private IEnumerator FadeButtonPrompts(float toAlpha, float time)
  {
    if ((bool) (Object) this.buttonPrompts)
    {
      float startAlpha = this.buttonPrompts.alpha;
      for (float elapsed = 0.0f; (double) elapsed < (double) time; elapsed += Time.deltaTime)
      {
        this.buttonPrompts.alpha = Mathf.Lerp(startAlpha, toAlpha, elapsed / time);
        yield return (object) null;
      }
      this.buttonPrompts.alpha = toAlpha;
    }
    this.fadeButtonRoutine = (Coroutine) null;
  }
}
