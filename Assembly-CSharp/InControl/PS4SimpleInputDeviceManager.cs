// Decompiled with JetBrains decompiler
// Type: InControl.PS4SimpleInputDeviceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;

#nullable disable
namespace InControl;

public class PS4SimpleInputDeviceManager : InputDeviceManager
{
  private PS4SimpleInputDevice device;
  private bool isDeviceAttached;

  public PS4SimpleInputDevice Device => this.device;

  public PS4SimpleInputDeviceManager()
  {
    this.device = new PS4SimpleInputDevice();
    this.devices.Add((InputDevice) this.device);
    this.Update(0UL, 0.0f);
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    if (this.isDeviceAttached)
      return;
    InputManager.AttachDevice((InputDevice) this.device);
    this.isDeviceAttached = true;
  }

  public static bool CheckPlatformSupport(ICollection<string> errors) => false;

  internal static bool Enable()
  {
    List<string> errors = new List<string>();
    try
    {
      if (!PS4SimpleInputDeviceManager.CheckPlatformSupport((ICollection<string>) errors))
        return false;
      InputManager.AddDeviceManager<PS4SimpleInputDeviceManager>();
    }
    finally
    {
      foreach (string text in errors)
        Logger.LogError(text);
    }
    return true;
  }
}
