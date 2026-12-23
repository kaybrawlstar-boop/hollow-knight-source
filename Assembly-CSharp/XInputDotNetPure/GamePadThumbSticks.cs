// Decompiled with JetBrains decompiler
// Type: XInputDotNetPure.GamePadThumbSticks
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace XInputDotNetPure;

public struct GamePadThumbSticks
{
  private GamePadThumbSticks.StickValue left;
  private GamePadThumbSticks.StickValue right;

  internal GamePadThumbSticks(
    GamePadThumbSticks.StickValue left,
    GamePadThumbSticks.StickValue right)
  {
    this.left = left;
    this.right = right;
  }

  public GamePadThumbSticks.StickValue Left => this.left;

  public GamePadThumbSticks.StickValue Right => this.right;

  public struct StickValue
  {
    private Vector2 vector;

    internal StickValue(float x, float y) => this.vector = new Vector2(x, y);

    public float X => this.vector.x;

    public float Y => this.vector.y;

    public Vector2 Vector => this.vector;
  }
}
