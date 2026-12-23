// Decompiled with JetBrains decompiler
// Type: tk2dSpriteAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/Sprite/tk2dSpriteAnimator")]
public class tk2dSpriteAnimator : MonoBehaviour
{
  [SerializeField]
  private tk2dSpriteAnimation library;
  [SerializeField]
  private int defaultClipId;
  public bool playAutomatically;
  private static tk2dSpriteAnimator.State globalState;
  private tk2dSpriteAnimationClip currentClip;
  private float clipTime;
  private float clipFps = -1f;
  private int previousFrame = -1;
  public Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip> AnimationCompleted;
  public Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip, int> AnimationEventTriggered;
  private tk2dSpriteAnimator.State state;
  protected tk2dBaseSprite _sprite;

  public static bool g_Paused
  {
    get => (tk2dSpriteAnimator.globalState & tk2dSpriteAnimator.State.Paused) != 0;
    set
    {
      tk2dSpriteAnimator.globalState = value ? tk2dSpriteAnimator.State.Paused : tk2dSpriteAnimator.State.Init;
    }
  }

  public bool Paused
  {
    get => (this.state & tk2dSpriteAnimator.State.Paused) != 0;
    set
    {
      if (value)
        this.state |= tk2dSpriteAnimator.State.Paused;
      else
        this.state &= ~tk2dSpriteAnimator.State.Paused;
    }
  }

  public tk2dSpriteAnimation Library
  {
    get => this.library;
    set => this.library = value;
  }

  public int DefaultClipId
  {
    get => this.defaultClipId;
    set => this.defaultClipId = value;
  }

  public tk2dSpriteAnimationClip DefaultClip => this.GetClipById(this.defaultClipId);

  private void OnEnable()
  {
    if (!((UnityEngine.Object) this.Sprite == (UnityEngine.Object) null))
      return;
    this.enabled = false;
  }

  private void Start()
  {
    if (!this.playAutomatically)
      return;
    this.Play(this.DefaultClip);
  }

  public virtual tk2dBaseSprite Sprite
  {
    get
    {
      if ((UnityEngine.Object) this._sprite == (UnityEngine.Object) null)
      {
        this._sprite = this.GetComponent<tk2dBaseSprite>();
        if ((UnityEngine.Object) this._sprite == (UnityEngine.Object) null)
          Debug.LogError((object) "Sprite not found attached to tk2dSpriteAnimator.");
      }
      return this._sprite;
    }
  }

  public static tk2dSpriteAnimator AddComponent(
    GameObject go,
    tk2dSpriteAnimation anim,
    int clipId)
  {
    tk2dSpriteAnimationClip clip = anim.clips[clipId];
    tk2dSpriteAnimator tk2dSpriteAnimator = go.AddComponent<tk2dSpriteAnimator>();
    tk2dSpriteAnimator.Library = anim;
    tk2dSpriteAnimator.SetSprite(clip.frames[0].spriteCollection, clip.frames[0].spriteId);
    return tk2dSpriteAnimator;
  }

  private tk2dSpriteAnimationClip GetClipByNameVerbose(string name)
  {
    if ((UnityEngine.Object) this.library == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Library not set");
      return (tk2dSpriteAnimationClip) null;
    }
    tk2dSpriteAnimationClip clipByName = this.library.GetClipByName(name);
    if (clipByName != null)
      return clipByName;
    Debug.LogError((object) $"Unable to find clip '{name}' in library");
    return (tk2dSpriteAnimationClip) null;
  }

  public void Play()
  {
    if (this.currentClip == null)
      this.currentClip = this.DefaultClip;
    this.Play(this.currentClip);
  }

  public void Play(string name) => this.Play(this.GetClipByNameVerbose(name));

  public void Play(tk2dSpriteAnimationClip clip)
  {
    this.Play(clip, 0.0f, tk2dSpriteAnimator.DefaultFps);
  }

  public void PlayFromFrame(int frame)
  {
    if (this.currentClip == null)
      this.currentClip = this.DefaultClip;
    this.PlayFromFrame(this.currentClip, frame);
  }

  public void PlayFromFrame(string name, int frame)
  {
    this.PlayFromFrame(this.GetClipByNameVerbose(name), frame);
  }

  public void PlayFromFrame(tk2dSpriteAnimationClip clip, int frame)
  {
    this.PlayFrom(clip, ((float) frame + 1f / 1000f) / clip.fps);
  }

  public void PlayFrom(float clipStartTime)
  {
    if (this.currentClip == null)
      this.currentClip = this.DefaultClip;
    this.PlayFrom(this.currentClip, clipStartTime);
  }

  public void PlayFrom(string name, float clipStartTime)
  {
    tk2dSpriteAnimationClip clipByName = (bool) (UnityEngine.Object) this.library ? this.library.GetClipByName(name) : (tk2dSpriteAnimationClip) null;
    if (clipByName == null)
      this.ClipNameError(name);
    else
      this.PlayFrom(clipByName, clipStartTime);
  }

  public void PlayFrom(tk2dSpriteAnimationClip clip, float clipStartTime)
  {
    this.Play(clip, clipStartTime, tk2dSpriteAnimator.DefaultFps);
  }

  public void Play(tk2dSpriteAnimationClip clip, float clipStartTime, float overrideFps)
  {
    if (clip != null)
    {
      float num = (double) overrideFps > 0.0 ? overrideFps : clip.fps;
      if (((double) clipStartTime != 0.0 ? 0 : (this.IsPlaying(clip) ? 1 : 0)) != 0)
      {
        this.clipFps = num;
      }
      else
      {
        this.state |= tk2dSpriteAnimator.State.Playing;
        this.currentClip = clip;
        this.clipFps = num;
        if (this.currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.Single || this.currentClip.frames == null)
        {
          this.WarpClipToLocalTime(this.currentClip, 0.0f);
          this.state &= ~tk2dSpriteAnimator.State.Playing;
        }
        else if (this.currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.RandomFrame || this.currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.RandomLoop)
        {
          this.WarpClipToLocalTime(this.currentClip, (float) UnityEngine.Random.Range(0, this.currentClip.frames.Length));
          if (this.currentClip.wrapMode != tk2dSpriteAnimationClip.WrapMode.RandomFrame)
            return;
          this.previousFrame = -1;
          this.state &= ~tk2dSpriteAnimator.State.Playing;
        }
        else
        {
          float time = clipStartTime * this.clipFps;
          if (this.currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.Once && (double) time >= (double) this.clipFps * (double) this.currentClip.frames.Length)
          {
            this.WarpClipToLocalTime(this.currentClip, (float) (this.currentClip.frames.Length - 1));
            this.state &= ~tk2dSpriteAnimator.State.Playing;
          }
          else
          {
            this.WarpClipToLocalTime(this.currentClip, time);
            this.clipTime = time;
          }
        }
      }
    }
    else
    {
      Debug.LogError((object) "Calling clip.Play() with a null clip");
      this.OnAnimationCompleted();
      this.state &= ~tk2dSpriteAnimator.State.Playing;
    }
  }

  public void Stop() => this.state &= ~tk2dSpriteAnimator.State.Playing;

  public void StopAndResetFrame()
  {
    if (this.currentClip != null)
      this.SetSprite(this.currentClip.frames[0].spriteCollection, this.currentClip.frames[0].spriteId);
    this.Stop();
  }

  public bool IsPlaying(string name)
  {
    return this.Playing && this.CurrentClip != null && this.CurrentClip.name == name;
  }

  public bool IsPlaying(tk2dSpriteAnimationClip clip)
  {
    return this.Playing && this.CurrentClip != null && this.CurrentClip == clip;
  }

  public bool Playing => (this.state & tk2dSpriteAnimator.State.Playing) != 0;

  public tk2dSpriteAnimationClip CurrentClip => this.currentClip;

  public float ClipTimeSeconds
  {
    get
    {
      return (double) this.clipFps <= 0.0 ? this.clipTime / this.currentClip.fps : this.clipTime / this.clipFps;
    }
  }

  public float ClipFps
  {
    get => this.clipFps;
    set
    {
      if (this.currentClip == null)
        return;
      this.clipFps = (double) value > 0.0 ? value : this.currentClip.fps;
    }
  }

  public tk2dSpriteAnimationClip GetClipById(int id)
  {
    return (UnityEngine.Object) this.library == (UnityEngine.Object) null ? (tk2dSpriteAnimationClip) null : this.library.GetClipById(id);
  }

  public static float DefaultFps => 0.0f;

  public int GetClipIdByName(string name)
  {
    return !(bool) (UnityEngine.Object) this.library ? -1 : this.library.GetClipIdByName(name);
  }

  public tk2dSpriteAnimationClip GetClipByName(string name)
  {
    return !(bool) (UnityEngine.Object) this.library ? (tk2dSpriteAnimationClip) null : this.library.GetClipByName(name);
  }

  public void Pause() => this.state |= tk2dSpriteAnimator.State.Paused;

  public void Resume() => this.state &= ~tk2dSpriteAnimator.State.Paused;

  public void SetFrame(int currFrame) => this.SetFrame(currFrame, true);

  public void SetFrame(int currFrame, bool triggerEvent)
  {
    if (this.currentClip == null)
      this.currentClip = this.DefaultClip;
    if (this.currentClip == null)
      return;
    int num = currFrame % this.currentClip.frames.Length;
    this.SetFrameInternal(num);
    if (!triggerEvent || this.currentClip.frames.Length == 0 || currFrame < 0)
      return;
    this.ProcessEvents(num - 1, num, 1);
  }

  public int CurrentFrame
  {
    get
    {
      switch (this.currentClip.wrapMode)
      {
        case tk2dSpriteAnimationClip.WrapMode.Loop:
        case tk2dSpriteAnimationClip.WrapMode.RandomLoop:
          return (int) this.clipTime % this.currentClip.frames.Length;
        case tk2dSpriteAnimationClip.WrapMode.LoopSection:
          int clipTime = (int) this.clipTime;
          int num = this.currentClip.loopStart + (clipTime - this.currentClip.loopStart) % (this.currentClip.frames.Length - this.currentClip.loopStart);
          return clipTime >= this.currentClip.loopStart ? num : clipTime;
        case tk2dSpriteAnimationClip.WrapMode.Once:
          return Mathf.Min((int) this.clipTime, this.currentClip.frames.Length);
        case tk2dSpriteAnimationClip.WrapMode.PingPong:
          int currentFrame = this.currentClip.frames.Length > 1 ? (int) this.clipTime % (this.currentClip.frames.Length + this.currentClip.frames.Length - 2) : 0;
          if (currentFrame >= this.currentClip.frames.Length)
            currentFrame = 2 * this.currentClip.frames.Length - 2 - currentFrame;
          return currentFrame;
        case tk2dSpriteAnimationClip.WrapMode.Single:
          return 0;
        default:
          Debug.LogError((object) "Unhandled clip wrap mode");
          goto case tk2dSpriteAnimationClip.WrapMode.Loop;
      }
    }
  }

  public void UpdateAnimation(float deltaTime)
  {
    if ((this.state | tk2dSpriteAnimator.globalState) != tk2dSpriteAnimator.State.Playing)
      return;
    this.clipTime += deltaTime * this.clipFps;
    int previousFrame = this.previousFrame;
    switch (this.currentClip.wrapMode)
    {
      case tk2dSpriteAnimationClip.WrapMode.Loop:
      case tk2dSpriteAnimationClip.WrapMode.RandomLoop:
        int num1 = (int) this.clipTime % this.currentClip.frames.Length;
        this.SetFrameInternal(num1);
        if (num1 < previousFrame)
        {
          this.ProcessEvents(previousFrame, this.currentClip.frames.Length - 1, 1);
          this.ProcessEvents(-1, num1, 1);
          break;
        }
        this.ProcessEvents(previousFrame, num1, 1);
        break;
      case tk2dSpriteAnimationClip.WrapMode.LoopSection:
        int clipTime1 = (int) this.clipTime;
        int currFrame = this.currentClip.loopStart + (clipTime1 - this.currentClip.loopStart) % (this.currentClip.frames.Length - this.currentClip.loopStart);
        if (clipTime1 >= this.currentClip.loopStart)
        {
          this.SetFrameInternal(currFrame);
          int last = currFrame;
          if (previousFrame < this.currentClip.loopStart)
          {
            this.ProcessEvents(previousFrame, this.currentClip.loopStart - 1, 1);
            this.ProcessEvents(this.currentClip.loopStart - 1, last, 1);
            break;
          }
          if (last < previousFrame)
          {
            this.ProcessEvents(previousFrame, this.currentClip.frames.Length - 1, 1);
            this.ProcessEvents(this.currentClip.loopStart - 1, last, 1);
            break;
          }
          this.ProcessEvents(previousFrame, last, 1);
          break;
        }
        this.SetFrameInternal(clipTime1);
        this.ProcessEvents(previousFrame, clipTime1, 1);
        break;
      case tk2dSpriteAnimationClip.WrapMode.Once:
        int clipTime2 = (int) this.clipTime;
        if (clipTime2 >= this.currentClip.frames.Length)
        {
          this.SetFrameInternal(this.currentClip.frames.Length - 1);
          this.state &= ~tk2dSpriteAnimator.State.Playing;
          this.ProcessEvents(previousFrame, this.currentClip.frames.Length - 1, 1);
          this.OnAnimationCompleted();
          break;
        }
        this.SetFrameInternal(clipTime2);
        this.ProcessEvents(previousFrame, clipTime2, 1);
        break;
      case tk2dSpriteAnimationClip.WrapMode.PingPong:
        int num2 = this.currentClip.frames.Length > 1 ? (int) this.clipTime % (this.currentClip.frames.Length + this.currentClip.frames.Length - 2) : 0;
        int direction = 1;
        if (num2 >= this.currentClip.frames.Length)
        {
          num2 = 2 * this.currentClip.frames.Length - 2 - num2;
          direction = -1;
        }
        if (num2 < previousFrame)
          direction = -1;
        this.SetFrameInternal(num2);
        this.ProcessEvents(previousFrame, num2, direction);
        break;
    }
  }

  private void ClipNameError(string name)
  {
    Debug.LogError((object) $"Unable to find clip named '{name}' in library");
  }

  private void ClipIdError(int id)
  {
    Debug.LogError((object) $"Play - Invalid clip id '{id.ToString()}' in library");
  }

  private void WarpClipToLocalTime(tk2dSpriteAnimationClip clip, float time)
  {
    this.clipTime = time;
    int index = (int) this.clipTime % clip.frames.Length;
    tk2dSpriteAnimationFrame frame = clip.frames[index];
    this.SetSprite(frame.spriteCollection, frame.spriteId);
    if (frame.triggerEvent && this.AnimationEventTriggered != null)
      this.AnimationEventTriggered(this, clip, index);
    this.previousFrame = index;
  }

  private void SetFrameInternal(int currFrame)
  {
    if (this.previousFrame == currFrame)
      return;
    this.SetSprite(this.currentClip.frames[currFrame].spriteCollection, this.currentClip.frames[currFrame].spriteId);
    this.previousFrame = currFrame;
  }

  private void ProcessEvents(int start, int last, int direction)
  {
    if (this.AnimationEventTriggered == null || start == last || (double) Mathf.Sign((float) (last - start)) != (double) Mathf.Sign((float) direction))
      return;
    int num = last + direction;
    tk2dSpriteAnimationFrame[] frames = this.currentClip.frames;
    for (int index = start + direction; index != num; index += direction)
    {
      if (frames[index].triggerEvent && this.AnimationEventTriggered != null)
        this.AnimationEventTriggered(this, this.currentClip, index);
    }
  }

  private void OnAnimationCompleted()
  {
    this.previousFrame = -1;
    if (this.AnimationCompleted == null)
      return;
    this.AnimationCompleted(this, this.currentClip);
  }

  public virtual void LateUpdate() => this.UpdateAnimation(Time.deltaTime);

  public virtual void SetSprite(tk2dSpriteCollectionData spriteCollection, int spriteId)
  {
    this.Sprite.SetSprite(spriteCollection, spriteId);
  }

  private enum State
  {
    Init,
    Playing,
    Paused,
  }
}
