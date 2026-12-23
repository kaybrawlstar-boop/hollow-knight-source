// Decompiled with JetBrains decompiler
// Type: Modding.Mod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using Modding.Patches;
using MonoMod.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Modding;

/// <inheritdoc cref="T:Modding.Loggable" />
/// <inheritdoc cref="T:Modding.IMod" />
/// <summary>Base mod class.</summary>
[PublicAPI]
public abstract class Mod : Loggable, IMod, ILogger
{
  private readonly string _globalSettingsPath;
  private readonly System.Type globalSettingsType;
  private readonly FastReflectionDelegate onLoadGlobalSettings;
  private readonly FastReflectionDelegate onSaveGlobalSettings;
  private readonly System.Type saveSettingsType;
  private readonly FastReflectionDelegate onLoadSaveSettings;
  private readonly FastReflectionDelegate onSaveSaveSettings;
  /// <summary>The Mods Name</summary>
  public readonly string Name;

  /// <inheritdoc />
  /// <summary>
  ///     Constructs the mod, assigns the instance and sets the name.
  /// </summary>
  protected Mod(string name = null)
  {
    if (string.IsNullOrEmpty(name))
      name = this.GetType().Name;
    System.Type type1 = ((IEnumerable<System.Type>) this.GetType().GetInterfaces()).FirstOrDefault<System.Type>((Func<System.Type, bool>) (x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof (IGlobalSettings<>)));
    if ((object) type1 != null)
    {
      this.globalSettingsType = type1.GetGenericArguments()[0];
      foreach (MethodInfo method in type1.GetMethods())
      {
        switch (method.Name)
        {
          case "OnLoadGlobal":
            this.onLoadGlobalSettings = method.GetFastDelegate();
            break;
          case "OnSaveGlobal":
            this.onSaveGlobalSettings = method.GetFastDelegate();
            break;
        }
      }
    }
    System.Type type2 = ((IEnumerable<System.Type>) this.GetType().GetInterfaces()).FirstOrDefault<System.Type>((Func<System.Type, bool>) (x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof (ILocalSettings<>)));
    if ((object) type2 != null)
    {
      this.saveSettingsType = type2.GetGenericArguments()[0];
      foreach (MethodInfo method in type2.GetMethods())
      {
        switch (method.Name)
        {
          case "OnLoadLocal":
            this.onLoadSaveSettings = method.GetFastDelegate();
            break;
          case "OnSaveLocal":
            this.onSaveSaveSettings = method.GetFastDelegate();
            break;
        }
      }
    }
    this.Name = name;
    this.Log("Initializing");
    if (this._globalSettingsPath == null)
      this._globalSettingsPath = this.GetGlobalSettingsPath();
    this.LoadGlobalSettings();
    this.HookSaveMethods();
  }

  private string GetGlobalSettingsPath()
  {
    string path2 = this.GetType().Name + ".GlobalSettings.json";
    string path = Path.Combine(Path.GetDirectoryName(this.GetType().Assembly.Location), path2);
    if (!File.Exists(path))
      return Path.Combine(Application.persistentDataPath, path2);
    this.Log("Overriding Global Settings path with Mod directory");
    return path;
  }

  /// <inheritdoc />
  /// <summary>Get's the Mod's Name</summary>
  /// <returns></returns>
  public string GetName() => this.Name;

  /// <inheritdoc />
  /// <summary>
  ///     Returns the objects to preload in order for the mod to work.
  /// </summary>
  /// <returns>A List of tuples containing scene name, object name</returns>
  public virtual List<(string, string)> GetPreloadNames() => (List<(string, string)>) null;

  /// <summary>
  /// A list of requested scenes to be preloaded and actions to execute on loading of those scenes
  /// </summary>
  /// <returns>List of tuples containg scene names and the respective actions.</returns>
  public virtual (string, Func<IEnumerator>)[] PreloadSceneHooks()
  {
    return Array.Empty<(string, Func<IEnumerator>)>();
  }

  /// <inheritdoc />
  /// <summary>Called after preloading of all mods.</summary>
  /// <param name="preloadedObjects">The preloaded objects relevant to this <see cref="T:Modding.Mod" /></param>
  public virtual void Initialize(
    Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
  {
    this.Initialize();
  }

  /// <inheritdoc />
  /// <summary>Returns version of Mod</summary>
  /// <returns>Mod Version</returns>
  public virtual string GetVersion() => "UNKNOWN";

  /// <summary>
  ///     Controls when this mod should load compared to other mods.  Defaults to ordered by name.
  /// </summary>
  /// <returns></returns>
  public virtual int LoadPriority() => 1;

  /// <summary>Called after preloading of all mods.</summary>
  public virtual void Initialize()
  {
  }

  /// <summary>
  ///     If this mod defines a menu via the <see cref="T:Modding.IMenuMod" /> or <see cref="T:Modding.ICustomMenuMod" /> interfaces, override this method to
  ///     change the text of the button to jump to this mod's menu.
  /// </summary>
  /// <returns></returns>
  public virtual string GetMenuButtonText()
  {
    return $"{this.GetName()} {Language.Language.Get("MAIN_OPTIONS", "MainMenu")}";
  }

  private void HookSaveMethods()
  {
    ModHooks.ApplicationQuitHook += new Action(this.SaveGlobalSettings);
    ModHooks.SaveLocalSettings += new Action<ModSavegameData>(this.SaveLocalSettings);
    ModHooks.LoadLocalSettings += new Action<ModSavegameData>(this.LoadLocalSettings);
    SceneManager.activeSceneChanged += new UnityAction<Scene, Scene>(this.SceneChanged);
  }

  private void SceneChanged(Scene arg0, Scene arg1)
  {
    if (arg1.name != "Menu_Title")
      return;
    System.Type saveSettingsType = this.saveSettingsType;
    if ((object) saveSettingsType == null)
      return;
    object obj = this.onLoadSaveSettings((object) this, Activator.CreateInstance(saveSettingsType));
  }

  private void LoadGlobalSettings()
  {
    try
    {
      System.Type globalSettingsType = this.globalSettingsType;
      if ((object) globalSettingsType == null || !File.Exists(this._globalSettingsPath))
        return;
      this.Log("Loading Global Settings");
      if (this.TryLoadGlobalSettings(this._globalSettingsPath, globalSettingsType))
        return;
      this.LogError("Null global settings passed to " + this.GetName());
      string str = this._globalSettingsPath + ".bak";
      if (!File.Exists(str))
        return;
      if (this.TryLoadGlobalSettings(str, globalSettingsType))
      {
        this.Log("Successfully loaded global settings from backup");
        File.Delete(this._globalSettingsPath);
        File.Copy(str, this._globalSettingsPath);
      }
      this.LogError("Failed to load global settings from backup");
    }
    catch (Exception ex)
    {
      this.LogError((object) ex);
    }
  }

  /// <summary>
  /// Try to load the global settings from the given path. Returns true if the global settings were successfully loaded.
  /// </summary>
  private bool TryLoadGlobalSettings(string path, System.Type saveType)
  {
    using (FileStream fileStream = File.OpenRead(this._globalSettingsPath))
    {
      using (StreamReader streamReader = new StreamReader((Stream) fileStream))
      {
        object obj1 = JsonConvert.DeserializeObject(streamReader.ReadToEnd(), saveType, new JsonSerializerSettings()
        {
          ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
          TypeNameHandling = TypeNameHandling.Auto,
          ObjectCreationHandling = ObjectCreationHandling.Replace,
          Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
        });
        if (obj1 == null)
          return false;
        object obj2 = this.onLoadGlobalSettings((object) this, obj1);
        return true;
      }
    }
  }

  /// <summary>Save global settings to saves folder.</summary>
  protected void SaveGlobalSettings()
  {
    try
    {
      if ((object) this.globalSettingsType == null)
        return;
      this.Log("Saving Global Settings");
      object obj = this.onSaveGlobalSettings((object) this);
      if (obj == null)
        return;
      if (File.Exists(this._globalSettingsPath + ".bak"))
        File.Delete(this._globalSettingsPath + ".bak");
      if (File.Exists(this._globalSettingsPath))
        File.Move(this._globalSettingsPath, this._globalSettingsPath + ".bak");
      using (FileStream fileStream = File.Create(this._globalSettingsPath))
      {
        using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
          streamWriter.Write(JsonConvert.SerializeObject(obj, Formatting.Indented, new JsonSerializerSettings()
          {
            ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
            TypeNameHandling = TypeNameHandling.Auto,
            Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
          }));
      }
    }
    catch (Exception ex)
    {
      this.LogError((object) ex);
    }
  }

  private void LoadLocalSettings(ModSavegameData data)
  {
    try
    {
      System.Type saveSettingsType = this.saveSettingsType;
      JToken jtoken;
      if ((object) saveSettingsType == null || !data.modData.TryGetValue(this.GetName(), out jtoken))
        return;
      object obj = this.onLoadSaveSettings((object) this, jtoken.ToObject(saveSettingsType, JsonSerializer.Create(new JsonSerializerSettings()
      {
        ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
        TypeNameHandling = TypeNameHandling.Auto,
        ObjectCreationHandling = ObjectCreationHandling.Replace,
        Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
      })));
    }
    catch (Exception ex)
    {
      this.LogError((object) ex);
    }
  }

  private void SaveLocalSettings(ModSavegameData data)
  {
    try
    {
      if ((object) this.saveSettingsType == null)
        return;
      object o = this.onSaveSaveSettings((object) this);
      if (o == null)
        return;
      data.modData[this.GetName()] = JToken.FromObject(o, JsonSerializer.Create(new JsonSerializerSettings()
      {
        ContractResolver = (IContractResolver) ShouldSerializeContractResolver.Instance,
        TypeNameHandling = TypeNameHandling.Auto,
        Converters = (IList<JsonConverter>) JsonConverterTypes.ConverterTypes
      }));
    }
    catch (Exception ex)
    {
      this.LogError((object) ex);
    }
  }
}
