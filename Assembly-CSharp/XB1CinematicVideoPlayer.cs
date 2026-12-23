// Decompiled with JetBrains decompiler
// Type: XB1CinematicVideoPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Video;

#nullable disable
public class XB1CinematicVideoPlayer : CinematicVideoPlayer
{
  private VideoPlayer videoPlayer;
  private Texture originalMainTexture;
  private RenderTexture renderTexture;
  private const string TexturePropertyName = "_MainTex";
  private bool isPlayEnqueued;

  public XB1CinematicVideoPlayer(CinematicVideoPlayerConfig config)
    : base(config)
  {
    this.originalMainTexture = config.MeshRenderer.material.GetTexture("_MainTex");
    this.renderTexture = new RenderTexture(Screen.width, Screen.height, 0);
    Graphics.Blit(config.FaderStyle == CinematicVideoFaderStyles.White ? (Texture) Texture2D.whiteTexture : (Texture) Texture2D.blackTexture, this.renderTexture);
    this.videoPlayer = config.MeshRenderer.gameObject.AddComponent<VideoPlayer>();
    this.videoPlayer.playOnAwake = false;
    this.videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
    this.videoPlayer.SetTargetAudioSource((ushort) 0, config.AudioSource);
    this.videoPlayer.renderMode = VideoRenderMode.RenderTexture;
    this.videoPlayer.targetTexture = this.renderTexture;
    config.MeshRenderer.material.SetTexture("_MainTex", (Texture) this.renderTexture);
    this.videoPlayer.clip = config.VideoReference.EmbeddedVideoClip;
    this.videoPlayer.prepareCompleted += new VideoPlayer.EventHandler(this.OnPrepareCompleted);
    this.videoPlayer.Prepare();
  }

  public override void Dispose()
  {
    base.Dispose();
    if ((Object) this.videoPlayer != (Object) null)
    {
      this.videoPlayer.Stop();
      Object.Destroy((Object) this.videoPlayer);
      this.videoPlayer = (VideoPlayer) null;
      MeshRenderer meshRenderer = this.Config.MeshRenderer;
      if ((Object) meshRenderer != (Object) null)
        meshRenderer.material.SetTexture("_MainTex", this.originalMainTexture);
    }
    if (!((Object) this.renderTexture != (Object) null))
      return;
    Object.Destroy((Object) this.renderTexture);
    this.renderTexture = (RenderTexture) null;
  }

  public override float Volume
  {
    get => (Object) this.Config.AudioSource != (Object) null ? this.Config.AudioSource.volume : 1f;
    set
    {
      if (!((Object) this.Config.AudioSource != (Object) null))
        return;
      this.Config.AudioSource.volume = value;
    }
  }

  public override bool IsLoading => false;

  public override bool IsLooping
  {
    get => (Object) this.videoPlayer != (Object) null && this.videoPlayer.isLooping;
    set
    {
      if (!((Object) this.videoPlayer != (Object) null))
        return;
      this.videoPlayer.isLooping = value;
    }
  }

  public override bool IsPlaying
  {
    get
    {
      return (Object) this.videoPlayer != (Object) null && this.videoPlayer.isPrepared ? this.videoPlayer.isPlaying : this.isPlayEnqueued;
    }
  }

  public override void Play()
  {
    if ((Object) this.videoPlayer != (Object) null && this.videoPlayer.isPrepared)
      this.videoPlayer.Play();
    this.isPlayEnqueued = true;
  }

  public override void Stop()
  {
    if ((Object) this.videoPlayer != (Object) null)
      this.videoPlayer.Stop();
    this.isPlayEnqueued = false;
  }

  private void OnPrepareCompleted(VideoPlayer source)
  {
    if (!((Object) source == (Object) this.videoPlayer) || !((Object) this.videoPlayer != (Object) null) || !this.isPlayEnqueued)
      return;
    this.videoPlayer.Play();
    this.isPlayEnqueued = false;
  }
}
