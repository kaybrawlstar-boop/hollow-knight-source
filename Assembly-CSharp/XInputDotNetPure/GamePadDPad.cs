// Decompiled with JetBrains decompiler
// Type: XInputDotNetPure.GamePadDPad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace XInputDotNetPure;

public struct GamePadDPad
{
  private ButtonState up;
  private ButtonState down;
  private ButtonState left;
  private ButtonState right;

  internal GamePadDPad(ButtonState up, ButtonState down, ButtonState left, ButtonState right)
  {
    this.up = up;
    this.down = down;
    this.left = left;
    this.right = right;
  }

  public ButtonState Up => this.up;

  public ButtonState Down => this.down;

  public ButtonState Left => this.left;

  public ButtonState Right => this.right;
}
