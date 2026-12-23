// Decompiled with JetBrains decompiler
// Type: EngagementPromptPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EngagementPromptPanel : MonoBehaviour
{
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private Animator flashAnimator;
  [SerializeField]
  private float fadeRate;
  private Platform.EngagementStates lastEngagementState;

  protected void Start()
  {
    this.lastEngagementState = Platform.Current.EngagementState;
    this.UpdateContent();
  }

  protected void Update() => this.UpdateContent();

  private void UpdateContent()
  {
    Platform.EngagementStates engagementState = Platform.Current.EngagementState;
    this.canvasGroup.alpha = Mathf.MoveTowards(this.canvasGroup.alpha, engagementState == Platform.EngagementStates.NotEngaged ? 1f : 0.0f, Time.unscaledDeltaTime * this.fadeRate);
    if (this.lastEngagementState == engagementState)
      return;
    if (this.lastEngagementState == Platform.EngagementStates.NotEngaged)
    {
      UIManager.instance.uiAudioPlayer.PlaySubmit();
      this.flashAnimator.SetTrigger("Flash");
    }
    else if (engagementState == Platform.EngagementStates.NotEngaged)
      UIManager.instance.uiAudioPlayer.PlayCancel();
    this.lastEngagementState = engagementState;
  }
}
