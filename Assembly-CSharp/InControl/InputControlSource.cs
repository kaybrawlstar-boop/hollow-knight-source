// Decompiled with JetBrains decompiler
// Type: InControl.InputControlSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public struct InputControlSource(InputControlSourceType sourceType, int index)
{
  [SerializeField]
  private InputControlSourceType sourceType = sourceType;
  [SerializeField]
  private int index = index;

  public InputControlSourceType SourceType
  {
    get => this.sourceType;
    set => this.sourceType = value;
  }

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public InputControlSource(KeyCode keyCode)
    : this(InputControlSourceType.KeyCode, (int) keyCode)
  {
  }

  public float GetValue(InputDevice inputDevice)
  {
    switch (this.SourceType)
    {
      case InputControlSourceType.None:
        return 0.0f;
      case InputControlSourceType.Button:
        return !this.GetState(inputDevice) ? 0.0f : 1f;
      case InputControlSourceType.Analog:
        return inputDevice.ReadRawAnalogValue(this.Index);
      case InputControlSourceType.KeyCode:
        return !this.GetState(inputDevice) ? 0.0f : 1f;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public bool GetState(InputDevice inputDevice)
  {
    switch (this.SourceType)
    {
      case InputControlSourceType.None:
        return false;
      case InputControlSourceType.Button:
        return inputDevice.ReadRawButtonState(this.Index);
      case InputControlSourceType.Analog:
        return Utility.IsNotZero(this.GetValue(inputDevice));
      case InputControlSourceType.KeyCode:
        return Input.GetKey((KeyCode) this.Index);
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public string ToCode()
  {
    return $"new InputControlSource( InputControlSourceType.{this.SourceType.ToString()}, {this.Index.ToString()} )";
  }
}
