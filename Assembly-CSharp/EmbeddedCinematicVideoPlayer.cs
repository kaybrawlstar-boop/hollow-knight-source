// Decompiled with JetBrains decompiler
// Type: EmbeddedCinematicVideoPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

#nullable disable
public abstract class EmbeddedCinematicVideoPlayer : CinematicVideoPlayer
{
  private VideoPlayer videoPlayer;
  private Texture originalMainTexture;
  private const string TexturePropertyName = "_MainTex";
  private bool isPlayEnqueued;

  public EmbeddedCinematicVideoPlayer(CinematicVideoPlayerConfig config)
    : base(config)
  {
    this.originalMainTexture = config.MeshRenderer.material.GetTexture("_MainTex");
    this.videoPlayer = config.MeshRenderer.gameObject.AddComponent<VideoPlayer>();
    this.videoPlayer.playOnAwake = false;
    this.videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
    this.videoPlayer.SetTargetAudioSource((ushort) 0, config.AudioSource);
    this.videoPlayer.renderMode = VideoRenderMode.MaterialOverride;
    this.videoPlayer.targetMaterialRenderer = (Renderer) config.MeshRenderer;
    this.videoPlayer.targetMaterialProperty = "_MainTex";
    if (File.Exists(this.GetAbsolutePath()))
      this.videoPlayer.url = new Uri(this.GetAbsolutePath()).AbsoluteUri;
    else
      this.videoPlayer.clip = config.VideoReference.EmbeddedVideoClip;
    this.videoPlayer.prepareCompleted += new VideoPlayer.EventHandler(this.OnPrepareCompleted);
    this.videoPlayer.Prepare();
  }

  protected abstract string GetAbsolutePath();

  public override void Dispose()
  {
    base.Dispose();
    if (!((UnityEngine.Object) this.videoPlayer != (UnityEngine.Object) null))
      return;
    this.videoPlayer.Stop();
    UnityEngine.Object.Destroy((UnityEngine.Object) this.videoPlayer);
    this.videoPlayer = (VideoPlayer) null;
    MeshRenderer meshRenderer = this.Config.MeshRenderer;
    if (!((UnityEngine.Object) meshRenderer != (UnityEngine.Object) null))
      return;
    meshRenderer.material.SetTexture("_MainTex", this.originalMainTexture);
  }

  public override float Volume
  {
    get => (UnityEngine.Object) this.Config.AudioSource != (UnityEngine.Object) null ? this.Config.AudioSource.volume : 1f;
    set
    {
      if (!((UnityEngine.Object) this.Config.AudioSource != (UnityEngine.Object) null))
        return;
      this.Config.AudioSource.volume = value;
    }
  }

  public override bool IsLoading => false;

  public override bool IsLooping
  {
    get => (UnityEngine.Object) this.videoPlayer != (UnityEngine.Object) null && this.videoPlayer.isLooping;
    set
    {
      if (!((UnityEngine.Object) this.videoPlayer != (UnityEngine.Object) null))
        return;
      this.videoPlayer.isLooping = value;
    }
  }

  public override bool IsPlaying
  {
    get
    {
      return (UnityEngine.Object) this.videoPlayer != (UnityEngine.Object) null && this.videoPlayer.isPrepared ? this.videoPlayer.isPlaying : this.isPlayEnqueued;
    }
  }

  public override void Play()
  {
    if ((UnityEngine.Object) this.videoPlayer != (UnityEngine.Object) null && this.videoPlayer.isPrepared)
      this.videoPlayer.Play();
    this.isPlayEnqueued = true;
  }

  public override void Stop()
  {
    if ((UnityEngine.Object) this.videoPlayer != (UnityEngine.Object) null)
      this.videoPlayer.Stop();
    this.isPlayEnqueued = false;
  }

  private void OnPrepareCompleted(VideoPlayer source)
  {
    if (!((UnityEngine.Object) source == (UnityEngine.Object) this.videoPlayer) || !((UnityEngine.Object) this.videoPlayer != (UnityEngine.Object) null) || !this.isPlayEnqueued)
      return;
    this.videoPlayer.Play();
    this.isPlayEnqueued = false;
  }
}
