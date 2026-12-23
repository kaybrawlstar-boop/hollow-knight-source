// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.SaveSlotButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

[Serializable]
public class SaveSlotButton : 
  MenuButton,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler,
  ISubmitHandler,
  IPointerClickHandler
{
  private bool verboseMode;
  [Header("Slot Number")]
  public SaveSlotButton.SaveSlot saveSlot;
  [Header("Animation")]
  public Animator topFleur;
  public Animator highlight;
  [Header("Canvas Groups")]
  public CanvasGroup newGameText;
  public CanvasGroup saveCorruptedText;
  public CanvasGroup loadingText;
  public CanvasGroup activeSaveSlot;
  public CanvasGroup clearSaveButton;
  public CanvasGroup clearSavePrompt;
  public CanvasGroup backgroundCg;
  public CanvasGroup slotNumberText;
  public CanvasGroup myCanvasGroup;
  public CanvasGroup defeatedText;
  public CanvasGroup defeatedBackground;
  public CanvasGroup brokenSteelOrb;
  [Header("Text Elements")]
  public Text geoText;
  public Text locationText;
  public Text playTimeText;
  public Text completionText;
  [Header("Soul Orbs")]
  public CanvasGroup normalSoulOrbCg;
  public CanvasGroup hardcoreSoulOrbCg;
  public CanvasGroup ggSoulOrbCg;
  [Header("Visual Elements")]
  public Image background;
  public Image soulOrbIcon;
  public SaveProfileHealthBar healthSlots;
  public Image geoIcon;
  public SaveProfileMPSlots mpSlots;
  public SaveSlotBackgrounds saveSlots;
  [Header("Raycast Blocker")]
  public GameObject clearSaveBlocker;
  private GameManager gm;
  private UIManager ui;
  private InputHandler ih;
  public SaveSlotButton.SaveFileStates saveFileState;
  private PreselectOption clearSavePromptHighlight;
  [SerializeField]
  private SaveStats saveStats;
  private Navigation noNav;
  private Navigation fullSlotNav;
  private Navigation emptySlotNav;
  private IEnumerator currentLoadingTextFadeIn;
  private bool didLoadSaveStats;
  private CoroutineQueue coroutineQueue;

  public SaveSlotButton.SlotState state { get; private set; }

  private int SaveSlotIndex
  {
    get
    {
      switch (this.saveSlot)
      {
        case SaveSlotButton.SaveSlot.SLOT_1:
          return 1;
        case SaveSlotButton.SaveSlot.SLOT_2:
          return 2;
        case SaveSlotButton.SaveSlot.SLOT_3:
          return 3;
        case SaveSlotButton.SaveSlot.SLOT_4:
          return 4;
        default:
          return 0;
      }
    }
  }

  private void Awake()
  {
    this.gm = GameManager.instance;
    this.clearSavePromptHighlight = this.clearSavePrompt.GetComponent<PreselectOption>();
    this.coroutineQueue = new CoroutineQueue((MonoBehaviour) this.gm);
    this.SetupNavs();
  }

  private new void OnEnable()
  {
    if (this.saveStats == null || this.saveFileState != SaveSlotButton.SaveFileStates.LoadedStats)
      return;
    this.PresentSaveSlot(this.saveStats);
  }

  private void Start()
  {
    if (!Application.isPlaying)
      return;
    this.ui = UIManager.instance;
    this.ih = this.gm.inputHandler;
    this.HookUpAudioPlayer();
  }

  public void Prepare(GameManager gameManager, bool isReload = false)
  {
    if (this.saveFileState != SaveSlotButton.SaveFileStates.NotStarted && (!isReload || this.saveFileState != SaveSlotButton.SaveFileStates.Corrupted))
      return;
    this.ChangeSaveFileState(SaveSlotButton.SaveFileStates.OperationInProgress);
    Platform.Current.IsSaveSlotInUse(this.SaveSlotIndex, (Action<bool>) (fileExists =>
    {
      if (!fileExists)
        this.ChangeSaveFileState(SaveSlotButton.SaveFileStates.Empty);
      else
        gameManager.GetSaveStatsForSlot(this.SaveSlotIndex, (Action<SaveStats>) (saveStats =>
        {
          if (saveStats == null)
          {
            this.ChangeSaveFileState(SaveSlotButton.SaveFileStates.Corrupted);
          }
          else
          {
            this.saveStats = saveStats;
            this.ChangeSaveFileState(SaveSlotButton.SaveFileStates.LoadedStats);
          }
        }));
    }));
  }

  public void ClearCache()
  {
    this.saveFileState = SaveSlotButton.SaveFileStates.NotStarted;
    this.saveStats = (SaveStats) null;
  }

  private void ChangeSaveFileState(SaveSlotButton.SaveFileStates nextSaveFileState)
  {
    this.saveFileState = nextSaveFileState;
    if (!this.isActiveAndEnabled)
      return;
    this.ShowRelevantModeForSaveFileState();
  }

  public new void OnSubmit(BaseEventData eventData)
  {
    if (this.saveFileState == SaveSlotButton.SaveFileStates.LoadedStats)
    {
      if (this.saveStats.permadeathMode == 2)
      {
        this.ForceDeselect();
        this.ClearSavePrompt();
      }
      else
        this.gm.LoadGameFromUI(this.SaveSlotIndex);
      base.OnSubmit(eventData);
    }
    else if (this.saveFileState == SaveSlotButton.SaveFileStates.Empty)
    {
      this.gm.profileID = this.SaveSlotIndex;
      if (this.gm.GetStatusRecordInt("RecPermadeathMode") == 1 || this.gm.GetStatusRecordInt("RecBossRushMode") == 1)
        this.ui.UIGoToPlayModeMenu();
      else
        this.ui.StartNewGame();
      base.OnSubmit(eventData);
    }
    else
    {
      if (this.saveFileState != SaveSlotButton.SaveFileStates.Corrupted)
        return;
      this.StartCoroutine((IEnumerator) this.ReloadCorrupted());
    }
  }

  protected IEnumerator ReloadCorrupted()
  {
    this.ih.StopUIInput();
    this.Prepare(this.gm, true);
    while (this.saveFileState == SaveSlotButton.SaveFileStates.OperationInProgress)
      yield return (object) null;
    this.ih.StartUIInput();
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public new void OnSelect(BaseEventData eventData)
  {
    this.highlight.ResetTrigger("hide");
    this.highlight.SetTrigger("show");
    if ((UnityEngine.Object) this.leftCursor != (UnityEngine.Object) null)
    {
      this.leftCursor.ResetTrigger("hide");
      this.leftCursor.SetTrigger("show");
    }
    if ((UnityEngine.Object) this.rightCursor != (UnityEngine.Object) null)
    {
      this.rightCursor.ResetTrigger("hide");
      this.rightCursor.SetTrigger("show");
    }
    base.OnSelect(eventData);
    if (this.interactable)
      return;
    try
    {
      this.uiAudioPlayer.PlaySelect();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"{this.name} doesn't have a select sound specified. {ex?.ToString()}");
    }
  }

  public new void OnDeselect(BaseEventData eventData)
  {
    this.StartCoroutine((IEnumerator) this.ValidateDeselect());
  }

  public void ShowRelevantModeForSaveFileState()
  {
    switch (this.saveFileState)
    {
      case SaveSlotButton.SaveFileStates.Empty:
        this.coroutineQueue.Enqueue(this.AnimateToSlotState(SaveSlotButton.SlotState.EMPTY_SLOT));
        break;
      case SaveSlotButton.SaveFileStates.LoadedStats:
        if (this.saveStats.permadeathMode == 2)
        {
          this.coroutineQueue.Enqueue(this.AnimateToSlotState(SaveSlotButton.SlotState.DEFEATED));
          break;
        }
        this.coroutineQueue.Enqueue(this.AnimateToSlotState(SaveSlotButton.SlotState.SAVE_PRESENT));
        break;
      case SaveSlotButton.SaveFileStates.Corrupted:
        this.coroutineQueue.Enqueue(this.AnimateToSlotState(SaveSlotButton.SlotState.CORRUPTED));
        break;
      default:
        this.coroutineQueue.Enqueue(this.AnimateToSlotState(SaveSlotButton.SlotState.OPERATION_IN_PROGRESS));
        break;
    }
  }

  public void HideSaveSlot()
  {
    this.coroutineQueue.Enqueue(this.AnimateToSlotState(SaveSlotButton.SlotState.HIDDEN));
  }

  public void ClearSavePrompt()
  {
    this.coroutineQueue.Enqueue(this.AnimateToSlotState(SaveSlotButton.SlotState.CLEAR_PROMPT));
  }

  public void CancelClearSave()
  {
    if (this.state != SaveSlotButton.SlotState.CLEAR_PROMPT)
      return;
    this.ShowRelevantModeForSaveFileState();
  }

  public void ClearSaveFile()
  {
    this.gm.ClearSaveFile(this.SaveSlotIndex, (Action<bool>) (didClear => { }));
    this.saveStats = (SaveStats) null;
    this.ChangeSaveFileState(SaveSlotButton.SaveFileStates.Empty);
  }

  private IEnumerator FadeInCanvasGroupAfterDelay(float delay, CanvasGroup cg)
  {
    for (float timer = 0.0f; (double) timer < (double) delay; timer += Time.unscaledDeltaTime)
      yield return (object) null;
    yield return (object) this.ui.FadeInCanvasGroup(cg);
  }

  private IEnumerator AnimateToSlotState(SaveSlotButton.SlotState nextState)
  {
    SaveSlotButton.SlotState state = this.state;
    if (state != nextState)
    {
      if (this.currentLoadingTextFadeIn != null)
      {
        this.StopCoroutine((IEnumerator) this.currentLoadingTextFadeIn);
        this.currentLoadingTextFadeIn = (IEnumerator) null;
      }
      if (this.verboseMode)
        Debug.LogFormat("{0} SetState: {1} -> {2}", (object) this.name, (object) this.state, (object) nextState);
      this.state = nextState;
      switch (nextState)
      {
        case SaveSlotButton.SlotState.HIDDEN:
        case SaveSlotButton.SlotState.OPERATION_IN_PROGRESS:
          this.navigation = this.noNav;
          break;
        case SaveSlotButton.SlotState.EMPTY_SLOT:
          this.navigation = this.emptySlotNav;
          break;
        case SaveSlotButton.SlotState.SAVE_PRESENT:
        case SaveSlotButton.SlotState.CORRUPTED:
        case SaveSlotButton.SlotState.DEFEATED:
          this.navigation = this.fullSlotNav;
          break;
      }
      switch (state)
      {
        case SaveSlotButton.SlotState.HIDDEN:
          switch (nextState)
          {
            case SaveSlotButton.SlotState.OPERATION_IN_PROGRESS:
              this.topFleur.ResetTrigger("hide");
              this.topFleur.SetTrigger("show");
              yield return (object) new WaitForSeconds(0.2f);
              this.StartCoroutine((IEnumerator) (this.currentLoadingTextFadeIn = this.FadeInCanvasGroupAfterDelay(5f, this.loadingText)));
              yield break;
            case SaveSlotButton.SlotState.EMPTY_SLOT:
              this.topFleur.ResetTrigger("hide");
              this.topFleur.SetTrigger("show");
              yield return (object) new WaitForSeconds(0.2f);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.newGameText));
              yield break;
            case SaveSlotButton.SlotState.SAVE_PRESENT:
              this.topFleur.ResetTrigger("hide");
              this.topFleur.SetTrigger("show");
              yield return (object) new WaitForSeconds(0.2f);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.backgroundCg));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.activeSaveSlot));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              yield break;
            case SaveSlotButton.SlotState.CORRUPTED:
              this.topFleur.ResetTrigger("hide");
              this.topFleur.SetTrigger("show");
              yield return (object) new WaitForSeconds(0.2f);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.saveCorruptedText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              this.myCanvasGroup.blocksRaycasts = true;
              yield break;
            case SaveSlotButton.SlotState.DEFEATED:
              this.topFleur.ResetTrigger("hide");
              this.topFleur.SetTrigger("show");
              yield return (object) new WaitForSeconds(0.2f);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.defeatedBackground));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.defeatedText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.brokenSteelOrb));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              this.myCanvasGroup.blocksRaycasts = true;
              yield break;
            default:
              yield break;
          }
        case SaveSlotButton.SlotState.OPERATION_IN_PROGRESS:
          switch (nextState)
          {
            case SaveSlotButton.SlotState.EMPTY_SLOT:
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.loadingText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.newGameText));
              yield break;
            case SaveSlotButton.SlotState.SAVE_PRESENT:
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.loadingText));
              if (this.saveStats != null)
                this.PresentSaveSlot(this.saveStats);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.backgroundCg));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.activeSaveSlot));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              yield break;
            case SaveSlotButton.SlotState.CORRUPTED:
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.loadingText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.saveCorruptedText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              this.myCanvasGroup.blocksRaycasts = true;
              yield break;
            case SaveSlotButton.SlotState.DEFEATED:
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.loadingText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.defeatedBackground));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.defeatedText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.brokenSteelOrb));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              this.myCanvasGroup.blocksRaycasts = true;
              yield break;
            default:
              yield break;
          }
        case SaveSlotButton.SlotState.EMPTY_SLOT:
          if (nextState != SaveSlotButton.SlotState.HIDDEN)
            break;
          this.topFleur.ResetTrigger("show");
          this.topFleur.SetTrigger("hide");
          yield return (object) new WaitForSeconds(0.2f);
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.slotNumberText));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.backgroundCg));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.newGameText));
          break;
        case SaveSlotButton.SlotState.SAVE_PRESENT:
          if (nextState == SaveSlotButton.SlotState.CLEAR_PROMPT)
          {
            this.ih.StopUIInput();
            this.interactable = false;
            this.myCanvasGroup.blocksRaycasts = false;
            this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.slotNumberText));
            this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.activeSaveSlot));
            this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.backgroundCg));
            yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSaveButton));
            this.clearSaveButton.blocksRaycasts = false;
            this.clearSaveBlocker.SetActive(true);
            yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSavePrompt));
            this.clearSavePrompt.interactable = true;
            this.clearSavePrompt.blocksRaycasts = true;
            this.clearSavePromptHighlight.HighlightDefault();
            this.ih.StartUIInput();
            break;
          }
          if (nextState != SaveSlotButton.SlotState.HIDDEN)
            break;
          this.topFleur.ResetTrigger("show");
          this.topFleur.SetTrigger("hide");
          yield return (object) new WaitForSeconds(0.2f);
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.slotNumberText));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.backgroundCg));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.activeSaveSlot));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSaveButton));
          this.clearSaveButton.blocksRaycasts = false;
          break;
        case SaveSlotButton.SlotState.CORRUPTED:
          switch (nextState)
          {
            case SaveSlotButton.SlotState.HIDDEN:
              this.topFleur.ResetTrigger("show");
              this.topFleur.SetTrigger("hide");
              yield return (object) new WaitForSeconds(0.2f);
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.saveCorruptedText));
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = false;
              yield break;
            case SaveSlotButton.SlotState.OPERATION_IN_PROGRESS:
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.saveCorruptedText));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSaveButton));
              this.StartCoroutine((IEnumerator) (this.currentLoadingTextFadeIn = this.FadeInCanvasGroupAfterDelay(5f, this.loadingText)));
              yield break;
            case SaveSlotButton.SlotState.CLEAR_PROMPT:
              this.ih.StopUIInput();
              this.interactable = false;
              this.myCanvasGroup.blocksRaycasts = false;
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.saveCorruptedText));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = false;
              this.clearSaveBlocker.SetActive(true);
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSavePrompt));
              this.clearSavePrompt.interactable = true;
              this.clearSavePrompt.blocksRaycasts = true;
              this.clearSavePromptHighlight.HighlightDefault();
              this.interactable = false;
              this.myCanvasGroup.blocksRaycasts = false;
              this.ih.StartUIInput();
              yield break;
            default:
              yield break;
          }
        case SaveSlotButton.SlotState.CLEAR_PROMPT:
          switch (nextState)
          {
            case SaveSlotButton.SlotState.HIDDEN:
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSavePrompt));
              yield break;
            case SaveSlotButton.SlotState.EMPTY_SLOT:
              this.ih.StopUIInput();
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.backgroundCg));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSavePrompt));
              this.clearSavePrompt.interactable = false;
              this.clearSavePrompt.blocksRaycasts = false;
              this.clearSaveBlocker.SetActive(false);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.newGameText));
              this.myCanvasGroup.blocksRaycasts = true;
              this.Select();
              this.ih.StartUIInput();
              yield break;
            case SaveSlotButton.SlotState.SAVE_PRESENT:
              this.ih.StopUIInput();
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSavePrompt));
              this.clearSaveBlocker.SetActive(false);
              this.clearSavePrompt.interactable = false;
              this.clearSavePrompt.blocksRaycasts = false;
              if (this.saveStats != null)
                this.PresentSaveSlot(this.saveStats);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.activeSaveSlot));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.backgroundCg));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              this.interactable = true;
              this.myCanvasGroup.blocksRaycasts = true;
              this.Select();
              this.ih.StartUIInput();
              yield break;
            case SaveSlotButton.SlotState.CORRUPTED:
              this.ih.StopUIInput();
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSavePrompt));
              this.clearSavePrompt.interactable = false;
              this.clearSavePrompt.blocksRaycasts = false;
              this.clearSaveBlocker.SetActive(false);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.slotNumberText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.saveCorruptedText));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              this.myCanvasGroup.blocksRaycasts = true;
              this.Select();
              this.ih.StartUIInput();
              yield break;
            case SaveSlotButton.SlotState.DEFEATED:
              this.ih.StopUIInput();
              this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.backgroundCg));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSavePrompt));
              this.clearSavePrompt.interactable = false;
              this.clearSavePrompt.blocksRaycasts = false;
              this.clearSaveBlocker.SetActive(false);
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.defeatedBackground));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.defeatedText));
              this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.brokenSteelOrb));
              yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSaveButton));
              this.clearSaveButton.blocksRaycasts = true;
              this.myCanvasGroup.blocksRaycasts = true;
              this.Select();
              this.ih.StartUIInput();
              yield break;
            default:
              yield break;
          }
        case SaveSlotButton.SlotState.DEFEATED:
          if (nextState == SaveSlotButton.SlotState.CLEAR_PROMPT)
          {
            this.ih.StopUIInput();
            this.interactable = false;
            this.myCanvasGroup.blocksRaycasts = false;
            this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.defeatedBackground));
            this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.defeatedText));
            this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.brokenSteelOrb));
            yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSaveButton));
            this.clearSaveButton.blocksRaycasts = false;
            this.clearSaveBlocker.SetActive(true);
            yield return (object) this.StartCoroutine((IEnumerator) this.ui.FadeInCanvasGroup(this.clearSavePrompt));
            this.clearSavePrompt.interactable = true;
            this.clearSavePrompt.blocksRaycasts = true;
            this.clearSavePromptHighlight.HighlightDefault();
            this.interactable = false;
            this.myCanvasGroup.blocksRaycasts = false;
            this.ih.StartUIInput();
            break;
          }
          if (nextState != SaveSlotButton.SlotState.HIDDEN)
            break;
          this.topFleur.ResetTrigger("show");
          this.topFleur.SetTrigger("hide");
          yield return (object) new WaitForSeconds(0.2f);
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.slotNumberText));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.backgroundCg));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.activeSaveSlot));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.defeatedBackground));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.defeatedText));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.brokenSteelOrb));
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.clearSaveButton));
          this.clearSaveButton.blocksRaycasts = false;
          break;
        default:
          if (state != SaveSlotButton.SlotState.OPERATION_IN_PROGRESS || nextState != SaveSlotButton.SlotState.HIDDEN)
            break;
          this.topFleur.ResetTrigger("show");
          this.topFleur.SetTrigger("hide");
          yield return (object) new WaitForSeconds(0.2f);
          this.StartCoroutine((IEnumerator) this.ui.FadeOutCanvasGroup(this.loadingText));
          break;
      }
    }
  }

  private void PresentSaveSlot(SaveStats saveStats)
  {
    this.geoIcon.enabled = true;
    this.geoText.enabled = true;
    this.completionText.enabled = true;
    if (saveStats.bossRushMode)
    {
      this.normalSoulOrbCg.alpha = 0.0f;
      this.hardcoreSoulOrbCg.alpha = 0.0f;
      this.ggSoulOrbCg.alpha = 1f;
      this.healthSlots.showHealth(saveStats.maxHealth, false);
      this.playTimeText.text = saveStats.GetPlaytimeHHMM();
      this.mpSlots.showMPSlots(saveStats.GetMPSlotsVisible(), false);
      this.geoIcon.enabled = false;
      this.geoText.enabled = false;
      this.completionText.enabled = false;
      AreaBackground background = this.saveSlots.GetBackground(MapZone.GODS_GLORY);
      if (background != null)
        this.background.sprite = background.backgroundImage;
    }
    else if (saveStats.permadeathMode == 0)
    {
      this.normalSoulOrbCg.alpha = 1f;
      this.hardcoreSoulOrbCg.alpha = 0.0f;
      this.ggSoulOrbCg.alpha = 0.0f;
      this.healthSlots.showHealth(saveStats.maxHealth, false);
      this.geoText.text = saveStats.geo.ToString();
      this.completionText.text = !saveStats.unlockedCompletionRate ? "" : saveStats.completionPercentage.ToString() + "%";
      this.playTimeText.text = saveStats.GetPlaytimeHHMM();
      this.mpSlots.showMPSlots(saveStats.GetMPSlotsVisible(), false);
      AreaBackground background = this.saveSlots.GetBackground(saveStats.mapZone);
      if (background != null)
        this.background.sprite = background.backgroundImage;
    }
    else if (saveStats.permadeathMode == 1)
    {
      this.normalSoulOrbCg.alpha = 0.0f;
      this.hardcoreSoulOrbCg.alpha = 1f;
      this.ggSoulOrbCg.alpha = 0.0f;
      this.healthSlots.showHealth(saveStats.maxHealth, true);
      this.geoText.text = saveStats.geo.ToString();
      this.completionText.text = !saveStats.unlockedCompletionRate ? "" : saveStats.completionPercentage.ToString() + "%";
      this.playTimeText.text = saveStats.GetPlaytimeHHMM();
      this.mpSlots.showMPSlots(saveStats.GetMPSlotsVisible(), true);
      AreaBackground background = this.saveSlots.GetBackground(saveStats.mapZone);
      if (background != null)
        this.background.sprite = background.backgroundImage;
    }
    else if (saveStats.permadeathMode == 2)
    {
      this.normalSoulOrbCg.alpha = 0.0f;
      this.hardcoreSoulOrbCg.alpha = 0.0f;
      this.ggSoulOrbCg.alpha = 0.0f;
    }
    this.locationText.text = this.gm.GetFormattedMapZoneString(saveStats.mapZone).Replace("<br>", Environment.NewLine);
  }

  private void SetupNavs()
  {
    this.noNav = new Navigation()
    {
      mode = Navigation.Mode.Explicit,
      selectOnLeft = (Selectable) null,
      selectOnRight = (Selectable) null,
      selectOnUp = this.navigation.selectOnUp,
      selectOnDown = this.navigation.selectOnDown
    };
    this.emptySlotNav = new Navigation()
    {
      mode = Navigation.Mode.Explicit,
      selectOnRight = (Selectable) null,
      selectOnUp = this.navigation.selectOnUp,
      selectOnDown = this.navigation.selectOnDown
    };
    this.fullSlotNav = new Navigation()
    {
      mode = Navigation.Mode.Explicit,
      selectOnRight = (Selectable) this.clearSaveButton.GetComponent<ClearSaveButton>(),
      selectOnUp = this.navigation.selectOnUp,
      selectOnDown = this.navigation.selectOnDown
    };
  }

  private IEnumerator ValidateDeselect()
  {
    this.prevSelectedObject = EventSystem.current.currentSelectedGameObject;
    yield return (object) new WaitForEndOfFrame();
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null)
    {
      this.leftCursor.ResetTrigger("show");
      this.rightCursor.ResetTrigger("show");
      this.highlight.ResetTrigger("show");
      this.leftCursor.SetTrigger("hide");
      this.rightCursor.SetTrigger("hide");
      this.highlight.SetTrigger("hide");
      this.deselectWasForced = false;
    }
    else if (this.deselectWasForced)
    {
      this.leftCursor.ResetTrigger("show");
      this.rightCursor.ResetTrigger("show");
      this.highlight.ResetTrigger("show");
      this.leftCursor.SetTrigger("hide");
      this.rightCursor.SetTrigger("hide");
      this.highlight.SetTrigger("hide");
      this.deselectWasForced = false;
    }
    else
    {
      this.deselectWasForced = false;
      this.dontPlaySelectSound = true;
      EventSystem.current.SetSelectedGameObject(this.prevSelectedObject);
    }
  }

  public enum SaveFileStates
  {
    NotStarted,
    OperationInProgress,
    Empty,
    LoadedStats,
    Corrupted,
  }

  public enum SaveSlot
  {
    SLOT_1,
    SLOT_2,
    SLOT_3,
    SLOT_4,
  }

  public enum SlotState
  {
    HIDDEN,
    OPERATION_IN_PROGRESS,
    EMPTY_SLOT,
    SAVE_PRESENT,
    CORRUPTED,
    CLEAR_PROMPT,
    DEFEATED,
  }
}
