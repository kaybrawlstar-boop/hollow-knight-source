// Decompiled with JetBrains decompiler
// Type: InControl.InputControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl;

public class InputControl : OneAxisInputControl
{
  public static readonly InputControl Null;
  public bool Passive;
  private ulong zeroTick;

  public string Handle { get; protected set; }

  public InputControlType Target { get; protected set; }

  public bool IsButton { get; protected set; }

  public bool IsAnalog { get; protected set; }

  private InputControl()
  {
    this.Handle = "None";
    this.Target = InputControlType.None;
    this.Passive = false;
    this.IsButton = false;
    this.IsAnalog = false;
  }

  public InputControl(string handle, InputControlType target)
  {
    this.Handle = handle;
    this.Target = target;
    this.Passive = false;
    this.IsButton = Utility.TargetIsButton(target);
    this.IsAnalog = !this.IsButton;
  }

  public InputControl(string handle, InputControlType target, bool passive)
    : this(handle, target)
  {
    this.Passive = passive;
  }

  internal void SetZeroTick() => this.zeroTick = this.UpdateTick;

  internal bool IsOnZeroTick => (long) this.UpdateTick == (long) this.zeroTick;

  public bool IsStandard => Utility.TargetIsStandard(this.Target);

  static InputControl()
  {
    InputControl inputControl = new InputControl();
    inputControl.isNullControl = true;
    InputControl.Null = inputControl;
  }
}
