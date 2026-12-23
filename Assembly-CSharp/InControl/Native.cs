// Decompiled with JetBrains decompiler
// Type: InControl.Native
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace InControl;

internal static class Native
{
  private const string libraryName = "InControlNative";
  private const CallingConvention callingConvention = CallingConvention.Cdecl;

  [DllImport("InControlNative", EntryPoint = "InControl_Init", CallingConvention = CallingConvention.Cdecl)]
  public static extern void Init(NativeInputOptions options);

  [DllImport("InControlNative", EntryPoint = "InControl_Stop", CallingConvention = CallingConvention.Cdecl)]
  public static extern void Stop();

  [DllImport("InControlNative", EntryPoint = "InControl_GetVersionInfo", CallingConvention = CallingConvention.Cdecl)]
  public static extern void GetVersionInfo(out NativeVersionInfo versionInfo);

  [DllImport("InControlNative", EntryPoint = "InControl_GetDeviceInfo", CallingConvention = CallingConvention.Cdecl)]
  public static extern bool GetDeviceInfo(uint handle, out InputDeviceInfo deviceInfo);

  [DllImport("InControlNative", EntryPoint = "InControl_GetDeviceState", CallingConvention = CallingConvention.Cdecl)]
  public static extern bool GetDeviceState(uint handle, out IntPtr deviceState);

  [DllImport("InControlNative", EntryPoint = "InControl_GetDeviceEvents", CallingConvention = CallingConvention.Cdecl)]
  public static extern int GetDeviceEvents(out IntPtr deviceEvents);

  [DllImport("InControlNative", EntryPoint = "InControl_SetHapticState", CallingConvention = CallingConvention.Cdecl)]
  public static extern void SetHapticState(uint handle, byte motor0, byte motor1);

  [DllImport("InControlNative", EntryPoint = "InControl_SetLightColor", CallingConvention = CallingConvention.Cdecl)]
  public static extern void SetLightColor(uint handle, byte red, byte green, byte blue);

  [DllImport("InControlNative", EntryPoint = "InControl_SetLightFlash", CallingConvention = CallingConvention.Cdecl)]
  public static extern void SetLightFlash(uint handle, byte flashOnDuration, byte flashOffDuration);

  [DllImport("InControlNative", EntryPoint = "InControl_GetAnalogGlyphName", CallingConvention = CallingConvention.Cdecl)]
  public static extern uint GetAnalogGlyphName(uint handle, uint index, out IntPtr glyphName);

  [DllImport("InControlNative", EntryPoint = "InControl_GetButtonGlyphName", CallingConvention = CallingConvention.Cdecl)]
  public static extern uint GetButtonGlyphName(uint handle, uint index, out IntPtr glyphName);
}
