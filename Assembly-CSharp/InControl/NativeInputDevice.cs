// Decompiled with JetBrains decompiler
// Type: InControl.NativeInputDevice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

#nullable disable
namespace InControl;

public class NativeInputDevice : InputDevice
{
  private const int maxUnknownButtons = 20;
  private const int maxUnknownAnalogs = 20;
  private short[] buttons;
  private short[] analogs;
  private InputDeviceProfile profile;
  private int skipUpdateFrames;
  private int numUnknownButtons;
  private int numUnknownAnalogs;
  private InputControlSource[] controlSourceByTarget;
  private readonly StringBuilder glyphName = new StringBuilder(256 /*0x0100*/);
  private const string defaultGlyphName = "";

  public uint Handle { get; private set; }

  public InputDeviceInfo Info { get; private set; }

  internal NativeInputDevice()
  {
  }

  internal void Initialize(
    uint deviceHandle,
    InputDeviceInfo deviceInfo,
    InputDeviceProfile deviceProfile)
  {
    this.Handle = deviceHandle;
    this.Info = deviceInfo;
    this.profile = deviceProfile;
    this.SortOrder = 1000 + (int) this.Handle;
    this.numUnknownButtons = Math.Min((int) this.Info.numButtons, 20);
    this.numUnknownAnalogs = Math.Min((int) this.Info.numAnalogs, 20);
    this.buttons = new short[(int) this.Info.numButtons];
    this.analogs = new short[(int) this.Info.numAnalogs];
    this.AnalogSnapshot = (InputDevice.AnalogSnapshotEntry[]) null;
    this.controlSourceByTarget = new InputControlSource[521];
    this.ClearInputState();
    this.ClearControls();
    if (this.IsKnown)
    {
      this.Name = this.profile.DeviceName ?? this.Info.name;
      this.Name = this.Name.Replace("{NAME}", this.Info.name).Trim();
      this.Meta = this.profile.DeviceNotes ?? this.Info.name;
      this.DeviceClass = this.profile.DeviceClass;
      this.DeviceStyle = this.profile.DeviceStyle;
      int analogCount = this.profile.AnalogCount;
      for (int index = 0; index < analogCount; ++index)
      {
        InputControlMapping analogMapping = this.profile.AnalogMappings[index];
        InputControl inputControl = this.AddControl(analogMapping.Target, analogMapping.Name);
        inputControl.Sensitivity = Mathf.Min(this.profile.Sensitivity, analogMapping.Sensitivity);
        inputControl.LowerDeadZone = Mathf.Max(this.profile.LowerDeadZone, analogMapping.LowerDeadZone);
        inputControl.UpperDeadZone = Mathf.Min(this.profile.UpperDeadZone, analogMapping.UpperDeadZone);
        inputControl.Raw = analogMapping.Raw;
        inputControl.Passive = analogMapping.Passive;
        this.controlSourceByTarget[(int) analogMapping.Target] = analogMapping.Source;
      }
      int buttonCount = this.profile.ButtonCount;
      for (int index = 0; index < buttonCount; ++index)
      {
        InputControlMapping buttonMapping = this.profile.ButtonMappings[index];
        this.AddControl(buttonMapping.Target, buttonMapping.Name).Passive = buttonMapping.Passive;
        this.controlSourceByTarget[(int) buttonMapping.Target] = buttonMapping.Source;
      }
    }
    else
    {
      this.Name = "Unknown Device";
      this.Meta = this.Info.name;
      for (int index = 0; index < this.NumUnknownButtons; ++index)
        this.AddControl((InputControlType) (500 + index), "Button " + index.ToString());
      for (int index = 0; index < this.NumUnknownAnalogs; ++index)
        this.AddControl((InputControlType) (400 + index), "Analog " + index.ToString(), 0.2f, 0.9f);
    }
    this.skipUpdateFrames = 1;
  }

  internal void Initialize(uint deviceHandle, InputDeviceInfo deviceInfo)
  {
    this.Initialize(deviceHandle, deviceInfo, this.profile);
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    if (this.skipUpdateFrames > 0)
    {
      --this.skipUpdateFrames;
    }
    else
    {
      IntPtr deviceState;
      if (Native.GetDeviceState(this.Handle, out deviceState))
      {
        Marshal.Copy(deviceState, this.buttons, 0, this.buttons.Length);
        deviceState = new IntPtr(deviceState.ToInt64() + (long) (this.buttons.Length * 2));
        Marshal.Copy(deviceState, this.analogs, 0, this.analogs.Length);
      }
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
  }

  public override bool ReadRawButtonState(int index)
  {
    return index < this.buttons.Length && this.buttons[index] > (short) -32767;
  }

  public override float ReadRawAnalogValue(int index)
  {
    return index < this.analogs.Length ? (float) this.analogs[index] / (float) short.MaxValue : 0.0f;
  }

  private static byte FloatToByte(float value)
  {
    return (byte) ((double) Mathf.Clamp01(value) * (double) byte.MaxValue);
  }

  public override void Vibrate(float leftMotor, float rightMotor)
  {
    Native.SetHapticState(this.Handle, NativeInputDevice.FloatToByte(leftMotor), NativeInputDevice.FloatToByte(rightMotor));
  }

  public override void SetLightColor(float red, float green, float blue)
  {
    Native.SetLightColor(this.Handle, NativeInputDevice.FloatToByte(red), NativeInputDevice.FloatToByte(green), NativeInputDevice.FloatToByte(blue));
  }

  public override void SetLightFlash(float flashOnDuration, float flashOffDuration)
  {
    Native.SetLightFlash(this.Handle, NativeInputDevice.FloatToByte(flashOnDuration), NativeInputDevice.FloatToByte(flashOffDuration));
  }

  public string GetAppleGlyphNameForControl(InputControlType controlType)
  {
    if (InputManager.NativeInputEnableMFi && this.Info.vendorID == ushort.MaxValue)
    {
      InputControlSource inputControlSource = this.controlSourceByTarget[(int) controlType];
      if (inputControlSource.SourceType != InputControlSourceType.None)
      {
        IntPtr glyphName;
        uint num;
        switch (inputControlSource.SourceType)
        {
          case InputControlSourceType.Button:
            num = Native.GetButtonGlyphName(this.Handle, (uint) inputControlSource.Index, out glyphName);
            break;
          case InputControlSourceType.Analog:
            num = Native.GetAnalogGlyphName(this.Handle, (uint) inputControlSource.Index, out glyphName);
            break;
          default:
            glyphName = IntPtr.Zero;
            num = 0U;
            break;
        }
        if (num > 0U)
        {
          this.glyphName.Clear();
          for (int ofs = 0; (long) ofs < (long) num; ++ofs)
            this.glyphName.Append((char) Marshal.ReadByte(glyphName, ofs));
          return this.glyphName.ToString();
        }
      }
    }
    return "";
  }

  public bool HasSameVendorID(InputDeviceInfo deviceInfo) => this.Info.HasSameVendorID(deviceInfo);

  public bool HasSameProductID(InputDeviceInfo deviceInfo)
  {
    return this.Info.HasSameProductID(deviceInfo);
  }

  public bool HasSameVersionNumber(InputDeviceInfo deviceInfo)
  {
    return this.Info.HasSameVersionNumber(deviceInfo);
  }

  public bool HasSameLocation(InputDeviceInfo deviceInfo) => this.Info.HasSameLocation(deviceInfo);

  public bool HasSameSerialNumber(InputDeviceInfo deviceInfo)
  {
    return this.Info.HasSameSerialNumber(deviceInfo);
  }

  public override bool IsSupportedOnThisPlatform
  {
    get => this.profile == null || this.profile.IsSupportedOnThisPlatform;
  }

  public override bool IsKnown => this.profile != null;

  public override int NumUnknownButtons => this.numUnknownButtons;

  public override int NumUnknownAnalogs => this.numUnknownAnalogs;
}
