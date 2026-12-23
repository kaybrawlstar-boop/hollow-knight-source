// Decompiled with JetBrains decompiler
// Type: AnimatorSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class AnimatorSequence : SkippableSequence
{
  [SerializeField]
  private Animator animator;
  [SerializeField]
  private string animatorStateName;
  [SerializeField]
  private float normalizedFinishTime;
  private float fadeByController;
  private bool isSkipped;

  protected void Awake() => this.fadeByController = 1f;

  protected void Update()
  {
    if (!this.animator.isActiveAndEnabled || (double) this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < (double) Mathf.Min(this.normalizedFinishTime, 1f - Mathf.Epsilon))
      return;
    this.animator.gameObject.SetActive(false);
  }

  public override void Begin()
  {
    this.animator.gameObject.SetActive(true);
    this.animator.Play(this.animatorStateName, 0, 0.0f);
  }

  public override bool IsPlaying
  {
    get
    {
      return this.animator.isActiveAndEnabled && (double) this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < (double) Mathf.Min(this.normalizedFinishTime, 1f - Mathf.Epsilon);
    }
  }

  public override void Skip()
  {
    this.isSkipped = true;
    this.animator.Update(1000f);
  }

  public override bool IsSkipped => this.isSkipped;

  public override float FadeByController
  {
    get => this.fadeByController;
    set => this.fadeByController = value;
  }
}
