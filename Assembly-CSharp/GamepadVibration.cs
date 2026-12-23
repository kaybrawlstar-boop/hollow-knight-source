// Decompiled with JetBrains decompiler
// Type: GamepadVibration
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "GamepadVibration", menuName = "Hollow Knight/Gamepad Vibration", order = 164)]
public class GamepadVibration : ScriptableObject
{
  [SerializeField]
  private AnimationCurve smallMotor;
  [SerializeField]
  private AnimationCurve largeMotor;
  [SerializeField]
  [Range(0.01f, 5f)]
  private float playbackRate;

  public AnimationCurve SmallMotor => this.smallMotor;

  public AnimationCurve LargeMotor => this.largeMotor;

  public float PlaybackRate => this.playbackRate;

  protected void Reset()
  {
    this.smallMotor = AnimationCurve.Constant(0.0f, 1f, 1f);
    this.largeMotor = AnimationCurve.Constant(0.0f, 1f, 1f);
    this.playbackRate = 1f;
  }

  public float GetDuration()
  {
    return Mathf.Max(GamepadVibration.GetDuration(this.smallMotor), GamepadVibration.GetDuration(this.largeMotor));
  }

  private static float GetDuration(AnimationCurve animationCurve)
  {
    return animationCurve.length == 0 ? 0.0f : animationCurve[animationCurve.length - 1].time;
  }
}
