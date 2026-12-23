// Decompiled with JetBrains decompiler
// Type: CinematicSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;

#nullable disable
[RequireComponent(typeof (AudioSource))]
public class CinematicSequence : SkippableSequence
{
  private AudioSource audioSource;
  [SerializeField]
  private AudioMixerSnapshot atmosSnapshot;
  [SerializeField]
  private float atmosSnapshotTransitionDuration;
  [SerializeField]
  private CinematicVideoReference videoReference;
  [SerializeField]
  private bool isLooping;
  [SerializeField]
  private MeshRenderer targetRenderer;
  [SerializeField]
  private MeshRenderer blankerRenderer;
  private CinematicVideoPlayer videoPlayer;
  private bool didPlay;
  private bool isSkipped;
  private int framesSinceBegan;
  private float fadeByController;

  public CinematicVideoPlayer VideoPlayer => this.videoPlayer;

  public override bool IsSkipped => this.isSkipped;

  public bool IsLooping
  {
    get => this.videoPlayer != null ? this.videoPlayer.IsLooping : this.isLooping;
    set
    {
      if (this.videoPlayer != null)
        this.videoPlayer.IsLooping = value;
      this.isLooping = value;
    }
  }

  protected void Awake()
  {
    this.audioSource = this.GetComponent<AudioSource>();
    this.fadeByController = 1f;
  }

  protected void OnDestroy()
  {
    if (this.videoPlayer == null)
      return;
    this.videoPlayer.Dispose();
    this.videoPlayer = (CinematicVideoPlayer) null;
  }

  protected void Update()
  {
    if (this.videoPlayer == null)
      return;
    ++this.framesSinceBegan;
    this.videoPlayer.Update();
    if (!this.videoPlayer.IsLoading && !this.didPlay)
    {
      this.didPlay = true;
      if ((Object) this.atmosSnapshot != (Object) null)
        this.atmosSnapshot.TransitionTo(this.atmosSnapshotTransitionDuration);
      Debug.LogFormat((Object) this, "Started cinematic '{0}'", (object) this.videoReference.name);
      this.videoPlayer.Play();
    }
    if (!this.videoPlayer.IsPlaying && !this.videoPlayer.IsLoading && this.framesSinceBegan >= 10)
    {
      Debug.LogFormat((Object) this, "Stopped cinematic '{0}'", (object) this.videoReference.name);
      this.videoPlayer.Dispose();
      this.videoPlayer = (CinematicVideoPlayer) null;
      this.targetRenderer.enabled = false;
    }
    else
    {
      if (!this.isSkipped)
        return;
      Debug.LogFormat((Object) this, "Skipped cinematic '{0}'", (object) this.videoReference.name);
      this.videoPlayer.Stop();
    }
  }

  public override void Begin()
  {
    if (this.videoPlayer != null && this.videoPlayer.IsPlaying)
    {
      Debug.LogErrorFormat((Object) this, "Can't play a cinematic sequence that is already playing");
    }
    else
    {
      if (this.videoPlayer != null)
      {
        this.videoPlayer.Dispose();
        this.videoPlayer = (CinematicVideoPlayer) null;
        this.targetRenderer.enabled = false;
      }
      this.targetRenderer.enabled = true;
      this.videoPlayer = CinematicVideoPlayer.Create(new CinematicVideoPlayerConfig(this.videoReference, this.targetRenderer, this.audioSource, CinematicVideoFaderStyles.Black, GameManager.instance.GetImplicitCinematicVolume()));
      this.videoPlayer.IsLooping = this.isLooping;
      this.videoPlayer.Volume = this.fadeByController;
      this.isSkipped = false;
      this.framesSinceBegan = 0;
      this.UpdateBlanker(1f - this.fadeByController);
      Debug.LogFormat((Object) this, "Started cinematic '{0}'", (object) this.videoReference.name);
    }
  }

  private void UpdateBlanker(float alpha)
  {
    if ((double) alpha > (double) Mathf.Epsilon)
    {
      if (!this.blankerRenderer.enabled)
        this.blankerRenderer.enabled = true;
      this.blankerRenderer.material.color = new Color(0.0f, 0.0f, 0.0f, alpha);
    }
    else
    {
      if (!this.blankerRenderer.enabled)
        return;
      this.blankerRenderer.enabled = false;
    }
  }

  public override bool IsPlaying
  {
    get
    {
      bool flag = this.framesSinceBegan < 10 || !this.didPlay;
      if (this.isSkipped)
        return false;
      if (flag)
        return true;
      return this.videoPlayer != null && this.videoPlayer.IsPlaying;
    }
  }

  public override void Skip() => this.isSkipped = true;

  public override float FadeByController
  {
    get => this.fadeByController;
    set
    {
      this.fadeByController = value;
      if (this.videoPlayer != null)
        this.videoPlayer.Volume = this.fadeByController;
      this.UpdateBlanker(1f - this.fadeByController);
    }
  }
}
