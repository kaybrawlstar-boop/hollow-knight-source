// Decompiled with JetBrains decompiler
// Type: BossDoorChallengeUIBindingButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class BossDoorChallengeUIBindingButton : 
  MonoBehaviour,
  ISubmitHandler,
  IEventSystemHandler,
  ICancelHandler,
  IPointerClickHandler
{
  public Image iconImage;
  public Animator iconAnimator;
  private Sprite defaultSprite;
  public Sprite selectedSprite;
  public Sprite allSelectedSprite;
  public Animator chainAnimator;
  public GameObject bindAllEffect;
  public AudioSource audioSourcePrefab;
  public AudioEvent selectedSound;
  public AudioEvent deselectedSound;
  public float pitchShiftMin;
  public float pitchShiftMax = 0.5f;
  public int maxAmount = 4;
  private static int currentAmount;
  private bool isCounted;
  private bool selected;

  public event BossDoorChallengeUIBindingButton.OnSelectionEvent OnButtonSelected;

  public event BossDoorChallengeUIBindingButton.OnCancelEvent OnButtonCancelled;

  public bool Selected => this.selected;

  private void Awake()
  {
    if (!(bool) (Object) this.iconImage)
      return;
    this.defaultSprite = this.iconImage.sprite;
  }

  public void Reset()
  {
    this.selected = false;
    if ((bool) (Object) this.chainAnimator)
      this.chainAnimator.Play("Unbind", 0, 1f);
    if ((bool) (Object) this.iconImage)
    {
      this.iconImage.sprite = this.defaultSprite;
      this.iconImage.SetNativeSize();
    }
    this.StartCoroutine((IEnumerator) this.SetAnimSizeDelayed("Unbind", 1f));
    if (!(bool) (Object) this.bindAllEffect)
      return;
    this.bindAllEffect.SetActive(false);
  }

  private void OnDisable()
  {
    if (!this.isCounted)
      return;
    --BossDoorChallengeUIBindingButton.currentAmount;
    this.isCounted = false;
  }

  public void OnSubmit(BaseEventData eventData)
  {
    this.selected = !this.selected;
    if ((bool) (Object) this.iconImage)
    {
      this.iconImage.sprite = this.selected ? this.selectedSprite : this.defaultSprite;
      this.iconImage.SetNativeSize();
    }
    if ((bool) (Object) this.iconAnimator)
      this.iconAnimator.Play("Select");
    if ((bool) (Object) this.chainAnimator)
      this.chainAnimator.Play(this.selected ? "Bind" : "Unbind");
    if (this.selected && !this.isCounted)
    {
      this.isCounted = true;
      ++BossDoorChallengeUIBindingButton.currentAmount;
    }
    else if (!this.selected && this.isCounted)
    {
      --BossDoorChallengeUIBindingButton.currentAmount;
      this.isCounted = false;
    }
    AudioEvent audioEvent = this.selected ? this.selectedSound : this.deselectedSound;
    float num = Mathf.Lerp(this.pitchShiftMin, this.pitchShiftMax, (float) BossDoorChallengeUIBindingButton.currentAmount / (float) this.maxAmount);
    audioEvent.PitchMin += num;
    audioEvent.PitchMax += num;
    audioEvent.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
    if (this.OnButtonSelected == null)
      return;
    this.OnButtonSelected();
  }

  public void SetAllSelected(bool value)
  {
    if ((bool) (Object) this.iconImage)
    {
      this.iconImage.sprite = !value ? (this.selected ? this.selectedSprite : this.defaultSprite) : ((bool) (Object) this.allSelectedSprite ? this.allSelectedSprite : this.selectedSprite);
      this.iconImage.SetNativeSize();
    }
    if ((bool) (Object) this.iconAnimator)
      this.iconAnimator.Play("Select");
    this.StartCoroutine((IEnumerator) this.SetAnimSizeDelayed(value ? "Bind All" : (this.selected ? "Bind" : "Unbind"), value || !this.selected ? 0.0f : 1f));
    if (!(bool) (Object) this.bindAllEffect)
      return;
    this.bindAllEffect.SetActive(value);
  }

  private IEnumerator SetAnimSizeDelayed(string anim, float normalizedTime)
  {
    if ((bool) (Object) this.chainAnimator)
      this.chainAnimator.Play(anim, 0, normalizedTime);
    float scale = this.chainAnimator.transform.localScale.x;
    this.chainAnimator.transform.SetScaleX(0.0f);
    yield return (object) null;
    Image component = this.chainAnimator.GetComponent<Image>();
    if ((bool) (Object) component)
      component.SetNativeSize();
    this.chainAnimator.transform.SetScaleX(scale);
  }

  public void OnCancel(BaseEventData eventData)
  {
    if (this.OnButtonCancelled == null)
      return;
    this.OnButtonCancelled();
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public delegate void OnSelectionEvent();

  public delegate void OnCancelEvent();
}
