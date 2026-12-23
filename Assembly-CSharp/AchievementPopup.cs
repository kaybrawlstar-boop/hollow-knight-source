// Decompiled with JetBrains decompiler
// Type: AchievementPopup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class AchievementPopup : MonoBehaviour
{
  public Image image;
  public Text nameText;
  public Text descriptionText;
  private CanvasGroup group;
  [Space]
  public float fadeInTime = 0.25f;
  public float holdTime = 3f;
  public float fadeOutTime = 0.5f;
  [Space]
  public AudioSource audioPlayerPrefab;
  public AudioEvent sound;
  [Space]
  public Animator fluerAnimator;
  public string fluerCloseName = "Close";
  private AchievementPopup.FadeState currentState;
  private AchievementPopup.FadeState previousState;
  private float elapsed;

  public event AchievementPopup.SelfEvent OnFinish;

  private void Awake() => this.group = this.GetComponent<CanvasGroup>();

  public void Setup(Sprite icon, string name, string description)
  {
    if ((bool) (Object) this.image)
      this.image.sprite = icon;
    if ((bool) (Object) this.nameText)
      this.nameText.text = name;
    if ((bool) (Object) this.descriptionText)
      this.descriptionText.text = description;
    this.sound.SpawnAndPlayOneShot(this.audioPlayerPrefab, Vector3.zero);
    this.currentState = AchievementPopup.FadeState.FadeUp;
  }

  private void Update()
  {
    switch (this.currentState)
    {
      case AchievementPopup.FadeState.FadeUp:
        if (this.currentState != this.previousState)
        {
          this.elapsed = 0.0f;
          this.previousState = this.currentState;
        }
        this.group.alpha = Mathf.Lerp(0.0f, 1f, this.elapsed / this.fadeInTime);
        this.elapsed += Time.unscaledDeltaTime;
        if ((double) this.elapsed < (double) this.fadeInTime)
          break;
        this.group.alpha = 1f;
        this.currentState = AchievementPopup.FadeState.Wait;
        break;
      case AchievementPopup.FadeState.Wait:
        if (this.currentState != this.previousState)
        {
          this.elapsed = 0.0f;
          this.previousState = this.currentState;
        }
        this.elapsed += Time.unscaledDeltaTime;
        if ((double) this.elapsed < (double) this.holdTime)
          break;
        this.currentState = AchievementPopup.FadeState.FadeDown;
        break;
      case AchievementPopup.FadeState.FadeDown:
        if (this.currentState != this.previousState)
        {
          this.elapsed = 0.0f;
          this.previousState = this.currentState;
          if ((bool) (Object) this.fluerAnimator)
            this.fluerAnimator.Play(this.fluerCloseName);
        }
        this.group.alpha = Mathf.Lerp(1f, 0.0f, this.elapsed / this.fadeInTime);
        this.elapsed += Time.unscaledDeltaTime;
        if ((double) this.elapsed < (double) this.fadeInTime)
          break;
        this.group.alpha = 0.0f;
        this.currentState = AchievementPopup.FadeState.Finish;
        break;
      case AchievementPopup.FadeState.Finish:
        if (this.currentState == this.previousState)
          break;
        this.previousState = this.currentState;
        if (this.OnFinish != null)
        {
          this.OnFinish(this);
          break;
        }
        this.gameObject.SetActive(false);
        break;
    }
  }

  public delegate void SelfEvent(AchievementPopup sender);

  private enum FadeState
  {
    None,
    FadeUp,
    Wait,
    FadeDown,
    Finish,
  }
}
