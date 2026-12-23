// Decompiled with JetBrains decompiler
// Type: InControl.SwitchSimpleInputDeviceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;

#nullable disable
namespace InControl;

public class SwitchSimpleInputDeviceManager : InputDeviceManager
{
  private SwitchSimpleInputDevice device;
  private bool isDeviceAttached;

  public SwitchSimpleInputDevice Device => this.device;

  public SwitchSimpleInputDeviceManager()
  {
    this.device = new SwitchSimpleInputDevice();
    this.devices.Add((InputDevice) this.device);
    this.Update(0UL, 0.0f);
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    if (this.device.IsConnected == this.isDeviceAttached)
      return;
    if (this.device.IsConnected)
      InputManager.AttachDevice((InputDevice) this.device);
    else
      InputManager.DetachDevice((InputDevice) this.device);
    this.isDeviceAttached = this.device.IsConnected;
  }

  public static bool CheckPlatformSupport(ICollection<string> errors) => false;

  internal static bool Enable()
  {
    List<string> errors = new List<string>();
    try
    {
      if (!SwitchSimpleInputDeviceManager.CheckPlatformSupport((ICollection<string>) errors))
        return false;
      InputManager.AddDeviceManager<SwitchSimpleInputDeviceManager>();
    }
    finally
    {
      foreach (string text in errors)
        Logger.LogError(text);
    }
    return true;
  }
}
