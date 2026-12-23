// Decompiled with JetBrains decompiler
// Type: GamepadVibrationMixer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GamepadVibrationMixer : VibrationMixer
{
  private bool isPaused;
  private List<GamepadVibrationMixer.GamepadVibrationEmission> playingEmissions;
  private GamepadVibrationMixer.PlatformAdjustments platformAdjustment;
  private GamepadVibrationMixer.GamepadVibrationEmission.Values currentValues;

  public override bool IsPaused
  {
    get => this.isPaused;
    set => this.isPaused = value;
  }

  public override int PlayingEmissionCount => this.playingEmissions.Count;

  public override VibrationEmission GetPlayingEmission(int playingEmissionIndex)
  {
    return (VibrationEmission) this.playingEmissions[playingEmissionIndex];
  }

  public GamepadVibrationMixer(
    GamepadVibrationMixer.PlatformAdjustments platformAdjustment = GamepadVibrationMixer.PlatformAdjustments.None)
  {
    this.platformAdjustment = platformAdjustment;
    this.playingEmissions = new List<GamepadVibrationMixer.GamepadVibrationEmission>();
  }

  public override VibrationEmission PlayEmission(
    VibrationData vibrationData,
    VibrationTarget vibrationTarget,
    bool isLooping,
    string tag)
  {
    if ((Object) vibrationData.GamepadVibration == (Object) null)
      return (VibrationEmission) new UnsupportedVibrationEmission(vibrationTarget, isLooping, tag);
    GamepadVibrationMixer.GamepadVibrationEmission vibrationEmission = new GamepadVibrationMixer.GamepadVibrationEmission(this, vibrationData.GamepadVibration, isLooping, tag, vibrationTarget);
    this.playingEmissions.Add(vibrationEmission);
    return (VibrationEmission) vibrationEmission;
  }

  public override void StopAllEmissions()
  {
    for (int index = 0; index < this.playingEmissions.Count; ++index)
      this.playingEmissions[index].Stop();
  }

  public override void StopAllEmissionsWithTag(string tag)
  {
    for (int index = 0; index < this.playingEmissions.Count; ++index)
    {
      GamepadVibrationMixer.GamepadVibrationEmission playingEmission = this.playingEmissions[index];
      if (playingEmission.Tag == tag)
        playingEmission.Stop();
    }
  }

  public GamepadVibrationMixer.GamepadVibrationEmission.Values CurrentValues => this.currentValues;

  public void Update(float deltaTime)
  {
    GamepadVibrationMixer.GamepadVibrationEmission.Values values = new GamepadVibrationMixer.GamepadVibrationEmission.Values()
    {
      Small = 0.0f,
      Large = 0.0f
    };
    bool flag = (double) deltaTime < 9.9999997473787516E-06;
    if (!this.isPaused && !flag)
    {
      for (int index = 0; index < this.playingEmissions.Count; ++index)
      {
        if (!this.playingEmissions[index].IsPlaying)
          this.playingEmissions.RemoveAt(index--);
      }
      for (int index = 0; index < this.playingEmissions.Count; ++index)
      {
        GamepadVibrationMixer.GamepadVibrationEmission playingEmission = this.playingEmissions[index];
        GamepadVibrationMixer.GamepadVibrationEmission.Values currentValues = playingEmission.GetCurrentValues();
        values.Small = this.AdjustForPlatform(Mathf.Max(values.Small, currentValues.Small));
        values.Large = this.AdjustForPlatform(Mathf.Max(values.Large, currentValues.Large));
        playingEmission.Advance(deltaTime);
      }
    }
    this.currentValues = values;
  }

  private float AdjustForPlatform(float val)
  {
    if (this.platformAdjustment == GamepadVibrationMixer.PlatformAdjustments.DualShock)
    {
      float b = Mathf.Clamp01(Mathf.Sin((float) ((double) val * 3.1415927410125732 * 0.5)));
      val = Mathf.Lerp(val, b, 1f);
    }
    return val * ConfigManager.ControllerRumbleMultiplier;
  }

  public class GamepadVibrationEmission : VibrationEmission
  {
    private GamepadVibrationMixer mixer;
    private GamepadVibration gamepadVibration;
    private float duration;
    private bool isLooping;
    private bool isPlaying;
    private string tag;
    private VibrationTarget target;
    private float timer;

    public override bool IsLooping
    {
      get => this.isLooping;
      set => this.isLooping = value;
    }

    public override bool IsPlaying => this.isPlaying;

    public override string Tag
    {
      get => this.tag;
      set => this.tag = value;
    }

    public override VibrationTarget Target
    {
      get => this.target;
      set => this.target = value;
    }

    public GamepadVibrationEmission(
      GamepadVibrationMixer mixer,
      GamepadVibration gamepadVibration,
      bool isLooping,
      string tag,
      VibrationTarget target)
    {
      this.mixer = mixer;
      this.gamepadVibration = gamepadVibration;
      this.duration = gamepadVibration.GetDuration();
      this.isLooping = isLooping;
      this.isPlaying = true;
      this.tag = tag;
      this.target = target;
    }

    public override void Stop() => this.isPlaying = false;

    public GamepadVibrationMixer.GamepadVibrationEmission.Values GetCurrentValues()
    {
      return new GamepadVibrationMixer.GamepadVibrationEmission.Values()
      {
        Small = this.target.Motors != VibrationMotors.None ? this.gamepadVibration.SmallMotor.Evaluate(this.timer) : 0.0f,
        Large = this.target.Motors != VibrationMotors.None ? this.gamepadVibration.LargeMotor.Evaluate(this.timer) : 0.0f
      };
    }

    public void Advance(float deltaTime)
    {
      this.timer += deltaTime * this.gamepadVibration.PlaybackRate;
      if ((double) this.timer < (double) this.duration)
        return;
      if (this.isLooping)
        this.timer = Mathf.Repeat(this.timer, this.duration);
      else
        this.isPlaying = false;
    }

    public override string ToString()
    {
      return !((Object) this.gamepadVibration != (Object) null) ? "null" : this.gamepadVibration.name;
    }

    public struct Values
    {
      public float Small;
      public float Large;

      public bool IsNearlyZero
      {
        get
        {
          return (double) this.Small < (double) Mathf.Epsilon && (double) this.Large < (double) Mathf.Epsilon;
        }
      }
    }
  }

  public enum PlatformAdjustments
  {
    None,
    DualShock,
  }
}
