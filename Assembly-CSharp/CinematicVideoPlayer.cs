// Decompiled with JetBrains decompiler
// Type: CinematicVideoPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
public abstract class CinematicVideoPlayer : IDisposable
{
  private CinematicVideoPlayerConfig config;

  protected CinematicVideoPlayerConfig Config => this.config;

  public CinematicVideoPlayer(CinematicVideoPlayerConfig config) => this.config = config;

  public virtual void Dispose()
  {
  }

  public abstract bool IsLoading { get; }

  public abstract bool IsPlaying { get; }

  public abstract bool IsLooping { get; set; }

  public abstract float Volume { get; set; }

  public abstract void Play();

  public abstract void Stop();

  public virtual float CurrentTime => 0.0f;

  public virtual void Update()
  {
  }

  public static CinematicVideoPlayer Create(CinematicVideoPlayerConfig config)
  {
    return (CinematicVideoPlayer) new XB1CinematicVideoPlayer(config);
  }
}
