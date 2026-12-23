// Decompiled with JetBrains decompiler
// Type: OnScreenDebugInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using Modding;
using System;
using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
public class OnScreenDebugInfo : MonoBehaviour
{
  private GameManager gm;
  private InputHandler ih;
  private float unloadTime;
  private float loadTime;
  private float frameRate;
  private string fps;
  private string infoString;
  private string versionNumber;
  private const float textWidth = 100f;
  private Rect loadProfilerRect;
  private Rect fpsRect;
  private Rect infoRect;
  private Rect inputRect;
  private Rect tfrRect;
  private bool showFPS;
  private bool showInfo;
  private bool showInput;
  private bool showLoadingTime;
  private bool showTFR;

  private void Awake()
  {
    if (ModLoader.LoadState == ModLoader.ModLoadState.NotStarted)
    {
      Modding.Logger.APILogger.Log("Main menu loading");
      ModLoader.LoadState = ModLoader.ModLoadState.Started;
      GameObject gameObject = new GameObject();
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) gameObject);
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated field
      new Thread(OnScreenDebugInfo.\u003C\u003EO.\u003C0\u003E__PreloadCommonTypes ?? (OnScreenDebugInfo.\u003C\u003EO.\u003C0\u003E__PreloadCommonTypes = new ThreadStart(ReflectionHelper.PreloadCommonTypes))).Start();
      gameObject.AddComponent<NonBouncer>().StartCoroutine((IEnumerator) ModLoader.LoadModsInit(gameObject));
    }
    else
      Modding.Logger.APILogger.LogDebug($"OnScreenDebugInfo: Already begun mod loading (state {ModLoader.LoadState})");
    this.orig_Awake();
  }

  private IEnumerator Start()
  {
    this.gm = GameManager.instance;
    this.gm.UnloadingLevel += new GameManager.UnloadLevel(this.OnLevelUnload);
    this.ih = this.gm.inputHandler;
    this.RetrieveInfo();
    GUI.depth = 2;
    while (this.showFPS)
    {
      if ((double) Time.timeScale == 1.0)
      {
        yield return (object) new WaitForSeconds(0.1f);
        this.frameRate = 1f / Time.deltaTime;
        this.fps = "FPS :" + Mathf.Round(this.frameRate).ToString();
      }
      else
        this.fps = "Pause";
      yield return (object) new WaitForSeconds(0.5f);
    }
  }

  private void LevelActivated(Scene sceneFrom, Scene sceneTo)
  {
    this.RetrieveInfo();
    if (!this.showLoadingTime)
      return;
    this.loadTime = (float) Math.Round((double) Time.realtimeSinceStartup - (double) this.unloadTime, 2);
  }

  private void OnEnable()
  {
    UnityEngine.SceneManagement.SceneManager.activeSceneChanged += new UnityAction<Scene, Scene>(this.LevelActivated);
  }

  private void OnDisable()
  {
    UnityEngine.SceneManagement.SceneManager.activeSceneChanged -= new UnityAction<Scene, Scene>(this.LevelActivated);
    if (!((UnityEngine.Object) this.gm != (UnityEngine.Object) null))
      return;
    this.gm.UnloadingLevel -= new GameManager.UnloadLevel(this.OnLevelUnload);
  }

  private void OnGUI()
  {
    if (!this.showInfo)
      return;
    if (this.showFPS)
      GUI.Label(this.fpsRect, this.fps);
    if (this.showInfo)
      GUI.Label(this.infoRect, this.infoString);
    if (this.showInput)
      GUI.Label(this.inputRect, this.ReadInput());
    if (this.showLoadingTime)
      GUI.Label(this.loadProfilerRect, this.loadTime.ToString() + "s");
    if (!this.showTFR)
      return;
    GUI.Label(this.tfrRect, "TFR: " + Application.targetFrameRate.ToString());
  }

  public void ShowFPS() => this.showFPS = !this.showFPS;

  public void ShowGameInfo() => this.showInfo = !this.showInfo;

  public void ShowInput() => this.showInput = !this.showInput;

  public void ShowLoadingTime() => this.showLoadingTime = !this.showLoadingTime;

  public void ShowTargetFrameRate() => this.showTFR = !this.showTFR;

  private void OnLevelUnload() => this.unloadTime = Time.realtimeSinceStartup;

  private void RetrieveInfo()
  {
    if ((UnityEngine.Object) this.gm == (UnityEngine.Object) null)
      this.gm = GameManager.instance;
    this.versionNumber = "1.5.78.11833";
    this.infoString = $"{Language.Language.Get("GAME_TITLE")}\r\n{this.versionNumber} {Language.Language.CurrentLanguage().ToString()}\r\n{this.gm.GetSceneNameString()}";
  }

  private string ReadInput()
  {
    Vector2 vector = this.ih.inputActions.moveVector.Vector;
    string str1 = vector.x.ToString();
    vector = this.ih.inputActions.moveVector.Vector;
    string str2 = vector.y.ToString();
    return "" + $"Move Vector: {str1}, {str2}" + $"\nMove Pressed: {(ValueType) (bool) (this.ih.inputActions.left.IsPressed ? 1 : (this.ih.inputActions.right.IsPressed ? 1 : 0))}" + $"\nMove Raw L: {this.ih.inputActions.left.RawValue} R: {this.ih.inputActions.right.RawValue}" + string.Format("\nInputX: " + this.ih.inputX.ToString()) + $"\nAny Key Down: {InputManager.AnyKeyIsPressed}";
  }

  private void orig_Awake()
  {
    this.fpsRect = new Rect(7f, 5f, 100f, 25f);
    this.infoRect = new Rect((float) (Screen.width - 105), 5f, 100f, 70f);
    this.inputRect = new Rect(7f, 65f, 300f, 120f);
    this.loadProfilerRect = new Rect((float) (Screen.width / 2) - 50f, 5f, 100f, 25f);
    this.tfrRect = new Rect(7f, 20f, 100f, 25f);
  }
}
