// Decompiled with JetBrains decompiler
// Type: XInputDotNetPure.GamePadTriggers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace XInputDotNetPure;

public struct GamePadTriggers
{
  private float left;
  private float right;

  internal GamePadTriggers(float left, float right)
  {
    this.left = left;
    this.right = right;
  }

  public float Left => this.left;

  public float Right => this.right;
}
