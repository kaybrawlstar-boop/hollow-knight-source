// Decompiled with JetBrains decompiler
// Type: Modding.KeybindUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using System;

#nullable disable
namespace Modding;

/// <summary>Utils for interacting with InControl keybindings.</summary>
public static class KeybindUtil
{
  /// <summary>
  /// Gets a <c>KeyOrMouseBinding</c> from a player action.
  /// </summary>
  /// <param name="action">The player action</param>
  /// <returns></returns>
  public static InputHandler.KeyOrMouseBinding GetKeyOrMouseBinding(this PlayerAction action)
  {
    foreach (BindingSource binding in action.Bindings)
    {
      InputHandler.KeyOrMouseBinding keyOrMouseBinding;
      switch (binding)
      {
        case KeyBindingSource keyBindingSource:
          if (keyBindingSource.Control.IncludeCount == 1)
          {
            keyOrMouseBinding = new InputHandler.KeyOrMouseBinding(keyBindingSource.Control.GetInclude(0));
            break;
          }
          goto default;
        case MouseBindingSource mouseBindingSource:
          keyOrMouseBinding = new InputHandler.KeyOrMouseBinding(mouseBindingSource.Control);
          break;
        default:
          keyOrMouseBinding = new InputHandler.KeyOrMouseBinding();
          break;
      }
      InputHandler.KeyOrMouseBinding val = keyOrMouseBinding;
      if (!InputHandler.KeyOrMouseBinding.IsNone(val))
        return val;
    }
    return new InputHandler.KeyOrMouseBinding();
  }

  /// <summary>
  /// Adds a binding to the player action based on a <c>KeyOrMouseBinding</c>.
  /// </summary>
  /// <param name="action">The player action</param>
  /// <param name="binding">The binding</param>
  public static void AddKeyOrMouseBinding(
    this PlayerAction action,
    InputHandler.KeyOrMouseBinding binding)
  {
    if (binding.Key != Key.None)
    {
      action.AddBinding((BindingSource) new KeyBindingSource(new KeyCombo(new Key[1]
      {
        binding.Key
      })));
    }
    else
    {
      if (binding.Mouse == Mouse.None)
        return;
      action.AddBinding((BindingSource) new MouseBindingSource(binding.Mouse));
    }
  }

  /// <summary>Parses a key or mouse binding from a string.</summary>
  /// <param name="src">The source string</param>
  /// <returns></returns>
  public static InputHandler.KeyOrMouseBinding? ParseBinding(string src)
  {
    Key result1;
    if (Enum.TryParse<Key>(src, out result1))
      return new InputHandler.KeyOrMouseBinding?(new InputHandler.KeyOrMouseBinding(result1));
    Mouse result2;
    return Enum.TryParse<Mouse>(src, out result2) ? new InputHandler.KeyOrMouseBinding?(new InputHandler.KeyOrMouseBinding(result2)) : new InputHandler.KeyOrMouseBinding?();
  }

  /// <summary>Gets a controller button binding for a player action.</summary>
  /// <param name="ac">The player action.</param>
  /// <returns></returns>
  public static InputControlType GetControllerButtonBinding(this PlayerAction ac)
  {
    foreach (BindingSource binding in ac.Bindings)
    {
      if (binding is DeviceBindingSource deviceBindingSource)
        return deviceBindingSource.Control;
    }
    return InputControlType.None;
  }

  /// <summary>
  /// Adds a controller button binding to the player action based on a <c>InputControlType</c>.
  /// </summary>
  /// <param name="action">The player action</param>
  /// <param name="binding">The binding</param>
  public static void AddInputControlType(this PlayerAction action, InputControlType binding)
  {
    if (binding == InputControlType.None)
      return;
    action.AddBinding((BindingSource) new DeviceBindingSource(binding));
  }

  /// <summary>Parses a InputControlType binding from a string.</summary>
  /// <param name="src">The source string</param>
  /// <returns></returns>
  public static InputControlType? ParseInputControlTypeBinding(string src)
  {
    InputControlType result;
    return Enum.TryParse<InputControlType>(src, out result) ? new InputControlType?(result) : new InputControlType?();
  }
}
