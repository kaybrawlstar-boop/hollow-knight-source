// Decompiled with JetBrains decompiler
// Type: InControl.Touch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

public class Touch
{
  public const int FingerID_None = -1;
  public const int FingerID_Mouse = -2;
  public int fingerId;
  public int mouseButton;
  public TouchPhase phase;
  public int tapCount;
  public Vector2 position;
  public Vector2 startPosition;
  public Vector2 deltaPosition;
  public Vector2 lastPosition;
  public float deltaTime;
  public ulong updateTick;
  public TouchType type;
  public float altitudeAngle;
  public float azimuthAngle;
  public float maximumPossiblePressure;
  public float pressure;
  public float radius;
  public float radiusVariance;

  internal Touch()
  {
    this.fingerId = -1;
    this.phase = TouchPhase.Ended;
  }

  internal void Reset()
  {
    this.fingerId = -1;
    this.mouseButton = 0;
    this.phase = TouchPhase.Ended;
    this.tapCount = 0;
    this.position = Vector2.zero;
    this.startPosition = Vector2.zero;
    this.deltaPosition = Vector2.zero;
    this.lastPosition = Vector2.zero;
    this.deltaTime = 0.0f;
    this.updateTick = 0UL;
    this.type = TouchType.Direct;
    this.altitudeAngle = 0.0f;
    this.azimuthAngle = 0.0f;
    this.maximumPossiblePressure = 1f;
    this.pressure = 0.0f;
    this.radius = 0.0f;
    this.radiusVariance = 0.0f;
  }

  [Obsolete("normalizedPressure is deprecated, please use NormalizedPressure instead.")]
  public float normalizedPressure
  {
    get => Mathf.Clamp(this.pressure / this.maximumPossiblePressure, 1f / 1000f, 1f);
  }

  public float NormalizedPressure
  {
    get => Mathf.Clamp(this.pressure / this.maximumPossiblePressure, 1f / 1000f, 1f);
  }

  public bool IsMouse => this.type == TouchType.Mouse;

  internal void SetWithTouchData(UnityEngine.Touch touch, ulong updateTick, float deltaTime)
  {
    this.phase = touch.phase;
    this.tapCount = touch.tapCount;
    this.mouseButton = 0;
    this.altitudeAngle = touch.altitudeAngle;
    this.azimuthAngle = touch.azimuthAngle;
    this.maximumPossiblePressure = touch.maximumPossiblePressure;
    this.pressure = touch.pressure;
    this.radius = touch.radius;
    this.radiusVariance = touch.radiusVariance;
    Vector2 position = touch.position;
    position.x = Mathf.Clamp(position.x, 0.0f, (float) Screen.width);
    position.y = Mathf.Clamp(position.y, 0.0f, (float) Screen.height);
    if (this.phase == TouchPhase.Began)
    {
      this.startPosition = position;
      this.deltaPosition = Vector2.zero;
      this.lastPosition = position;
      this.position = position;
    }
    else
    {
      if (this.phase == TouchPhase.Stationary)
        this.phase = TouchPhase.Moved;
      this.deltaPosition = position - this.lastPosition;
      this.lastPosition = this.position;
      this.position = position;
    }
    this.deltaTime = deltaTime;
    this.updateTick = updateTick;
  }

  internal bool SetWithMouseData(int button, ulong updateTick, float deltaTime)
  {
    if (Input.touchCount > 0 || button < 0 || button > 2)
      return false;
    Vector2 position = InputManager.MouseProvider.GetPosition();
    Vector2 vector2 = new Vector2(Mathf.Round(position.x), Mathf.Round(position.y));
    Mouse control = (Mouse) (1 + button);
    if (InputManager.MouseProvider.GetButtonWasPressed(control))
    {
      this.phase = TouchPhase.Began;
      this.pressure = 1f;
      this.maximumPossiblePressure = 1f;
      this.tapCount = 1;
      this.type = TouchType.Mouse;
      this.mouseButton = button;
      this.startPosition = vector2;
      this.deltaPosition = Vector2.zero;
      this.lastPosition = vector2;
      this.position = vector2;
      this.deltaTime = deltaTime;
      this.updateTick = updateTick;
      return true;
    }
    if (InputManager.MouseProvider.GetButtonWasReleased(control))
    {
      this.phase = TouchPhase.Ended;
      this.pressure = 0.0f;
      this.maximumPossiblePressure = 1f;
      this.tapCount = 1;
      this.type = TouchType.Mouse;
      this.mouseButton = button;
      this.deltaPosition = vector2 - this.lastPosition;
      this.lastPosition = this.position;
      this.position = vector2;
      this.deltaTime = deltaTime;
      this.updateTick = updateTick;
      return true;
    }
    if (!InputManager.MouseProvider.GetButtonIsPressed(control))
      return false;
    this.phase = TouchPhase.Moved;
    this.pressure = 1f;
    this.maximumPossiblePressure = 1f;
    this.tapCount = 1;
    this.type = TouchType.Mouse;
    this.mouseButton = button;
    this.deltaPosition = vector2 - this.lastPosition;
    this.lastPosition = this.position;
    this.position = vector2;
    this.deltaTime = deltaTime;
    this.updateTick = updateTick;
    return true;
  }
}
