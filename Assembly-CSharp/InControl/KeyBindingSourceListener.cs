// Decompiled with JetBrains decompiler
// Type: InControl.KeyBindingSourceListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl;

public class KeyBindingSourceListener : BindingSourceListener
{
  private KeyCombo detectFound;
  private int detectPhase;

  public void Reset()
  {
    this.detectFound.Clear();
    this.detectPhase = 0;
  }

  public BindingSource Listen(BindingListenOptions listenOptions, InputDevice device)
  {
    if (!listenOptions.IncludeKeys)
      return (BindingSource) null;
    if (this.detectFound.IncludeCount > 0 && !this.detectFound.IsPressed && this.detectPhase == 2)
    {
      KeyBindingSource keyBindingSource = new KeyBindingSource(this.detectFound);
      this.Reset();
      return (BindingSource) keyBindingSource;
    }
    KeyCombo keyCombo = KeyCombo.Detect(listenOptions.IncludeModifiersAsFirstClassKeys);
    if (keyCombo.IncludeCount > 0)
    {
      if (this.detectPhase == 1)
      {
        this.detectFound = keyCombo;
        this.detectPhase = 2;
      }
    }
    else if (this.detectPhase == 0)
      this.detectPhase = 1;
    return (BindingSource) null;
  }
}
