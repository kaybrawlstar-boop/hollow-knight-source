// Decompiled with JetBrains decompiler
// Type: InControl.MouseBindingSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

#nullable disable
namespace InControl;

public class MouseBindingSource : BindingSource
{
  public static float ScaleX = 0.05f;
  public static float ScaleY = 0.05f;
  public static float ScaleZ = 0.05f;
  public static float JitterThreshold = 0.05f;

  public Mouse Control { get; protected set; }

  internal MouseBindingSource()
  {
  }

  public MouseBindingSource(Mouse mouseControl) => this.Control = mouseControl;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static bool ButtonIsPressed(Mouse control)
  {
    return InputManager.MouseProvider.GetButtonIsPressed(control);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static bool NegativeScrollWheelIsActive(float threshold)
  {
    return (double) Mathf.Min(InputManager.MouseProvider.GetDeltaScroll() * MouseBindingSource.ScaleZ, 0.0f) < -(double) threshold;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static bool PositiveScrollWheelIsActive(float threshold)
  {
    return (double) Mathf.Max(0.0f, InputManager.MouseProvider.GetDeltaScroll() * MouseBindingSource.ScaleZ) > (double) threshold;
  }

  internal static float GetValue(Mouse mouseControl)
  {
    switch (mouseControl)
    {
      case Mouse.None:
        return 0.0f;
      case Mouse.NegativeX:
        return -Mathf.Min(InputManager.MouseProvider.GetDeltaX() * MouseBindingSource.ScaleX, 0.0f);
      case Mouse.PositiveX:
        return Mathf.Max(0.0f, InputManager.MouseProvider.GetDeltaX() * MouseBindingSource.ScaleX);
      case Mouse.NegativeY:
        return -Mathf.Min(InputManager.MouseProvider.GetDeltaY() * MouseBindingSource.ScaleY, 0.0f);
      case Mouse.PositiveY:
        return Mathf.Max(0.0f, InputManager.MouseProvider.GetDeltaY() * MouseBindingSource.ScaleY);
      case Mouse.PositiveScrollWheel:
        return Mathf.Max(0.0f, InputManager.MouseProvider.GetDeltaScroll() * MouseBindingSource.ScaleZ);
      case Mouse.NegativeScrollWheel:
        return -Mathf.Min(InputManager.MouseProvider.GetDeltaScroll() * MouseBindingSource.ScaleZ, 0.0f);
      default:
        return !InputManager.MouseProvider.GetButtonIsPressed(mouseControl) ? 0.0f : 1f;
    }
  }

  public override float GetValue(InputDevice inputDevice)
  {
    return MouseBindingSource.GetValue(this.Control);
  }

  public override bool GetState(InputDevice inputDevice)
  {
    return Utility.IsNotZero(this.GetValue(inputDevice));
  }

  public override string Name => this.Control.ToString();

  public override string DeviceName => "Mouse";

  public override InputDeviceClass DeviceClass => InputDeviceClass.Mouse;

  public override InputDeviceStyle DeviceStyle => InputDeviceStyle.Unknown;

  public override bool Equals(BindingSource other)
  {
    if (other == (BindingSource) null)
      return false;
    MouseBindingSource mouseBindingSource = other as MouseBindingSource;
    return (BindingSource) mouseBindingSource != (BindingSource) null && this.Control == mouseBindingSource.Control;
  }

  public override bool Equals(object other)
  {
    if (other == null)
      return false;
    MouseBindingSource mouseBindingSource = other as MouseBindingSource;
    return (BindingSource) mouseBindingSource != (BindingSource) null && this.Control == mouseBindingSource.Control;
  }

  public override int GetHashCode() => this.Control.GetHashCode();

  public override BindingSourceType BindingSourceType => BindingSourceType.MouseBindingSource;

  public override void Save(BinaryWriter writer) => writer.Write((int) this.Control);

  public override void Load(BinaryReader reader, ushort dataFormatVersion)
  {
    this.Control = (Mouse) reader.ReadInt32();
  }
}
