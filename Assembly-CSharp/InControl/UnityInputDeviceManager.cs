// Decompiled with JetBrains decompiler
// Type: InControl.UnityInputDeviceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace InControl;

public class UnityInputDeviceManager : InputDeviceManager
{
  private const float deviceRefreshInterval = 1f;
  private float deviceRefreshTimer;
  private readonly List<InputDeviceProfile> systemDeviceProfiles;
  private readonly List<InputDeviceProfile> customDeviceProfiles;
  private string[] joystickNames;
  private int lastJoystickCount;
  private int lastJoystickHash;
  private int joystickCount;
  private int joystickHash;

  public UnityInputDeviceManager()
  {
    this.systemDeviceProfiles = new List<InputDeviceProfile>(UnityInputDeviceProfileList.Profiles.Length);
    this.customDeviceProfiles = new List<InputDeviceProfile>();
    this.AddSystemDeviceProfiles();
    this.QueryJoystickInfo();
    this.AttachDevices();
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    this.deviceRefreshTimer += deltaTime;
    if ((double) this.deviceRefreshTimer < 1.0)
      return;
    this.deviceRefreshTimer = 0.0f;
    this.QueryJoystickInfo();
    if (!this.JoystickInfoHasChanged)
      return;
    Logger.LogInfo("Change in attached Unity joysticks detected; refreshing device list.");
    this.DetachDevices();
    this.AttachDevices();
  }

  private void QueryJoystickInfo()
  {
    this.joystickNames = Input.GetJoystickNames();
    this.joystickCount = this.joystickNames.Length;
    this.joystickHash = 527 + this.joystickCount;
    for (int index = 0; index < this.joystickCount; ++index)
      this.joystickHash = this.joystickHash * 31 /*0x1F*/ + this.joystickNames[index].GetHashCode();
  }

  private bool JoystickInfoHasChanged
  {
    get
    {
      return this.joystickHash != this.lastJoystickHash || this.joystickCount != this.lastJoystickCount;
    }
  }

  private void AttachDevices()
  {
    try
    {
      for (int index = 0; index < this.joystickCount; ++index)
        this.DetectJoystickDevice(index + 1, this.joystickNames[index]);
    }
    catch (Exception ex)
    {
      Logger.LogError(ex.Message);
      Logger.LogError(ex.StackTrace);
    }
    this.lastJoystickCount = this.joystickCount;
    this.lastJoystickHash = this.joystickHash;
  }

  private void DetachDevices()
  {
    int count = this.devices.Count;
    for (int index = 0; index < count; ++index)
      InputManager.DetachDevice(this.devices[index]);
    this.devices.Clear();
  }

  public void ReloadDevices()
  {
    this.QueryJoystickInfo();
    this.DetachDevices();
    this.AttachDevices();
  }

  private void AttachDevice(UnityInputDevice device)
  {
    this.devices.Add((InputDevice) device);
    InputManager.AttachDevice((InputDevice) device);
  }

  private bool HasAttachedDeviceWithJoystickId(int unityJoystickId)
  {
    int count = this.devices.Count;
    for (int index = 0; index < count; ++index)
    {
      if (this.devices[index] is UnityInputDevice device && device.JoystickId == unityJoystickId)
        return true;
    }
    return false;
  }

  private void DetectJoystickDevice(int unityJoystickId, string unityJoystickName)
  {
    if (this.HasAttachedDeviceWithJoystickId(unityJoystickId) || unityJoystickName.IndexOf("webcam", StringComparison.OrdinalIgnoreCase) != -1 || InputManager.UnityVersion < new VersionInfo(4, 5, 0, 0) && (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer) && unityJoystickName == "Unknown Wireless Controller" || InputManager.UnityVersion >= new VersionInfo(4, 6, 3, 0) && (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) && string.IsNullOrEmpty(unityJoystickName))
      return;
    InputDeviceProfile deviceProfile = this.DetectDevice(unityJoystickName);
    if (deviceProfile == null)
    {
      this.AttachDevice(new UnityInputDevice(unityJoystickId, unityJoystickName));
      Logger.LogWarning($"Device {unityJoystickId.ToString()} with name \"{unityJoystickName}\" does not match any supported profiles and will be considered an unknown controller.");
    }
    else if (!deviceProfile.IsHidden)
    {
      this.AttachDevice(new UnityInputDevice(deviceProfile, unityJoystickId, unityJoystickName));
      Logger.LogInfo($"Device {unityJoystickId.ToString()} matched profile {deviceProfile.GetType().Name} ({deviceProfile.DeviceName})");
    }
    else
      Logger.LogInfo($"Device {unityJoystickId.ToString()} matching profile {deviceProfile.GetType().Name} ({deviceProfile.DeviceName}) is hidden and will not be attached.");
  }

  private InputDeviceProfile DetectDevice(string unityJoystickName)
  {
    InputDeviceProfile inputDeviceProfile = (InputDeviceProfile) null;
    InputDeviceInfo deviceInfo = new InputDeviceInfo()
    {
      name = unityJoystickName
    };
    if (inputDeviceProfile == null)
      inputDeviceProfile = this.customDeviceProfiles.Find((Predicate<InputDeviceProfile>) (profile => profile.Matches(deviceInfo)));
    if (inputDeviceProfile == null)
      inputDeviceProfile = this.systemDeviceProfiles.Find((Predicate<InputDeviceProfile>) (profile => profile.Matches(deviceInfo)));
    if (inputDeviceProfile == null)
      inputDeviceProfile = this.customDeviceProfiles.Find((Predicate<InputDeviceProfile>) (profile => profile.LastResortMatches(deviceInfo)));
    return inputDeviceProfile ?? this.systemDeviceProfiles.Find((Predicate<InputDeviceProfile>) (profile => profile.LastResortMatches(deviceInfo)));
  }

  private void AddSystemDeviceProfile(InputDeviceProfile deviceProfile)
  {
    if (deviceProfile == null || !deviceProfile.IsSupportedOnThisPlatform)
      return;
    this.systemDeviceProfiles.Add(deviceProfile);
  }

  private void AddSystemDeviceProfiles()
  {
    for (int index = 0; index < UnityInputDeviceProfileList.Profiles.Length; ++index)
      this.AddSystemDeviceProfile(InputDeviceProfile.CreateInstanceOfType(UnityInputDeviceProfileList.Profiles[index]));
  }
}
