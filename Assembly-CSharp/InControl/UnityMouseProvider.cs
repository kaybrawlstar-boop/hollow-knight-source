// Decompiled with JetBrains decompiler
// Type: InControl.UnityMouseProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

#nullable disable
namespace InControl;

public class UnityMouseProvider : IMouseProvider
{
  private const string mouseXAxis = "mouse x";
  private const string mouseYAxis = "mouse y";
  private readonly bool[] lastButtonPressed = new bool[16 /*0x10*/];
  private readonly bool[] buttonPressed = new bool[16 /*0x10*/];
  private Vector2 lastPosition;
  private Vector2 position;
  private Vector2 delta;
  private float scroll;

  public void Setup() => this.ClearState();

  public void Reset() => this.ClearState();

  public void Update()
  {
    if (Input.mousePresent)
    {
      Array.Copy((Array) this.buttonPressed, (Array) this.lastButtonPressed, this.buttonPressed.Length);
      this.buttonPressed[1] = UnityMouseProvider.SafeGetMouseButton(0);
      this.buttonPressed[2] = UnityMouseProvider.SafeGetMouseButton(1);
      this.buttonPressed[3] = UnityMouseProvider.SafeGetMouseButton(2);
      this.buttonPressed[10] = UnityMouseProvider.SafeGetMouseButton(3);
      this.buttonPressed[11] = UnityMouseProvider.SafeGetMouseButton(4);
      this.buttonPressed[12] = UnityMouseProvider.SafeGetMouseButton(5);
      this.buttonPressed[13] = UnityMouseProvider.SafeGetMouseButton(6);
      this.buttonPressed[14] = UnityMouseProvider.SafeGetMouseButton(7);
      this.buttonPressed[15] = UnityMouseProvider.SafeGetMouseButton(8);
      this.lastPosition = this.position;
      this.position = (Vector2) Input.mousePosition;
      this.delta = new Vector2(Input.GetAxisRaw("mouse x"), Input.GetAxisRaw("mouse y"));
      this.scroll = Input.mouseScrollDelta.y;
    }
    else
      this.ClearState();
  }

  private static bool SafeGetMouseButton(int button)
  {
    try
    {
      return Input.GetMouseButton(button);
    }
    catch (ArgumentException ex)
    {
    }
    return false;
  }

  private void ClearState()
  {
    Array.Clear((Array) this.lastButtonPressed, 0, this.lastButtonPressed.Length);
    Array.Clear((Array) this.buttonPressed, 0, this.buttonPressed.Length);
    this.lastPosition = Vector2.zero;
    this.position = Vector2.zero;
    this.delta = Vector2.zero;
    this.scroll = 0.0f;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public Vector2 GetPosition() => this.position;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public float GetDeltaX() => this.delta.x;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public float GetDeltaY() => this.delta.y;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public float GetDeltaScroll() => this.scroll;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool GetButtonIsPressed(Mouse control) => this.buttonPressed[(int) control];

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool GetButtonWasPressed(Mouse control)
  {
    return this.buttonPressed[(int) control] && !this.lastButtonPressed[(int) control];
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool GetButtonWasReleased(Mouse control)
  {
    return !this.buttonPressed[(int) control] && this.lastButtonPressed[(int) control];
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool HasMousePresent() => Input.mousePresent;
}
