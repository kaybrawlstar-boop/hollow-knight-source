// Decompiled with JetBrains decompiler
// Type: tk2dUITouch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public struct tk2dUITouch
{
  public const int MOUSE_POINTER_FINGER_ID = 9999;

  public TouchPhase phase { get; private set; }

  public int fingerId { get; private set; }

  public Vector2 position { get; private set; }

  public Vector2 deltaPosition { get; private set; }

  public float deltaTime { get; private set; }

  public tk2dUITouch(
    TouchPhase _phase,
    int _fingerId,
    Vector2 _position,
    Vector2 _deltaPosition,
    float _deltaTime)
    : this()
  {
    this.phase = _phase;
    this.fingerId = _fingerId;
    this.position = _position;
    this.deltaPosition = _deltaPosition;
    this.deltaTime = _deltaTime;
  }

  public tk2dUITouch(Touch touch)
    : this()
  {
    this.phase = touch.phase;
    this.fingerId = touch.fingerId;
    this.position = touch.position;
    this.deltaPosition = this.deltaPosition;
    this.deltaTime = this.deltaTime;
  }

  public override string ToString()
  {
    return $"{this.phase.ToString()},{this.fingerId.ToString()},{this.position.ToString()},{this.deltaPosition.ToString()},{this.deltaTime.ToString()}";
  }
}
