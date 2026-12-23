// Decompiled with JetBrains decompiler
// Type: CinematicSkipPopup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class CinematicSkipPopup : MonoBehaviour
{
  private CanvasGroup canvasGroup;
  [SerializeField]
  private GameObject[] textGroups;
  [SerializeField]
  private float fadeInDuration;
  [SerializeField]
  private float holdDuration;
  [SerializeField]
  private float fadeOutDuration;
  private bool isShowing;
  private float showTimer;

  protected void Awake() => this.canvasGroup = this.GetComponent<CanvasGroup>();

  public void Show(CinematicSkipPopup.Texts text)
  {
    this.gameObject.SetActive(true);
    for (int index = 0; index < this.textGroups.Length; ++index)
      this.textGroups[index].SetActive((CinematicSkipPopup.Texts) index == text);
    this.StopCoroutine("ShowRoutine");
    this.StartCoroutine("ShowRoutine");
  }

  protected IEnumerator ShowRoutine()
  {
    this.isShowing = true;
    yield return (object) new WaitForSecondsRealtime(this.fadeInDuration);
    yield return (object) new WaitForSecondsRealtime(this.holdDuration);
    this.isShowing = false;
  }

  public void Hide()
  {
    this.StopCoroutine("ShowRoutine");
    this.isShowing = false;
  }

  protected void Update()
  {
    if (this.isShowing)
    {
      this.canvasGroup.alpha = Mathf.MoveTowards(this.canvasGroup.alpha, 1f, Time.unscaledDeltaTime / this.fadeInDuration);
    }
    else
    {
      float num = Mathf.MoveTowards(this.canvasGroup.alpha, 0.0f, Time.unscaledDeltaTime / this.fadeOutDuration);
      this.canvasGroup.alpha = num;
      if ((double) num >= (double) Mathf.Epsilon)
        return;
      this.Hide();
      this.gameObject.SetActive(false);
    }
  }

  public enum Texts
  {
    Skip,
    Loading,
  }
}
