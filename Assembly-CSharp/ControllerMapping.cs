// Decompiled with JetBrains decompiler
// Type: ControllerMapping
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using System;

#nullable disable
[Serializable]
public class ControllerMapping
{
  public GamepadType gamepadType;
  public InputControlType jump = InputControlType.Action1;
  public InputControlType attack = InputControlType.Action3;
  public InputControlType dash = InputControlType.RightTrigger;
  public InputControlType cast = InputControlType.Action2;
  public InputControlType superDash = InputControlType.LeftTrigger;
  public InputControlType dreamNail = InputControlType.Action4;
  public InputControlType quickMap = InputControlType.LeftBumper;
  public InputControlType quickCast = InputControlType.RightBumper;
}
