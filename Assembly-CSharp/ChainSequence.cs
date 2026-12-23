// Decompiled with JetBrains decompiler
// Type: ChainSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ChainSequence : SkippableSequence
{
  [SerializeField]
  private SkippableSequence[] sequences;
  private int currentSequenceIndex;
  private float fadeByController;
  private bool isSkipped;

  private SkippableSequence CurrentSequence
  {
    get
    {
      return this.currentSequenceIndex < 0 || this.currentSequenceIndex >= this.sequences.Length ? (SkippableSequence) null : this.sequences[this.currentSequenceIndex];
    }
  }

  public bool IsCurrentSkipped
  {
    get => (Object) this.CurrentSequence != (Object) null && this.CurrentSequence.IsSkipped;
  }

  public override bool IsSkipped => this.isSkipped;

  public event ChainSequence.TransitionedToNextSequenceDelegate TransitionedToNextSequence;

  protected void Awake() => this.fadeByController = 1f;

  protected void Update()
  {
    if (!((Object) this.CurrentSequence != (Object) null) || this.CurrentSequence.IsPlaying || this.isSkipped)
      return;
    this.Next();
  }

  public override void Begin()
  {
    this.isSkipped = false;
    this.currentSequenceIndex = -1;
    this.Next();
  }

  private void Next()
  {
    SkippableSequence currentSequence = this.CurrentSequence;
    if ((Object) currentSequence != (Object) null)
      currentSequence.gameObject.SetActive(false);
    ++this.currentSequenceIndex;
    if (this.isSkipped)
      return;
    if ((Object) this.CurrentSequence != (Object) null)
    {
      this.CurrentSequence.gameObject.SetActive(true);
      this.CurrentSequence.Begin();
    }
    if (this.TransitionedToNextSequence == null)
      return;
    this.TransitionedToNextSequence();
  }

  public override bool IsPlaying
  {
    get
    {
      if (this.currentSequenceIndex < this.sequences.Length - 1)
        return true;
      return !((Object) this.CurrentSequence == (Object) null) && this.CurrentSequence.IsPlaying;
    }
  }

  public override void Skip()
  {
    this.isSkipped = true;
    for (int index = 0; index < this.sequences.Length; ++index)
      this.sequences[index].Skip();
  }

  public void SkipSingle()
  {
    if (!((Object) this.CurrentSequence != (Object) null))
      return;
    this.CurrentSequence.Skip();
  }

  public override float FadeByController
  {
    get => this.fadeByController;
    set
    {
      this.fadeByController = Mathf.Clamp01(value);
      for (int index = 0; index < this.sequences.Length; ++index)
        this.sequences[index].FadeByController = this.fadeByController;
    }
  }

  public delegate void TransitionedToNextSequenceDelegate();
}
