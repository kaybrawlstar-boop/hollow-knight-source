// Decompiled with JetBrains decompiler
// Type: GlobalEnums.CancelAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace GlobalEnums;

public enum CancelAction
{
  DoNothing = 0,
  GoToMainMenu = 1,
  GoToOptionsMenu = 2,
  GoToVideoMenu = 3,
  GoToPauseMenu = 4,
  LeaveOptionsMenu = 5,
  GoToExitPrompt = 6,
  GoToProfileMenu = 7,
  GoToControllerMenu = 8,
  ApplyRemapGamepadSettings = 9,
  ApplyAudioSettings = 10, // 0x0000000A
  ApplyVideoSettings = 11, // 0x0000000B
  ApplyGameSettings = 12, // 0x0000000C
  ApplyKeyboardSettings = 13, // 0x0000000D
  CustomCancelAction = 14, // 0x0000000E
  GoToExtrasMenu = 14, // 0x0000000E
  ApplyControllerSettings = 15, // 0x0000000F
  GoToExplicitSwitchUser = 16, // 0x00000010
  ReturnToProfileMenu = 17, // 0x00000011
}
