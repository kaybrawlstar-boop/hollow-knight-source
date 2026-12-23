// Decompiled with JetBrains decompiler
// Type: XInputDotNetPure.GamePad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace XInputDotNetPure;

public class GamePad
{
  public static GamePadState GetState(PlayerIndex playerIndex)
  {
    IntPtr num = Marshal.AllocHGlobal(Marshal.SizeOf(typeof (GamePadState.RawState)));
    return new GamePadState(Imports.XInputGamePadGetState((uint) playerIndex, num) == 0U, (GamePadState.RawState) Marshal.PtrToStructure(num, typeof (GamePadState.RawState)));
  }

  public static void SetVibration(PlayerIndex playerIndex, float leftMotor, float rightMotor)
  {
    Imports.XInputGamePadSetState((uint) playerIndex, leftMotor, rightMotor);
  }
}
