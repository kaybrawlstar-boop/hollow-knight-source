// Decompiled with JetBrains decompiler
// Type: InControl.OneAxisInputControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

public class OneAxisInputControl : IInputControl
{
  private float sensitivity = 1f;
  private float lowerDeadZone;
  private float upperDeadZone = 1f;
  private float stateThreshold;
  protected bool isNullControl;
  public float FirstRepeatDelay = 0.8f;
  public float RepeatDelay = 0.1f;
  public bool Raw;
  private bool enabled = true;
  protected bool ownerEnabled = true;
  private ulong pendingTick;
  private bool pendingCommit;
  private float nextRepeatTime;
  private bool wasRepeated;
  private bool clearInputState;
  private InputControlState lastState;
  private InputControlState nextState;
  private InputControlState thisState;

  public ulong UpdateTick { get; protected set; }

  private void PrepareForUpdate(ulong updateTick)
  {
    if (this.isNullControl)
      return;
    if (updateTick < this.pendingTick)
      throw new InvalidOperationException("Cannot be updated with an earlier tick.");
    if (this.pendingCommit && (long) updateTick != (long) this.pendingTick)
      throw new InvalidOperationException("Cannot be updated for a new tick until pending tick is committed.");
    if (updateTick <= this.pendingTick)
      return;
    this.lastState = this.thisState;
    this.nextState.Reset();
    this.pendingTick = updateTick;
    this.pendingCommit = true;
  }

  public bool UpdateWithState(bool state, ulong updateTick, float deltaTime)
  {
    if (this.isNullControl)
      return false;
    this.PrepareForUpdate(updateTick);
    this.nextState.Set(state || this.nextState.State);
    return state;
  }

  public bool UpdateWithValue(float value, ulong updateTick, float deltaTime)
  {
    if (this.isNullControl)
      return false;
    this.PrepareForUpdate(updateTick);
    if ((double) Utility.Abs(value) <= (double) Utility.Abs(this.nextState.RawValue))
      return false;
    this.nextState.RawValue = value;
    if (!this.Raw)
      value = Utility.ApplyDeadZone(value, this.lowerDeadZone, this.upperDeadZone);
    this.nextState.Set(value, this.stateThreshold);
    return true;
  }

  internal bool UpdateWithRawValue(float value, ulong updateTick, float deltaTime)
  {
    if (this.isNullControl)
      return false;
    this.Raw = true;
    this.PrepareForUpdate(updateTick);
    if ((double) Utility.Abs(value) <= (double) Utility.Abs(this.nextState.RawValue))
      return false;
    this.nextState.RawValue = value;
    this.nextState.Set(value, this.stateThreshold);
    return true;
  }

  internal void SetValue(float value, ulong updateTick)
  {
    if (this.isNullControl)
      return;
    if (updateTick > this.pendingTick)
    {
      this.lastState = this.thisState;
      this.nextState.Reset();
      this.pendingTick = updateTick;
      this.pendingCommit = true;
    }
    this.nextState.RawValue = value;
    this.nextState.Set(value, this.StateThreshold);
  }

  public void ClearInputState()
  {
    this.lastState.Reset();
    this.thisState.Reset();
    this.nextState.Reset();
    this.wasRepeated = false;
    this.clearInputState = true;
  }

  public void Commit()
  {
    if (this.isNullControl)
      return;
    this.pendingCommit = false;
    this.thisState = this.nextState;
    if (this.clearInputState)
    {
      this.lastState = this.nextState;
      this.UpdateTick = this.pendingTick;
      this.clearInputState = false;
    }
    else
    {
      bool state1 = this.lastState.State;
      bool state2 = this.thisState.State;
      this.wasRepeated = false;
      if (state1 && !state2)
        this.nextRepeatTime = 0.0f;
      else if (state2)
      {
        float realtimeSinceStartup = Time.realtimeSinceStartup;
        if (!state1)
          this.nextRepeatTime = realtimeSinceStartup + this.FirstRepeatDelay;
        else if ((double) realtimeSinceStartup >= (double) this.nextRepeatTime)
        {
          this.wasRepeated = true;
          this.nextRepeatTime = realtimeSinceStartup + this.RepeatDelay;
        }
      }
      if (!(this.thisState != this.lastState))
        return;
      this.UpdateTick = this.pendingTick;
    }
  }

  public void CommitWithState(bool state, ulong updateTick, float deltaTime)
  {
    this.UpdateWithState(state, updateTick, deltaTime);
    this.Commit();
  }

  public void CommitWithValue(float value, ulong updateTick, float deltaTime)
  {
    this.UpdateWithValue(value, updateTick, deltaTime);
    this.Commit();
  }

  internal void CommitWithSides(
    InputControl negativeSide,
    InputControl positiveSide,
    ulong updateTick,
    float deltaTime)
  {
    this.LowerDeadZone = Mathf.Max(negativeSide.LowerDeadZone, positiveSide.LowerDeadZone);
    this.UpperDeadZone = Mathf.Min(negativeSide.UpperDeadZone, positiveSide.UpperDeadZone);
    this.Raw = negativeSide.Raw || positiveSide.Raw;
    this.CommitWithValue(Utility.ValueFromSides(negativeSide.RawValue, positiveSide.RawValue), updateTick, deltaTime);
  }

  public bool State => this.EnabledInHierarchy && this.thisState.State;

  public bool LastState => this.EnabledInHierarchy && this.lastState.State;

  public float Value => !this.EnabledInHierarchy ? 0.0f : this.thisState.Value;

  public float LastValue => !this.EnabledInHierarchy ? 0.0f : this.lastState.Value;

  public float RawValue => !this.EnabledInHierarchy ? 0.0f : this.thisState.RawValue;

  internal float NextRawValue => !this.EnabledInHierarchy ? 0.0f : this.nextState.RawValue;

  internal bool HasInput => this.EnabledInHierarchy && Utility.IsNotZero(this.thisState.Value);

  public bool HasChanged => this.EnabledInHierarchy && this.thisState != this.lastState;

  public bool IsPressed => this.EnabledInHierarchy && this.thisState.State;

  public bool WasPressed
  {
    get => this.EnabledInHierarchy && (bool) this.thisState && !(bool) this.lastState;
  }

  public bool WasReleased
  {
    get => this.EnabledInHierarchy && !(bool) this.thisState && (bool) this.lastState;
  }

  public bool WasRepeated => this.EnabledInHierarchy && this.wasRepeated;

  public float Sensitivity
  {
    get => this.sensitivity;
    set => this.sensitivity = Mathf.Clamp01(value);
  }

  public float LowerDeadZone
  {
    get => this.lowerDeadZone;
    set => this.lowerDeadZone = Mathf.Clamp01(value);
  }

  public float UpperDeadZone
  {
    get => this.upperDeadZone;
    set => this.upperDeadZone = Mathf.Clamp01(value);
  }

  public float StateThreshold
  {
    get => this.stateThreshold;
    set => this.stateThreshold = Mathf.Clamp01(value);
  }

  public bool IsNullControl => this.isNullControl;

  public bool Enabled
  {
    get => this.enabled;
    set => this.enabled = value;
  }

  public bool EnabledInHierarchy => this.enabled && this.ownerEnabled;

  public static implicit operator bool(OneAxisInputControl instance) => instance.State;

  public static implicit operator float(OneAxisInputControl instance) => instance.Value;
}
