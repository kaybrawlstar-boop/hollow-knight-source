// Decompiled with JetBrains decompiler
// Type: InControl.OuyaEverywhereDevice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl;

public class OuyaEverywhereDevice : InputDevice
{
  private const float LowerDeadZone = 0.2f;
  private const float UpperDeadZone = 0.9f;

  public int DeviceIndex { get; private set; }

  public OuyaEverywhereDevice(int deviceIndex)
    : base("OUYA Controller")
  {
    this.DeviceIndex = deviceIndex;
    this.SortOrder = deviceIndex;
    this.Meta = "OUYA Everywhere Device #" + deviceIndex.ToString();
    this.AddControl(InputControlType.LeftStickLeft, "Left Stick Left");
    this.AddControl(InputControlType.LeftStickRight, "Left Stick Right");
    this.AddControl(InputControlType.LeftStickUp, "Left Stick Up");
    this.AddControl(InputControlType.LeftStickDown, "Left Stick Down");
    this.AddControl(InputControlType.RightStickLeft, "Right Stick Left");
    this.AddControl(InputControlType.RightStickRight, "Right Stick Right");
    this.AddControl(InputControlType.RightStickUp, "Right Stick Up");
    this.AddControl(InputControlType.RightStickDown, "Right Stick Down");
    this.AddControl(InputControlType.LeftTrigger, "Left Trigger");
    this.AddControl(InputControlType.RightTrigger, "Right Trigger");
    this.AddControl(InputControlType.DPadUp, "DPad Up");
    this.AddControl(InputControlType.DPadDown, "DPad Down");
    this.AddControl(InputControlType.DPadLeft, "DPad Left");
    this.AddControl(InputControlType.DPadRight, "DPad Right");
    this.AddControl(InputControlType.Action1, "O");
    this.AddControl(InputControlType.Action2, "A");
    this.AddControl(InputControlType.Action3, "Y");
    this.AddControl(InputControlType.Action4, "U");
    this.AddControl(InputControlType.LeftBumper, "Left Bumper");
    this.AddControl(InputControlType.RightBumper, "Right Bumper");
    this.AddControl(InputControlType.LeftStickButton, "Left Stick Button");
    this.AddControl(InputControlType.RightStickButton, "Right Stick Button");
    this.AddControl(InputControlType.Menu, "Menu");
  }

  public void BeforeAttach()
  {
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
  }

  public bool IsConnected => false;
}
