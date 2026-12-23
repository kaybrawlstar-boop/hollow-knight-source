// Decompiled with JetBrains decompiler
// Type: StartManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class StartManager : MonoBehaviour
{
  private bool verboseMode;
  public Animator startManagerAnimator;
  public Slider progressIndicator;
  [SerializeField]
  private StandaloneLoadingSpinner loadSpinnerPrefab;
  [Header("Controller Notice")]
  public SpriteRenderer controllerImage;
  [Space(5f)]
  public Sprite winController;
  public Sprite osxController;
  public SetTextMeshProGameText controllerNoticeText;
  [Header("Language Select")]
  public CanvasGroup languageSelect;
  public Animator languageAnimator;
  public PreselectOption preselector;
  public CanvasGroup languageConfirm;
  private string selectedLanguage;
  private string oldLanguage;
  [Header("Input")]
  public InControlInputModule inputModule;
  [Header("Audio")]
  public MenuAudioController uiAudioPlayer;
  [Header("Debug")]
  public bool showProgessIndicator;
  private AsyncOperation loadop;
  private RuntimePlatform platform;
  private string logoTrigger = "fadeLogo";
  private string controllerTrigger = "controllerNotice";
  private string loadingIconTrigger = "loading";
  private float fadeSpeed = 1.6f;
  private bool confirmedLanguage;

  private void Awake() => this.platform = Application.platform;

  private IEnumerator Start()
  {
    this.controllerImage.sprite = this.GetControllerSpriteForPlatform(this.platform);
    AsyncOperation loadOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Menu_Title");
    loadOperation.allowSceneActivation = false;
    if (!this.CheckIsLanguageSet() && Platform.Current.ShowLanguageSelect)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.ShowLanguageSelect());
      while (!this.confirmedLanguage)
        yield return (object) null;
      yield return (object) this.StartCoroutine((IEnumerator) this.LanguageSettingDone());
    }
    this.startManagerAnimator.SetBool("WillShowControllerNotice", false);
    this.startManagerAnimator.SetBool("WillShowQuote", true);
    Object.Instantiate<StandaloneLoadingSpinner>(this.loadSpinnerPrefab).Setup((GameManager) null);
    loadOperation.allowSceneActivation = true;
    yield return (object) loadOperation;
  }

  private Sprite GetControllerSpriteForPlatform(RuntimePlatform runtimePlatform)
  {
    switch (runtimePlatform)
    {
      case RuntimePlatform.OSXEditor:
      case RuntimePlatform.OSXPlayer:
        return this.osxController;
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
      case RuntimePlatform.LinuxPlayer:
      case RuntimePlatform.LinuxEditor:
        return this.winController;
      default:
        return (Sprite) null;
    }
  }

  public void SwitchToMenuScene()
  {
    if (this.verboseMode)
      Debug.Log((object) "Switching Scenes");
    this.loadop.allowSceneActivation = true;
  }

  public void SetLanguage(string newLanguage)
  {
    this.oldLanguage = Language.Language.CurrentLanguage().ToString();
    this.selectedLanguage = newLanguage;
    Language.Language.SwitchLanguage(this.selectedLanguage);
    this.languageConfirm.gameObject.SetActive(true);
    this.StartCoroutine((IEnumerator) this.FadeIn(this.languageConfirm, 0.25f));
    foreach (AutoLocalizeTextUI componentsInChild in this.languageConfirm.GetComponentsInChildren<AutoLocalizeTextUI>())
      componentsInChild.RefreshTextFromLocalization();
  }

  private IEnumerator FadeIn(CanvasGroup group, float duration)
  {
    group.alpha = 0.0f;
    for (float elapsed = 0.0f; (double) elapsed < (double) duration; elapsed += Time.deltaTime)
    {
      group.alpha = elapsed / duration;
      yield return (object) new WaitForEndOfFrame();
    }
    group.alpha = 1f;
    PreselectOption component = group.GetComponent<PreselectOption>();
    if ((bool) (Object) component)
      component.HighlightDefault(true);
  }

  private IEnumerator FadeOut(CanvasGroup group, float duration)
  {
    group.alpha = 1f;
    for (float elapsed = 0.0f; (double) elapsed < (double) duration; elapsed += Time.deltaTime)
    {
      group.alpha = (float) (1.0 - (double) elapsed / (double) duration);
      yield return (object) new WaitForEndOfFrame();
    }
    group.alpha = 0.0f;
    group.gameObject.SetActive(false);
  }

  public bool CheckIsLanguageSet()
  {
    return Platform.Current.IsPlayerPrefsLoaded && Platform.Current.SharedData.GetBool("GameLangSet", false);
  }

  public void ConfirmLanguage()
  {
    Platform.Current.SharedData.SetInt("GameLangSet", 1);
    Platform.Current.SharedData.Save();
    this.controllerNoticeText.UpdateText();
    this.StartCoroutine((IEnumerator) this.FadeOut(this.languageConfirm, 0.25f));
    this.confirmedLanguage = true;
  }

  public void CancelLanguage()
  {
    Language.Language.SwitchLanguage(this.oldLanguage);
    this.StartCoroutine((IEnumerator) this.FadeOut(this.languageConfirm, 0.25f));
    if (!(bool) (Object) this.preselector)
      return;
    this.preselector.HighlightDefault(true);
  }

  private IEnumerator ShowLanguageSelect()
  {
    this.languageSelect.alpha = 0.0f;
    this.languageSelect.gameObject.SetActive(true);
    while ((double) this.languageSelect.alpha < 0.99)
    {
      this.languageSelect.alpha += Time.smoothDeltaTime * this.fadeSpeed;
      if ((double) this.languageSelect.alpha > 0.99)
        this.languageSelect.alpha = 1f;
      yield return (object) null;
    }
    Cursor.lockState = CursorLockMode.None;
    this.preselector.HighlightDefault();
    yield return (object) null;
  }

  private IEnumerator LanguageSettingDone()
  {
    Cursor.lockState = CursorLockMode.Locked;
    while ((double) this.languageSelect.alpha > 0.01)
    {
      this.languageSelect.alpha -= Time.smoothDeltaTime * this.fadeSpeed;
      if ((double) this.languageSelect.alpha < 0.01)
        this.languageSelect.alpha = 0.0f;
      yield return (object) null;
    }
    this.languageSelect.gameObject.SetActive(false);
    ConfigManager.SaveConfig();
  }

  private IEnumerator orig_Start()
  {
    this.controllerImage.sprite = this.GetControllerSpriteForPlatform(this.platform);
    AsyncOperation loadOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Menu_Title");
    loadOperation.allowSceneActivation = false;
    if (!this.CheckIsLanguageSet() && Platform.Current.ShowLanguageSelect)
    {
      yield return (object) this.StartCoroutine((IEnumerator) this.ShowLanguageSelect());
      while (!this.confirmedLanguage)
        yield return (object) null;
      yield return (object) this.StartCoroutine((IEnumerator) this.LanguageSettingDone());
    }
    this.startManagerAnimator.SetBool("WillShowControllerNotice", false);
    this.startManagerAnimator.SetBool("WillShowQuote", true);
    this.startManagerAnimator.SetTrigger("Start");
    int loadingIconNameHash = Animator.StringToHash("LoadingIcon");
    while (this.startManagerAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash != loadingIconNameHash)
      yield return (object) null;
    Object.Instantiate<StandaloneLoadingSpinner>(this.loadSpinnerPrefab).Setup((GameManager) null);
    bool didWaitForPlayerPrefs = false;
    while (!Platform.Current.IsPlayerPrefsLoaded)
    {
      if (!didWaitForPlayerPrefs)
      {
        didWaitForPlayerPrefs = true;
        Debug.LogFormat("Waiting for PlayerPrefs load...");
      }
      yield return (object) null;
    }
    if (!didWaitForPlayerPrefs)
      Debug.LogFormat("Didn't need to wait for PlayerPrefs load.");
    else
      Debug.LogFormat("Finished waiting for PlayerPrefs load.");
    loadOperation.allowSceneActivation = true;
    yield return (object) loadOperation;
  }
}
