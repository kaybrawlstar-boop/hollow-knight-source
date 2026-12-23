// Decompiled with JetBrains decompiler
// Type: FadeSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class FadeSequence : SkippableSequence
{
  [SerializeField]
  private SkippableSequence childSequence;
  private float fade;
  private float fadeByController;
  [SerializeField]
  private float fadeDelay;
  private float timer;
  [SerializeField]
  private float fadeRate;

  public override bool IsSkipped => this.childSequence.IsSkipped;

  public float FadeRate => this.fadeRate;

  public override float FadeByController
  {
    get => this.fadeByController;
    set
    {
      this.fadeByController = value;
      this.UpdateFade();
    }
  }

  public override bool IsPlaying
  {
    get => this.childSequence.IsPlaying || (double) this.fade > (double) Mathf.Epsilon;
  }

  protected void Awake()
  {
    this.fade = 0.0f;
    this.timer = 0.0f;
    this.fadeByController = 1f;
  }

  public override void Begin()
  {
    this.fade = 0.0f;
    this.timer = 0.0f;
    this.UpdateFade();
    this.childSequence.Begin();
  }

  protected void Update()
  {
    if (this.childSequence.IsPlaying)
      this.timer += Time.deltaTime;
    this.fade = Mathf.MoveTowards(this.fade, (double) this.timer < (double) this.fadeDelay || !this.childSequence.IsPlaying ? 0.0f : 1f, this.fadeRate * Time.unscaledDeltaTime);
    this.UpdateFade();
  }

  public override void Skip() => this.childSequence.Skip();

  private void UpdateFade()
  {
    this.childSequence.FadeByController = Mathf.Clamp01(this.fade * this.fadeByController);
  }
}
