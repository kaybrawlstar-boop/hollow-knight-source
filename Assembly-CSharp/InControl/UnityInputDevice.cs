// Decompiled with JetBrains decompiler
// Type: InControl.UnityInputDevice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace InControl;

public class UnityInputDevice : InputDevice
{
  private static string[,] analogQueries;
  private static string[,] buttonQueries;
  public const int MaxDevices = 10;
  public const int MaxButtons = 20;
  public const int MaxAnalogs = 20;
  private readonly InputDeviceProfile profile;

  public int JoystickId { get; private set; }

  public UnityInputDevice(int joystickId, string joystickName)
    : this((InputDeviceProfile) null, joystickId, joystickName)
  {
  }

  public UnityInputDevice(InputDeviceProfile deviceProfile, int joystickId, string joystickName)
  {
    this.profile = deviceProfile;
    this.JoystickId = joystickId;
    if (joystickId != 0)
      this.SortOrder = 100 + joystickId;
    UnityInputDevice.SetupAnalogQueries();
    UnityInputDevice.SetupButtonQueries();
    this.AnalogSnapshot = (InputDevice.AnalogSnapshotEntry[]) null;
    if (this.IsKnown)
    {
      this.Name = this.profile.DeviceName;
      this.Meta = this.profile.DeviceNotes;
      this.DeviceClass = this.profile.DeviceClass;
      this.DeviceStyle = this.profile.DeviceStyle;
      int analogCount = this.profile.AnalogCount;
      for (int index = 0; index < analogCount; ++index)
      {
        InputControlMapping analogMapping = this.profile.AnalogMappings[index];
        if (Utility.TargetIsAlias(analogMapping.Target))
        {
          Logger.LogError($"Cannot map control \"{analogMapping.Name}\" as InputControlType.{analogMapping.Target.ToString()} in profile \"{deviceProfile.DeviceName}\" because this target is reserved as an alias. The mapping will be ignored.");
        }
        else
        {
          InputControl inputControl = this.AddControl(analogMapping.Target, analogMapping.Name);
          inputControl.Sensitivity = Mathf.Min(this.profile.Sensitivity, analogMapping.Sensitivity);
          inputControl.LowerDeadZone = Mathf.Max(this.profile.LowerDeadZone, analogMapping.LowerDeadZone);
          inputControl.UpperDeadZone = Mathf.Min(this.profile.UpperDeadZone, analogMapping.UpperDeadZone);
          inputControl.Raw = analogMapping.Raw;
          inputControl.Passive = analogMapping.Passive;
        }
      }
      int buttonCount = this.profile.ButtonCount;
      for (int index = 0; index < buttonCount; ++index)
      {
        InputControlMapping buttonMapping = this.profile.ButtonMappings[index];
        if (Utility.TargetIsAlias(buttonMapping.Target))
          Logger.LogError($"Cannot map control \"{buttonMapping.Name}\" as InputControlType.{buttonMapping.Target.ToString()} in profile \"{deviceProfile.DeviceName}\" because this target is reserved as an alias. The mapping will be ignored.");
        else
          this.AddControl(buttonMapping.Target, buttonMapping.Name).Passive = buttonMapping.Passive;
      }
    }
    else
    {
      this.Name = "Unknown Device";
      this.Meta = $"\"{joystickName}\"";
      for (int index = 0; index < this.NumUnknownButtons; ++index)
        this.AddControl((InputControlType) (500 + index), "Button " + index.ToString());
      for (int index = 0; index < this.NumUnknownAnalogs; ++index)
        this.AddControl((InputControlType) (400 + index), "Analog " + index.ToString(), 0.2f, 0.9f);
    }
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    if (this.IsKnown)
    {
      int analogCount = this.profile.AnalogCount;
      InputControlSource source;
      for (int index = 0; index < analogCount; ++index)
      {
        InputControlMapping analogMapping = this.profile.AnalogMappings[index];
        source = analogMapping.Source;
        float num1 = source.GetValue((InputDevice) this);
        InputControl control = this.GetControl(analogMapping.Target);
        if (!analogMapping.IgnoreInitialZeroValue || !control.IsOnZeroTick || !Utility.IsZero(num1))
        {
          float num2 = analogMapping.ApplyToValue(num1);
          control.UpdateWithValue(num2, updateTick, deltaTime);
        }
      }
      int buttonCount = this.profile.ButtonCount;
      for (int index = 0; index < buttonCount; ++index)
      {
        InputControlMapping buttonMapping = this.profile.ButtonMappings[index];
        source = buttonMapping.Source;
        bool state = source.GetState((InputDevice) this);
        this.UpdateWithState(buttonMapping.Target, state, updateTick, deltaTime);
      }
    }
    else
    {
      for (int index = 0; index < this.NumUnknownButtons; ++index)
        this.UpdateWithState((InputControlType) (500 + index), this.ReadRawButtonState(index), updateTick, deltaTime);
      for (int index = 0; index < this.NumUnknownAnalogs; ++index)
        this.UpdateWithValue((InputControlType) (400 + index), this.ReadRawAnalogValue(index), updateTick, deltaTime);
    }
  }

  private static void SetupAnalogQueries()
  {
    if (UnityInputDevice.analogQueries != null)
      return;
    UnityInputDevice.analogQueries = new string[10, 20];
    for (int index1 = 1; index1 <= 10; ++index1)
    {
      for (int index2 = 0; index2 < 20; ++index2)
        UnityInputDevice.analogQueries[index1 - 1, index2] = $"joystick {index1.ToString()} analog {index2.ToString()}";
    }
  }

  private static void SetupButtonQueries()
  {
    if (UnityInputDevice.buttonQueries != null)
      return;
    UnityInputDevice.buttonQueries = new string[10, 20];
    for (int index1 = 1; index1 <= 10; ++index1)
    {
      for (int index2 = 0; index2 < 20; ++index2)
        UnityInputDevice.buttonQueries[index1 - 1, index2] = $"joystick {index1.ToString()} button {index2.ToString()}";
    }
  }

  public override bool ReadRawButtonState(int index)
  {
    return index < 20 && Input.GetKey(UnityInputDevice.buttonQueries[this.JoystickId - 1, index]);
  }

  public override float ReadRawAnalogValue(int index)
  {
    return index < 20 ? Input.GetAxisRaw(UnityInputDevice.analogQueries[this.JoystickId - 1, index]) : 0.0f;
  }

  public override bool IsSupportedOnThisPlatform
  {
    get => this.profile == null || this.profile.IsSupportedOnThisPlatform;
  }

  public override bool IsKnown => this.profile != null;

  public override int NumUnknownButtons => 20;

  public override int NumUnknownAnalogs => 20;
}
