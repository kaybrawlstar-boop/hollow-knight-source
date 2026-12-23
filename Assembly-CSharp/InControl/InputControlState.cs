// Decompiled with JetBrains decompiler
// Type: InControl.InputControlState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl;

public struct InputControlState
{
  public bool State;
  public float Value;
  public float RawValue;

  public void Reset()
  {
    this.State = false;
    this.Value = 0.0f;
    this.RawValue = 0.0f;
  }

  public void Set(float value)
  {
    this.Value = value;
    this.State = Utility.IsNotZero(value);
  }

  public void Set(float value, float threshold)
  {
    this.Value = value;
    this.State = Utility.AbsoluteIsOverThreshold(value, threshold);
  }

  public void Set(bool state)
  {
    this.State = state;
    this.Value = state ? 1f : 0.0f;
    this.RawValue = this.Value;
  }

  public static implicit operator bool(InputControlState state) => state.State;

  public static implicit operator float(InputControlState state) => state.Value;

  public static bool operator ==(InputControlState a, InputControlState b)
  {
    return a.State == b.State && Utility.Approximately(a.Value, b.Value);
  }

  public static bool operator !=(InputControlState a, InputControlState b)
  {
    return a.State != b.State || !Utility.Approximately(a.Value, b.Value);
  }
}
