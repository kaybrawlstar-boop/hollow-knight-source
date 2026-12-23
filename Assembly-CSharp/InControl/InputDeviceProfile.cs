// Decompiled with JetBrains decompiler
// Type: InControl.InputDeviceProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace InControl;

[Preserve]
[Serializable]
public class InputDeviceProfile
{
  private static readonly HashSet<System.Type> hiddenProfiles = new HashSet<System.Type>();
  [SerializeField]
  private InputDeviceProfileType profileType;
  [SerializeField]
  private string deviceName = "";
  [SerializeField]
  [TextArea]
  private string deviceNotes = "";
  [SerializeField]
  private InputDeviceClass deviceClass;
  [SerializeField]
  private InputDeviceStyle deviceStyle;
  [SerializeField]
  private float sensitivity = 1f;
  [SerializeField]
  private float lowerDeadZone = 0.2f;
  [SerializeField]
  private float upperDeadZone = 0.9f;
  [SerializeField]
  private string[] includePlatforms = new string[0];
  [SerializeField]
  private string[] excludePlatforms = new string[0];
  [SerializeField]
  private int minSystemBuildNumber;
  [SerializeField]
  private int maxSystemBuildNumber;
  [SerializeField]
  private VersionInfo minUnityVersion = VersionInfo.Min;
  [SerializeField]
  private VersionInfo maxUnityVersion = VersionInfo.Max;
  [SerializeField]
  private InputDeviceMatcher[] matchers = new InputDeviceMatcher[0];
  [SerializeField]
  private InputDeviceMatcher[] lastResortMatchers = new InputDeviceMatcher[0];
  [SerializeField]
  private InputControlMapping[] analogMappings = new InputControlMapping[0];
  [SerializeField]
  private InputControlMapping[] buttonMappings = new InputControlMapping[0];
  protected static readonly InputControlSource MenuKey = new InputControlSource(KeyCode.Menu);
  protected static readonly InputControlSource EscapeKey = new InputControlSource(KeyCode.Escape);

  public InputDeviceProfileType ProfileType
  {
    get => this.profileType;
    protected set => this.profileType = value;
  }

  public string DeviceName
  {
    get => this.deviceName;
    protected set => this.deviceName = value;
  }

  public string DeviceNotes
  {
    get => this.deviceNotes;
    protected set => this.deviceNotes = value;
  }

  public InputDeviceClass DeviceClass
  {
    get => this.deviceClass;
    protected set => this.deviceClass = value;
  }

  public InputDeviceStyle DeviceStyle
  {
    get => this.deviceStyle;
    protected set => this.deviceStyle = value;
  }

  public float Sensitivity
  {
    get => this.sensitivity;
    protected set => this.sensitivity = Mathf.Clamp01(value);
  }

  public float LowerDeadZone
  {
    get => this.lowerDeadZone;
    protected set => this.lowerDeadZone = Mathf.Clamp01(value);
  }

  public float UpperDeadZone
  {
    get => this.upperDeadZone;
    protected set => this.upperDeadZone = Mathf.Clamp01(value);
  }

  public InputControlMapping[] AnalogMappings
  {
    get => this.analogMappings;
    protected set => this.analogMappings = value;
  }

  public InputControlMapping[] ButtonMappings
  {
    get => this.buttonMappings;
    protected set => this.buttonMappings = value;
  }

  public string[] IncludePlatforms
  {
    get => this.includePlatforms;
    protected set => this.includePlatforms = value;
  }

  public string[] ExcludePlatforms
  {
    get => this.excludePlatforms;
    protected set => this.excludePlatforms = value;
  }

  public int MinSystemBuildNumber
  {
    get => this.minSystemBuildNumber;
    protected set => this.minSystemBuildNumber = value;
  }

  public int MaxSystemBuildNumber
  {
    get => this.maxSystemBuildNumber;
    protected set => this.maxSystemBuildNumber = value;
  }

  public VersionInfo MinUnityVersion
  {
    get => this.minUnityVersion;
    protected set => this.minUnityVersion = value;
  }

  public VersionInfo MaxUnityVersion
  {
    get => this.maxUnityVersion;
    protected set => this.maxUnityVersion = value;
  }

  public InputDeviceMatcher[] Matchers
  {
    get => this.matchers;
    protected set => this.matchers = value;
  }

  public InputDeviceMatcher[] LastResortMatchers
  {
    get => this.lastResortMatchers;
    protected set => this.lastResortMatchers = value;
  }

  public static InputDeviceProfile CreateInstanceOfType(System.Type type)
  {
    InputDeviceProfile instance = (InputDeviceProfile) Activator.CreateInstance(type);
    instance.Define();
    return instance;
  }

  public static InputDeviceProfile CreateInstanceOfType(string typeName)
  {
    System.Type type = System.Type.GetType(typeName);
    if (!(type == (System.Type) null))
      return InputDeviceProfile.CreateInstanceOfType(type);
    Logger.LogWarning($"Cannot find type: {typeName}(is the IL2CPP stripping level too high?)");
    return (InputDeviceProfile) null;
  }

  public virtual void Define()
  {
    this.profileType = this.GetType().GetCustomAttributes(typeof (NativeInputDeviceProfileAttribute), false).Length != 0 ? InputDeviceProfileType.Native : InputDeviceProfileType.Unity;
  }

  public bool Matches(InputDeviceInfo deviceInfo) => this.Matches(deviceInfo, this.Matchers);

  public bool LastResortMatches(InputDeviceInfo deviceInfo)
  {
    return this.Matches(deviceInfo, this.LastResortMatchers);
  }

  public bool Matches(InputDeviceInfo deviceInfo, InputDeviceMatcher[] matchers)
  {
    if (matchers != null)
    {
      int length = matchers.Length;
      for (int index = 0; index < length; ++index)
      {
        if (matchers[index].Matches(deviceInfo))
          return true;
      }
    }
    return false;
  }

  public bool IsSupportedOnThisPlatform
  {
    get
    {
      VersionInfo versionInfo = VersionInfo.UnityVersion();
      if (versionInfo < this.MinUnityVersion || versionInfo > this.MaxUnityVersion)
        return false;
      int systemBuildNumber = Utility.GetSystemBuildNumber();
      if (this.MaxSystemBuildNumber > 0 && systemBuildNumber > this.MaxSystemBuildNumber || this.MinSystemBuildNumber > 0 && systemBuildNumber < this.MinSystemBuildNumber)
        return false;
      if (this.ExcludePlatforms != null)
      {
        int length = this.ExcludePlatforms.Length;
        for (int index = 0; index < length; ++index)
        {
          if (InputManager.Platform.Contains(this.ExcludePlatforms[index].ToUpper()))
            return false;
        }
      }
      if (this.IncludePlatforms == null || this.IncludePlatforms.Length == 0)
        return true;
      if (this.IncludePlatforms != null)
      {
        int length = this.IncludePlatforms.Length;
        for (int index = 0; index < length; ++index)
        {
          if (InputManager.Platform.Contains(this.IncludePlatforms[index].ToUpper()))
            return true;
        }
      }
      return false;
    }
  }

  public static void Hide(System.Type type) => InputDeviceProfile.hiddenProfiles.Add(type);

  public bool IsHidden => InputDeviceProfile.hiddenProfiles.Contains(this.GetType());

  public bool IsNotHidden => !this.IsHidden;

  public int AnalogCount => this.AnalogMappings.Length;

  public int ButtonCount => this.ButtonMappings.Length;

  protected static InputControlSource Button(int index)
  {
    return new InputControlSource(InputControlSourceType.Button, index);
  }

  protected static InputControlSource Analog(int index)
  {
    return new InputControlSource(InputControlSourceType.Analog, index);
  }

  protected static InputControlMapping LeftStickLeftMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Left Stick Left",
      Target = InputControlType.LeftStickLeft,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping LeftStickRightMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Left Stick Right",
      Target = InputControlType.LeftStickRight,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping LeftStickUpMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Left Stick Up",
      Target = InputControlType.LeftStickUp,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping LeftStickDownMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Left Stick Down",
      Target = InputControlType.LeftStickDown,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping LeftStickUpMapping2(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Left Stick Up",
      Target = InputControlType.LeftStickUp,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping LeftStickDownMapping2(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Left Stick Down",
      Target = InputControlType.LeftStickDown,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping RightStickLeftMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Right Stick Left",
      Target = InputControlType.RightStickLeft,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping RightStickRightMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Right Stick Right",
      Target = InputControlType.RightStickRight,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping RightStickUpMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Right Stick Up",
      Target = InputControlType.RightStickUp,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping RightStickDownMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Right Stick Down",
      Target = InputControlType.RightStickDown,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping RightStickUpMapping2(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Right Stick Up",
      Target = InputControlType.RightStickUp,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping RightStickDownMapping2(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Right Stick Down",
      Target = InputControlType.RightStickDown,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping LeftTriggerMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Left Trigger",
      Target = InputControlType.LeftTrigger,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.MinusOneToOne,
      TargetRange = InputRangeType.ZeroToOne,
      IgnoreInitialZeroValue = true
    };
  }

  protected static InputControlMapping RightTriggerMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "Right Trigger",
      Target = InputControlType.RightTrigger,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.MinusOneToOne,
      TargetRange = InputRangeType.ZeroToOne,
      IgnoreInitialZeroValue = true
    };
  }

  protected static InputControlMapping DPadLeftMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "DPad Left",
      Target = InputControlType.DPadLeft,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping DPadRightMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "DPad Right",
      Target = InputControlType.DPadRight,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping DPadUpMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "DPad Up",
      Target = InputControlType.DPadUp,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping DPadDownMapping(int analog)
  {
    return new InputControlMapping()
    {
      Name = "DPad Down",
      Target = InputControlType.DPadDown,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping DPadUpMapping2(int analog)
  {
    return new InputControlMapping()
    {
      Name = "DPad Up",
      Target = InputControlType.DPadUp,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }

  protected static InputControlMapping DPadDownMapping2(int analog)
  {
    return new InputControlMapping()
    {
      Name = "DPad Down",
      Target = InputControlType.DPadDown,
      Source = InputDeviceProfile.Analog(analog),
      SourceRange = InputRangeType.ZeroToMinusOne,
      TargetRange = InputRangeType.ZeroToOne
    };
  }
}
