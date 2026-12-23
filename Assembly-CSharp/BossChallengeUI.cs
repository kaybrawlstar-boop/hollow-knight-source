// Decompiled with JetBrains decompiler
// Type: BossChallengeUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class BossChallengeUI : MonoBehaviour
{
  private BossStatue bossStatue;
  public Text bossNameText;
  public Text descriptionText;
  [Space]
  public MenuSelectable firstSelected;
  public string closeStateName = "GG_Challenge_Close";
  public BossChallengeUI.ButtonDisplay tier1Button;
  public BossChallengeUI.ButtonDisplay tier2Button;
  public BossChallengeUI.ButtonDisplay tier3Button;
  public GameObject tier3UnlockEffect;
  public float tier3UnlockEffectDelay = 0.5f;
  private static int lastSelectedButton = -1;
  private Canvas canvas;
  private Animator animator;
  private CanvasGroup group;
  private bool started;

  public event BossChallengeUI.HideEvent OnCancel;

  public event BossChallengeUI.LevelSelectedEvent OnLevelSelected;

  private void Awake()
  {
    this.canvas = this.GetComponent<Canvas>();
    this.animator = this.GetComponent<Animator>();
    this.group = this.GetComponent<CanvasGroup>();
    if (!(bool) (UnityEngine.Object) this.group)
      return;
    this.group.alpha = 0.0f;
  }

  private void Start()
  {
    if (!(bool) (UnityEngine.Object) this.canvas || !(bool) (UnityEngine.Object) GameCameras.instance || !(bool) (UnityEngine.Object) GameCameras.instance.hudCamera)
      return;
    this.canvas.worldCamera = GameCameras.instance.hudCamera;
  }

  public void Setup(
    BossStatue bossStatue,
    string bossNameSheet,
    string bossNameKey,
    string descriptionSheet,
    string descriptionKey)
  {
    this.bossStatue = bossStatue;
    if ((bool) (UnityEngine.Object) this.bossNameText)
      this.bossNameText.text = Language.Language.Get(bossNameKey, bossNameSheet);
    if ((bool) (UnityEngine.Object) this.descriptionText)
      this.descriptionText.text = Language.Language.Get(descriptionKey, descriptionSheet);
    if (!bossStatue.hasNoTiers)
    {
      BossStatue.Completion completion = bossStatue.UsingDreamVersion ? bossStatue.DreamStatueState : bossStatue.StatueState;
      this.tier1Button.SetState(completion.completedTier1);
      this.tier2Button.SetState(completion.completedTier2);
      this.tier3Button.SetState(completion.completedTier3);
      this.tier1Button.SetupNavigation(true, completion.completedTier2 ? this.tier3Button : this.tier2Button, this.tier2Button);
      this.tier2Button.SetupNavigation(true, this.tier1Button, completion.completedTier2 ? this.tier3Button : this.tier1Button);
      this.tier3Button.SetupNavigation(completion.completedTier2, this.tier2Button, this.tier1Button);
      if ((bool) (UnityEngine.Object) this.tier3UnlockEffect && completion.completedTier2 && !completion.seenTier3Unlock)
        this.StartCoroutine((IEnumerator) this.ShowUnlockEffect());
      this.StartCoroutine((IEnumerator) this.SetFirstSelected());
    }
    else
      this.LoadBoss(0, false);
  }

  private IEnumerator ShowUnlockEffect()
  {
    BossStatue.Completion state = this.bossStatue.UsingDreamVersion ? this.bossStatue.DreamStatueState : this.bossStatue.StatueState;
    yield return (object) new WaitForSeconds(this.tier3UnlockEffectDelay);
    this.tier3UnlockEffect.SetActive(true);
    state.seenTier3Unlock = true;
    if (this.bossStatue.UsingDreamVersion)
      this.bossStatue.DreamStatueState = state;
    else
      this.bossStatue.StatueState = state;
  }

  private IEnumerator SetFirstSelected()
  {
    MenuSelectable select = this.firstSelected;
    switch (BossChallengeUI.lastSelectedButton)
    {
      case 0:
        if ((bool) (UnityEngine.Object) this.tier1Button.button && this.tier1Button.button.interactable)
        {
          select = this.tier1Button.button;
          break;
        }
        break;
      case 1:
        if ((bool) (UnityEngine.Object) this.tier2Button.button && this.tier2Button.button.interactable)
        {
          select = this.tier2Button.button;
          break;
        }
        break;
      case 2:
        if ((bool) (UnityEngine.Object) this.tier3Button.button && this.tier3Button.button.interactable)
        {
          select = this.tier3Button.button;
          break;
        }
        break;
    }
    if ((bool) (UnityEngine.Object) select)
    {
      select.ForceDeselect();
      yield return (object) null;
      select.DontPlaySelectSound = true;
      select.Select();
      InputHandler.Instance.StartUIInput();
    }
  }

  public void Hide() => this.Hide(true);

  public void Hide(bool doAnim)
  {
    if (doAnim)
    {
      this.StartCoroutine((IEnumerator) this.HideAnim());
    }
    else
    {
      if (this.OnCancel != null)
        this.OnCancel();
      this.gameObject.SetActive(false);
    }
  }

  private IEnumerator HideAnim()
  {
    if ((bool) (UnityEngine.Object) this.animator)
    {
      this.animator.Play(this.closeStateName);
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorClipInfo(0)[0].clip.length);
    }
    if ((bool) (UnityEngine.Object) this.tier3UnlockEffect)
      this.tier3UnlockEffect.SetActive(false);
    if (this.OnCancel != null)
      this.OnCancel();
    this.gameObject.SetActive(false);
  }

  public void LoadBoss(int level) => this.LoadBoss(level, true);

  public void LoadBoss(int level, bool doHideAnim)
  {
    BossScene bossScene = this.bossStatue.UsingDreamVersion ? this.bossStatue.dreamBossScene : this.bossStatue.bossScene;
    string levelName = bossScene.sceneName;
    switch (level)
    {
      case 0:
        levelName = bossScene.Tier1Scene;
        break;
      case 1:
        levelName = bossScene.Tier2Scene;
        break;
      case 2:
        levelName = bossScene.Tier3Scene;
        break;
    }
    if (!Application.CanStreamedLevelBeLoaded(levelName))
    {
      this.Hide(doHideAnim);
      Debug.LogError((object) $"Could not start boss scene. Scene: \"{levelName}\" does not exist!");
    }
    else
    {
      StaticVariableList.SetValue<string>("bossSceneToLoad", levelName);
      BossStatueLoadManager.RecordBossScene(bossScene);
      this.OnCancel = (BossChallengeUI.HideEvent) null;
      this.Hide(doHideAnim);
      GameManager.instance.playerData.SetStringSwappedArgs(this.bossStatue.dreamReturnGate.name, "bossReturnEntryGate");
      BossSceneController.SetupEvent = (BossSceneController.SetupEventDelegate) (self =>
      {
        self.BossLevel = level;
        self.DreamReturnEvent = "DREAM RETURN";
        self.OnBossesDead += (Action) (() =>
        {
          string fieldName = this.bossStatue.UsingDreamVersion ? this.bossStatue.dreamStatueStatePD : this.bossStatue.statueStatePD;
          BossStatue.Completion playerDataVariable = GameManager.instance.GetPlayerDataVariable<BossStatue.Completion>(fieldName);
          switch (level)
          {
            case 0:
              playerDataVariable.completedTier1 = true;
              break;
            case 1:
              playerDataVariable.completedTier2 = true;
              break;
            case 2:
              playerDataVariable.completedTier3 = true;
              break;
          }
          GameManager.instance.SetPlayerDataVariable<BossStatue.Completion>(fieldName, playerDataVariable);
          GameManager.instance.playerData.SetStringSwappedArgs(this.bossStatue.UsingDreamVersion ? this.bossStatue.dreamStatueStatePD : this.bossStatue.statueStatePD, "currentBossStatueCompletionKey");
          GameManager.instance.playerData.SetIntSwappedArgs(level, "bossStatueTargetLevel");
        });
        self.OnBossSceneComplete += (Action) (() => self.DoDreamReturn());
      });
      if (this.OnLevelSelected == null)
        return;
      this.OnLevelSelected();
    }
  }

  public void RecordLastSelected(int index) => BossChallengeUI.lastSelectedButton = index;

  public delegate void HideEvent();

  public delegate void LevelSelectedEvent();

  [Serializable]
  public class ButtonDisplay
  {
    public Image completeImage;
    public Image incompleteImage;
    public MenuSelectable button;
    public float enabledAlpha = 1f;
    public float disabledAlpha = 0.5f;

    public void SetupNavigation(
      bool isActive,
      BossChallengeUI.ButtonDisplay selectOnUp,
      BossChallengeUI.ButtonDisplay selectOnDown)
    {
      this.button.interactable = isActive;
      this.button.navigation = this.button.navigation with
      {
        selectOnUp = (Selectable) selectOnUp.button,
        selectOnDown = (Selectable) selectOnDown.button
      };
      CanvasGroup component = this.button.GetComponent<CanvasGroup>();
      if (!(bool) (UnityEngine.Object) component)
        return;
      component.alpha = isActive ? this.enabledAlpha : this.disabledAlpha;
    }

    public void SetState(bool isComplete)
    {
      if ((bool) (UnityEngine.Object) this.completeImage)
        this.completeImage.gameObject.SetActive(isComplete);
      if (!(bool) (UnityEngine.Object) this.incompleteImage)
        return;
      this.incompleteImage.gameObject.SetActive(!isComplete);
    }
  }
}
