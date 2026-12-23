// Decompiled with JetBrains decompiler
// Type: BossSummaryUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class BossSummaryUI : MonoBehaviour
{
  public GameObject listItemTemplate;
  public Sprite[] stateSprites;
  public Sprite[] noTierStateSprites;
  public string defaultName = ".....";
  private Animator animator;

  private void Awake() => this.animator = this.GetComponent<Animator>();

  private void Start()
  {
    CanvasGroup component = this.GetComponent<CanvasGroup>();
    if (!(bool) (Object) component)
      return;
    component.alpha = 0.0f;
  }

  public void SetupUI(List<BossStatue> bossStatues)
  {
    this.listItemTemplate.SetActive(true);
    foreach (BossStatue bossStatue in bossStatues)
    {
      if (bossStatue.gameObject.activeInHierarchy)
      {
        this.CreateListItem(bossStatue);
        if ((bool) (Object) bossStatue && (bool) (Object) bossStatue.dreamBossScene)
          this.CreateListItem(bossStatue, true);
      }
    }
    this.listItemTemplate.SetActive(false);
  }

  private void CreateListItem(BossStatue bossStatue, bool isAlt = false)
  {
    BossStatue.Completion completion = (Object) bossStatue != (Object) null ? (isAlt ? bossStatue.DreamStatueState : bossStatue.StatueState) : BossStatue.Completion.None;
    if ((bool) (Object) this.listItemTemplate)
    {
      if (bossStatue.isHidden && !completion.completedTier1 && !completion.completedTier2 && !completion.completedTier3)
        return;
      GameObject gameObject = Object.Instantiate<GameObject>(this.listItemTemplate, this.listItemTemplate.transform.parent);
      gameObject.name = $"{this.listItemTemplate.name} ({((bool) (Object) bossStatue ? (object) bossStatue.gameObject.name : (object) "null")})";
      int index = 0;
      if (completion.completedTier3)
        index = 4;
      else if (completion.completedTier2)
        index = 3;
      else if (completion.completedTier1)
        index = 2;
      else if (completion.isUnlocked)
        index = 1;
      Image componentInChildren1 = gameObject.GetComponentInChildren<Image>();
      if ((bool) (Object) componentInChildren1)
      {
        if (bossStatue.hasNoTiers)
        {
          index = Mathf.Clamp(index, 0, 3);
          componentInChildren1.sprite = this.noTierStateSprites[index];
          componentInChildren1.SetNativeSize();
        }
        else if (index < this.stateSprites.Length && index >= 0)
        {
          componentInChildren1.sprite = this.stateSprites[index];
          componentInChildren1.SetNativeSize();
        }
      }
      Text componentInChildren2 = gameObject.GetComponentInChildren<Text>();
      if (!(bool) (Object) componentInChildren2)
        return;
      if (index > 0 && (bool) (Object) bossStatue)
        componentInChildren2.text = Language.Language.Get(isAlt ? bossStatue.dreamBossDetails.nameKey : bossStatue.bossDetails.nameKey, isAlt ? bossStatue.dreamBossDetails.nameSheet : bossStatue.bossDetails.nameSheet).GetProcessed(LocalisationHelper.FontSource.Trajan).ToUpper();
      else
        componentInChildren2.text = this.defaultName;
    }
    else
      Debug.LogError((object) "No List Item template assigned!", (Object) this);
  }

  public void Show()
  {
    this.gameObject.SetActive(true);
    FSMUtility.SendEventToGameObject(GameCameras.instance.hudCanvas, "OUT");
  }

  public void Hide() => this.StartCoroutine((IEnumerator) this.Close());

  private IEnumerator Close()
  {
    if ((bool) (Object) this.animator)
    {
      this.animator.Play(nameof (Close));
      yield return (object) null;
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
    }
    FSMUtility.SendEventToGameObject(GameCameras.instance.hudCanvas, "IN");
    this.gameObject.SetActive(false);
  }
}
