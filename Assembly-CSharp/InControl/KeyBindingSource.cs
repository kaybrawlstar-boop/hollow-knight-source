// Decompiled with JetBrains decompiler
// Type: InControl.KeyBindingSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.IO;

#nullable disable
namespace InControl;

public class KeyBindingSource : BindingSource
{
  public KeyCombo Control { get; protected set; }

  internal KeyBindingSource()
  {
  }

  public KeyBindingSource(KeyCombo keyCombo) => this.Control = keyCombo;

  public KeyBindingSource(params Key[] keys) => this.Control = new KeyCombo(keys);

  public override float GetValue(InputDevice inputDevice)
  {
    return !this.GetState(inputDevice) ? 0.0f : 1f;
  }

  public override bool GetState(InputDevice inputDevice) => this.Control.IsPressed;

  public override string Name => this.Control.ToString();

  public override string DeviceName => "Keyboard";

  public override InputDeviceClass DeviceClass => InputDeviceClass.Keyboard;

  public override InputDeviceStyle DeviceStyle => InputDeviceStyle.Unknown;

  public override bool Equals(BindingSource other)
  {
    if (other == (BindingSource) null)
      return false;
    KeyBindingSource keyBindingSource = other as KeyBindingSource;
    return (BindingSource) keyBindingSource != (BindingSource) null && this.Control == keyBindingSource.Control;
  }

  public override bool Equals(object other)
  {
    if (other == null)
      return false;
    KeyBindingSource keyBindingSource = other as KeyBindingSource;
    return (BindingSource) keyBindingSource != (BindingSource) null && this.Control == keyBindingSource.Control;
  }

  public override int GetHashCode() => this.Control.GetHashCode();

  public override BindingSourceType BindingSourceType => BindingSourceType.KeyBindingSource;

  public override void Load(BinaryReader reader, ushort dataFormatVersion)
  {
    KeyCombo keyCombo = new KeyCombo();
    keyCombo.Load(reader, dataFormatVersion);
    this.Control = keyCombo;
  }

  public override void Save(BinaryWriter writer) => this.Control.Save(writer);
}
