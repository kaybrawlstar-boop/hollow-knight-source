// Decompiled with JetBrains decompiler
// Type: BossDoorChallengeUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class BossDoorChallengeUI : MonoBehaviour
{
  public Text titleTextSuper;
  public Text titleTextMain;
  public Text descriptionText;
  public BossDoorChallengeUIBindingButton boundNailButton;
  public BossDoorChallengeUIBindingButton boundHeartButton;
  public BossDoorChallengeUIBindingButton boundCharmsButton;
  public BossDoorChallengeUIBindingButton boundSoulButton;
  private BossDoorChallengeUIBindingButton[] buttons;
  private bool allPreviouslySelected;
  public AudioSource audioPlayerPrefab;
  public AudioEvent allSelectedSound;
  public GameObject allSelectedEffect;
  private BossSequenceDoor door;
  private Animator animator;
  private Canvas canvas;
  private CanvasGroup group;

  public event BossDoorChallengeUI.HideEvent OnHidden;

  public event BossDoorChallengeUI.BeginEvent OnBegin;

  private void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.canvas = this.GetComponent<Canvas>();
    this.group = this.GetComponent<CanvasGroup>();
  }

  private void Start()
  {
    this.canvas.worldCamera = GameCameras.instance.hudCamera;
    this.buttons = new BossDoorChallengeUIBindingButton[4];
    this.buttons[0] = this.boundNailButton;
    this.buttons[1] = this.boundHeartButton;
    this.buttons[2] = this.boundCharmsButton;
    this.buttons[3] = this.boundSoulButton;
    foreach (BossDoorChallengeUIBindingButton button in this.buttons)
    {
      button.OnButtonSelected += new BossDoorChallengeUIBindingButton.OnSelectionEvent(this.UpdateAllButtons);
      button.OnButtonCancelled += new BossDoorChallengeUIBindingButton.OnCancelEvent(this.Hide);
      button.Reset();
    }
    this.group.alpha = 0.0f;
  }

  private void OnEnable()
  {
    if (this.buttons == null)
      return;
    foreach (BossDoorChallengeUIBindingButton button in this.buttons)
      button.Reset();
    this.allPreviouslySelected = false;
  }

  public void Setup(BossSequenceDoor door)
  {
    this.door = door;
    if ((bool) (Object) this.titleTextSuper)
      this.titleTextSuper.text = Language.Language.Get(door.titleSuperKey, door.titleSuperSheet);
    if ((bool) (Object) this.titleTextMain)
      this.titleTextMain.text = Language.Language.Get(door.titleMainKey, door.titleMainSheet);
    if (!(bool) (Object) this.descriptionText)
      return;
    this.descriptionText.text = Language.Language.Get(door.descriptionKey, door.descriptionSheet);
  }

  private void UpdateAllButtons()
  {
    bool flag = true;
    foreach (BossDoorChallengeUIBindingButton button in this.buttons)
    {
      if (!button.Selected)
      {
        flag = false;
        break;
      }
    }
    if (flag || this.allPreviouslySelected)
    {
      foreach (BossDoorChallengeUIBindingButton button in this.buttons)
        button.SetAllSelected(flag);
    }
    if (flag)
    {
      GameCameras.instance.cameraShakeFSM.SendEvent("AverageShake");
      this.allSelectedSound.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
      if ((bool) (Object) this.allSelectedEffect)
      {
        this.allSelectedEffect.SetActive(false);
        this.allSelectedEffect.SetActive(true);
        this.allSelectedEffect.SetActiveChildren(true);
      }
    }
    this.allPreviouslySelected = flag;
  }

  public void Show()
  {
    this.gameObject.SetActive(true);
    this.StartCoroutine((IEnumerator) this.ShowSequence());
    FSMUtility.SendEventToGameObject(GameCameras.instance.hudCanvas, "OUT");
  }

  private IEnumerator ShowSequence()
  {
    this.group.interactable = false;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    yield return (object) null;
    if ((bool) (Object) this.animator)
    {
      this.animator.Play("Open");
      yield return (object) null;
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
    }
    this.group.interactable = true;
    if (this.buttons.Length != 0)
      EventSystem.current.SetSelectedGameObject(this.buttons[0].gameObject);
    InputHandler.Instance.StartUIInput();
  }

  public void Hide() => this.StartCoroutine((IEnumerator) this.HideSequence(true));

  private IEnumerator HideSequence(bool sendEvent)
  {
    GameObject selectedGameObject = EventSystem.current.currentSelectedGameObject;
    if ((bool) (Object) selectedGameObject)
    {
      MenuButton component = selectedGameObject.GetComponent<MenuButton>();
      if ((bool) (Object) component)
        component.ForceDeselect();
    }
    if ((bool) (Object) this.animator)
    {
      this.animator.Play("Close");
      yield return (object) null;
      yield return (object) new WaitForSeconds(this.animator.GetCurrentAnimatorStateInfo(0).length);
    }
    if (sendEvent && this.OnHidden != null)
      this.OnHidden();
    FSMUtility.SendEventToGameObject(GameCameras.instance.hudCanvas, "IN");
    if ((bool) (Object) this.allSelectedEffect)
      this.allSelectedEffect.SetActive(false);
    this.gameObject.SetActive(false);
  }

  public void Begin()
  {
    this.StartCoroutine((IEnumerator) this.HideSequence(false));
    GameManager.instance.playerData.SetStringSwappedArgs(this.door.dreamReturnGate.name, "bossReturnEntryGate");
    BossSequenceController.ChallengeBindings bindings = BossSequenceController.ChallengeBindings.None;
    if (this.boundNailButton.Selected)
      bindings |= BossSequenceController.ChallengeBindings.Nail;
    if (this.boundHeartButton.Selected)
      bindings |= BossSequenceController.ChallengeBindings.Shell;
    if (this.boundCharmsButton.Selected)
      bindings |= BossSequenceController.ChallengeBindings.Charms;
    if (this.boundSoulButton.Selected)
      bindings |= BossSequenceController.ChallengeBindings.Soul;
    BossSequenceController.SetupNewSequence(this.door.bossSequence, bindings, this.door.playerDataString);
    if (this.OnBegin == null)
      return;
    this.OnBegin();
  }

  public delegate void HideEvent();

  public delegate void BeginEvent();
}
