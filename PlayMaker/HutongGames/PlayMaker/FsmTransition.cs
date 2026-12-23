// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmTransition
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmTransition : IEquatable<FsmTransition>
{
  [SerializeField]
  private FsmEvent fsmEvent;
  [SerializeField]
  private string toState;
  [SerializeField]
  private FsmTransition.CustomLinkStyle linkStyle;
  [SerializeField]
  private FsmTransition.CustomLinkConstraint linkConstraint;
  [SerializeField]
  private byte colorIndex;
  [NonSerialized]
  private FsmState toFsmState;

  public FsmTransition()
  {
  }

  public FsmTransition(FsmTransition source)
  {
    this.fsmEvent = source.FsmEvent;
    this.toState = source.toState;
    this.linkStyle = source.linkStyle;
    this.linkConstraint = source.linkConstraint;
    this.colorIndex = source.colorIndex;
  }

  public FsmEvent FsmEvent
  {
    get => this.fsmEvent;
    set => this.fsmEvent = value;
  }

  public string ToState
  {
    get => this.toState;
    set => this.toState = value;
  }

  public FsmState ToFsmState
  {
    get => this.toFsmState;
    set => this.toFsmState = value;
  }

  public FsmTransition.CustomLinkStyle LinkStyle
  {
    get => this.linkStyle;
    set => this.linkStyle = value;
  }

  public FsmTransition.CustomLinkConstraint LinkConstraint
  {
    get => this.linkConstraint;
    set => this.linkConstraint = value;
  }

  public int ColorIndex
  {
    get => (int) this.colorIndex;
    set => this.colorIndex = (byte) Mathf.Clamp(value, 0, PlayMakerPrefs.Colors.Length - 1);
  }

  public string EventName
  {
    get => !FsmEvent.IsNullOrEmpty(this.fsmEvent) ? this.fsmEvent.Name : string.Empty;
  }

  public bool Equals(FsmTransition other)
  {
    if (other == null)
      return false;
    if (this == other)
      return true;
    return !(other.toState != this.toState) && other.EventName == this.EventName;
  }

  public enum CustomLinkStyle : byte
  {
    Default,
    Bezier,
    Circuit,
    Direct,
  }

  public enum CustomLinkConstraint : byte
  {
    None,
    LockLeft,
    LockRight,
  }
}
