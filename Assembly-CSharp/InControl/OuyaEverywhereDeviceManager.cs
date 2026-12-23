// Decompiled with JetBrains decompiler
// Type: InControl.OuyaEverywhereDeviceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl;

public class OuyaEverywhereDeviceManager : InputDeviceManager
{
  private bool[] deviceConnected = new bool[4];

  public OuyaEverywhereDeviceManager()
  {
    for (int deviceIndex = 0; deviceIndex < 4; ++deviceIndex)
      this.devices.Add((InputDevice) new OuyaEverywhereDevice(deviceIndex));
  }

  public override void Update(ulong updateTick, float deltaTime)
  {
    for (int index = 0; index < 4; ++index)
    {
      OuyaEverywhereDevice device = this.devices[index] as OuyaEverywhereDevice;
      if (device.IsConnected != this.deviceConnected[index])
      {
        if (device.IsConnected)
        {
          device.BeforeAttach();
          InputManager.AttachDevice((InputDevice) device);
        }
        else
          InputManager.DetachDevice((InputDevice) device);
        this.deviceConnected[index] = device.IsConnected;
      }
    }
  }

  public static void Enable()
  {
  }
}
