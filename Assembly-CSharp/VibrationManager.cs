// Decompiled with JetBrains decompiler
// Type: VibrationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
public static class VibrationManager
{
  private static bool isMuted;

  public static bool IsMuted
  {
    get => VibrationManager.isMuted;
    set
    {
      if (VibrationManager.isMuted == value)
        return;
      VibrationManager.isMuted = value;
      if (!VibrationManager.isMuted)
        return;
      VibrationManager.StopAllVibration();
    }
  }

  public static VibrationMixer GetMixer()
  {
    Platform current = Platform.Current;
    if ((Object) current != (Object) null && current is VibrationManager.IVibrationMixerProvider vibrationMixerProvider1)
    {
      VibrationMixer vibrationMixer = vibrationMixerProvider1.GetVibrationMixer();
      if (vibrationMixer != null)
        return vibrationMixer;
    }
    InputDevice activeDevice = InputManager.ActiveDevice;
    if (activeDevice != null && activeDevice.IsAttached && activeDevice is VibrationManager.IVibrationMixerProvider vibrationMixerProvider2)
    {
      VibrationMixer vibrationMixer = vibrationMixerProvider2.GetVibrationMixer();
      if (vibrationMixer != null)
        return vibrationMixer;
    }
    return (VibrationMixer) null;
  }

  public static VibrationEmission PlayVibrationClipOneShot(
    VibrationData vibrationData,
    VibrationTarget? vibrationTarget = null,
    bool isLooping = false,
    string tag = "")
  {
    if (VibrationManager.isMuted)
      return (VibrationEmission) null;
    return VibrationManager.GetMixer()?.PlayEmission(vibrationData, vibrationTarget ?? new VibrationTarget(VibrationMotors.All), isLooping, tag);
  }

  public static void StopAllVibration()
  {
    if (VibrationManager.isMuted)
      return;
    VibrationManager.GetMixer()?.StopAllEmissions();
  }

  public static void StopAllVibrationsWithTag(string tag)
  {
    if (VibrationManager.isMuted)
      return;
    VibrationManager.GetMixer()?.StopAllEmissionsWithTag(tag);
  }

  public interface IVibrationMixerProvider
  {
    VibrationMixer GetVibrationMixer();
  }
}
