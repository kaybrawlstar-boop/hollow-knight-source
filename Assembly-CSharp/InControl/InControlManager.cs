// Decompiled with JetBrains decompiler
// Type: InControl.InControlManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace InControl;

public class InControlManager : SingletonMonoBehavior<InControlManager>
{
  public bool logDebugInfo = true;
  public bool invertYAxis;
  [SerializeField]
  private bool useFixedUpdate;
  public bool dontDestroyOnLoad = true;
  public bool suspendInBackground;
  public InControlUpdateMode updateMode;
  public bool enableICade;
  public bool enableXInput;
  public bool xInputOverrideUpdateRate;
  public int xInputUpdateRate;
  public bool xInputOverrideBufferSize;
  public int xInputBufferSize;
  public bool enableNativeInput = true;
  public bool nativeInputEnableXInput = true;
  public bool nativeInputEnableMFi;
  public bool nativeInputPreventSleep;
  public bool nativeInputOverrideUpdateRate;
  public int nativeInputUpdateRate;
  private bool applicationHasQuit;

  private void OnEnable()
  {
    if (this.EnforceSingleton)
      return;
    InputManager.InvertYAxis = this.invertYAxis;
    InputManager.SuspendInBackground = this.suspendInBackground;
    InputManager.EnableICade = this.enableICade;
    InputManager.EnableXInput = this.enableXInput;
    InputManager.XInputUpdateRate = (uint) Mathf.Max(this.xInputUpdateRate, 0);
    InputManager.XInputBufferSize = (uint) Mathf.Max(this.xInputBufferSize, 0);
    InputManager.EnableNativeInput = this.enableNativeInput;
    InputManager.NativeInputEnableXInput = this.nativeInputEnableXInput;
    InputManager.NativeInputEnableMFi = this.nativeInputEnableMFi;
    InputManager.NativeInputUpdateRate = (uint) Mathf.Max(this.nativeInputUpdateRate, 0);
    InputManager.NativeInputPreventSleep = this.nativeInputPreventSleep;
    if (InputManager.SetupInternal() && this.logDebugInfo)
    {
      Logger.OnLogMessage -= new Action<InControl.LogMessage>(InControlManager.LogMessage);
      Logger.OnLogMessage += new Action<InControl.LogMessage>(InControlManager.LogMessage);
      Logger.LogInfo($"InControl (version {InputManager.Version.ToString()})");
    }
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneWasLoaded);
    SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.OnSceneWasLoaded);
    if (!this.dontDestroyOnLoad)
      return;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
  }

  private void OnDisable()
  {
    if (this.IsNotTheSingleton)
      return;
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneWasLoaded);
    InputManager.ResetInternal();
  }

  private void Update()
  {
    if (this.IsNotTheSingleton || this.applicationHasQuit || this.updateMode != InControlUpdateMode.Default && (this.updateMode != InControlUpdateMode.FixedUpdate || !Utility.IsZero(Time.timeScale)))
      return;
    InputManager.UpdateInternal();
  }

  private void FixedUpdate()
  {
    if (this.IsNotTheSingleton || this.applicationHasQuit || this.updateMode != InControlUpdateMode.FixedUpdate)
      return;
    InputManager.UpdateInternal();
  }

  private void OnApplicationFocus(bool focusState)
  {
    if (this.IsNotTheSingleton || this.applicationHasQuit)
      return;
    InputManager.OnApplicationFocus(focusState);
  }

  private void OnApplicationPause(bool pauseState)
  {
    if (this.IsNotTheSingleton || this.applicationHasQuit)
      return;
    InputManager.OnApplicationPause(pauseState);
  }

  private void OnApplicationQuit()
  {
    if (this.IsNotTheSingleton || this.applicationHasQuit)
      return;
    InputManager.OnApplicationQuit();
    this.applicationHasQuit = true;
  }

  private void OnSceneWasLoaded(Scene scene, LoadSceneMode loadSceneMode)
  {
    if (this.IsNotTheSingleton || this.applicationHasQuit || loadSceneMode != LoadSceneMode.Single)
      return;
    InputManager.OnLevelWasLoaded();
  }

  private static void LogMessage(InControl.LogMessage logMessage)
  {
    switch (logMessage.type)
    {
      case LogMessageType.Info:
        Debug.Log((object) logMessage.text);
        break;
      case LogMessageType.Warning:
        Debug.LogWarning((object) logMessage.text);
        break;
      case LogMessageType.Error:
        Debug.LogError((object) logMessage.text);
        break;
    }
  }
}
