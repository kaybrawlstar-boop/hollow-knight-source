// Decompiled with JetBrains decompiler
// Type: Modding.Converters.PlayerActionSetConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using Newtonsoft.Json;
using System;

#nullable disable
namespace Modding.Converters;

/// <summary>
/// JsonConverter to serialize and deserialize classes that derive from <c>PlayerActionSet</c>.<br />
/// The target class needs to have a parameterless constructor
/// that initializes the player actions that get read/written.<br />
/// All of the added actions will get processed,
/// so if there are unmappable actions, an <c>IMappablePlayerActions</c> interface should be added
/// to filter the mappable keybinds.
/// </summary>
public class PlayerActionSetConverter : JsonConverter
{
  /// <inheritdoc />
  public override bool CanConvert(System.Type objectType)
  {
    return objectType.IsSubclassOf(typeof (PlayerActionSet));
  }

  /// <inheritdoc />
  public override object ReadJson(
    JsonReader reader,
    System.Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    PlayerActionSet instance = (PlayerActionSet) Activator.CreateInstance(objectType);
    Predicate<string> predicate = instance is IMappablePlayerActions mappablePlayerActions ? new Predicate<string>(mappablePlayerActions.IsMappable) : (Predicate<string>) (_ => true);
    reader.Read();
    while (reader.TokenType == JsonToken.PropertyName)
    {
      string actionName = (string) reader.Value;
      if (!predicate(actionName))
      {
        reader.Read();
        reader.Read();
      }
      else
      {
        PlayerAction playerActionByName = instance.GetPlayerActionByName(actionName);
        reader.Read();
        if (playerActionByName != null)
        {
          if (reader.Value is string src)
          {
            if (src == new InputHandler.KeyOrMouseBinding().ToString() || src == InputControlType.None.ToString())
            {
              playerActionByName.ClearBindings();
            }
            else
            {
              InputHandler.KeyOrMouseBinding? binding = KeybindUtil.ParseBinding(src);
              if (binding.HasValue)
              {
                InputHandler.KeyOrMouseBinding valueOrDefault = binding.GetValueOrDefault();
                playerActionByName.ClearBindings();
                playerActionByName.AddKeyOrMouseBinding(valueOrDefault);
              }
              else
              {
                InputControlType? controlTypeBinding = KeybindUtil.ParseInputControlTypeBinding(src);
                if (controlTypeBinding.HasValue)
                {
                  InputControlType valueOrDefault = controlTypeBinding.GetValueOrDefault();
                  playerActionByName.ClearBindings();
                  playerActionByName.AddInputControlType(valueOrDefault);
                }
                else
                  Modding.Logger.APILogger.LogWarn("Invalid keybinding " + src);
              }
            }
          }
          else
            Modding.Logger.APILogger.LogWarn($"Expected string for keybind, got `{reader.Value}");
        }
        else
          Modding.Logger.APILogger.LogWarn("Invalid keybind name " + actionName);
        reader.Read();
      }
    }
    return (object) instance;
  }

  /// <inheritdoc />
  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    PlayerActionSet playerActionSet = (PlayerActionSet) value;
    Predicate<string> predicate = !(playerActionSet is IMappablePlayerActions mappablePlayerActions) ? (Predicate<string>) (_ => true) : new Predicate<string>(mappablePlayerActions.IsMappable);
    writer.WriteStartObject();
    foreach (PlayerAction action in playerActionSet.Actions)
    {
      if (predicate(action.Name))
      {
        writer.WritePropertyName(action.Name);
        InputHandler.KeyOrMouseBinding keyOrMouseBinding = action.GetKeyOrMouseBinding();
        InputControlType controllerButtonBinding = action.GetControllerButtonBinding();
        if (keyOrMouseBinding.Key != Key.None)
          writer.WriteValue(keyOrMouseBinding.ToString());
        else if (controllerButtonBinding != InputControlType.None)
          writer.WriteValue(controllerButtonBinding.ToString());
        else
          writer.WriteValue("None");
      }
    }
    writer.WriteEndObject();
  }
}
