// Decompiled with JetBrains decompiler
// Type: PerformanceHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

#nullable disable
public class PerformanceHUD : MonoBehaviour
{
  private static PerformanceHUD shared;
  private int frameCounter;
  private int lastSecond;
  private int framesLastSecond;
  private GUIContent framesLastSecondContent;
  private Color framesColor;
  private bool fpsFrames;
  private float? instantaneousFrames;
  private int lastScreenWidth;
  private int lastScreenHeight;
  private GUIContent versionContent;
  private GUIContent memoryContent;
  private List<PerformanceHUD.LoadReport> loadReports;
  public static bool ShowVibrations;
  private GUIContent vibrationsContent;

  public static PerformanceHUD Shared => PerformanceHUD.shared;

  public static void Init()
  {
    if (!((UnityEngine.Object) PerformanceHUD.shared == (UnityEngine.Object) null))
      return;
    GameObject target = new GameObject(typeof (PerformanceHUD).Name);
    PerformanceHUD.shared = target.AddComponent<PerformanceHUD>();
    PerformanceHUD.shared.enabled = false;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
  }

  public bool FpsFrames
  {
    get => this.fpsFrames;
    set => this.fpsFrames = value;
  }

  protected void Awake()
  {
    this.frameCounter = 0;
    this.lastSecond = (int) Time.realtimeSinceStartup;
    this.framesLastSecondContent = new GUIContent("N/A");
    this.framesColor = Color.gray;
    BuildMetadata embedded = BuildMetadata.Embedded;
    if (embedded != null)
      this.versionContent = new GUIContent($"{embedded.BranchName} r{embedded.Revision} ({embedded.CommitTime.ToString()})");
    else
      this.versionContent = new GUIContent("No Build Metadata");
    this.memoryContent = new GUIContent("N/A");
    this.loadReports = new List<PerformanceHUD.LoadReport>();
    this.vibrationsContent = new GUIContent("");
  }

  protected void OnEnable()
  {
    GameManager.SceneTransitionBegan += new GameManager.SceneTransitionBeganDelegate(this.GameManager_SceneTransitionBegan);
  }

  protected void OnDisable()
  {
    GameManager.SceneTransitionBegan -= new GameManager.SceneTransitionBeganDelegate(this.GameManager_SceneTransitionBegan);
  }

  protected void Update()
  {
    ++this.frameCounter;
    int realtimeSinceStartup = (int) Time.realtimeSinceStartup;
    if (realtimeSinceStartup != this.lastSecond)
    {
      this.framesLastSecond = this.frameCounter;
      this.framesColor = this.framesLastSecond < 58 ? (this.framesLastSecond < 50 ? Color.red : Color.yellow) : Color.green;
      this.framesLastSecondContent.text = this.framesLastSecond.ToString();
      this.lastSecond = realtimeSinceStartup;
      this.frameCounter = 0;
      this.UpdateMemory();
    }
    this.instantaneousFrames = !this.fpsFrames ? new float?() : new float?(1f / Time.unscaledDeltaTime);
    if (!PerformanceHUD.ShowVibrations)
      return;
    VibrationMixer mixer = VibrationManager.GetMixer();
    if (mixer != null)
    {
      string str = "";
      for (int playingEmissionIndex = 0; playingEmissionIndex < mixer.PlayingEmissionCount; ++playingEmissionIndex)
      {
        if (str.Length > 0)
          str += ", ";
        str += mixer.GetPlayingEmission(playingEmissionIndex).ToString();
      }
      this.vibrationsContent.text = str;
    }
    else
      this.vibrationsContent.text = "";
  }

  private void GameManager_SceneTransitionBegan(SceneLoad sceneLoad)
  {
    PerformanceHUD.LoadReport loadReport = new PerformanceHUD.LoadReport()
    {
      Color = Color.white,
      Content = new GUIContent()
    };
    this.loadReports.Add(loadReport);
    while (this.loadReports.Count > 2)
      this.loadReports.RemoveAt(0);
    sceneLoad.FetchComplete += (SceneLoad.FetchCompleteDelegate) (() => this.UpdateSceneLoadRecordContent(sceneLoad, loadReport));
    sceneLoad.ActivationComplete += (SceneLoad.ActivationCompleteDelegate) (() => this.UpdateSceneLoadRecordContent(sceneLoad, loadReport));
    sceneLoad.Complete += (SceneLoad.CompleteDelegate) (() => this.UpdateSceneLoadRecordContent(sceneLoad, loadReport));
    sceneLoad.StartCalled += (SceneLoad.StartCalledDelegate) (() => this.UpdateSceneLoadRecordContent(sceneLoad, loadReport));
    sceneLoad.BossLoaded += (SceneLoad.BossLoadCompleteDelegate) (() => this.UpdateSceneLoadRecordContent(sceneLoad, loadReport));
    sceneLoad.Finish += (SceneLoad.FinishDelegate) (() => this.UpdateSceneLoadRecordContent(sceneLoad, loadReport));
    this.UpdateSceneLoadRecordContent(sceneLoad, loadReport);
  }

  private void UpdateSceneLoadRecordContent(SceneLoad sceneLoad, PerformanceHUD.LoadReport report)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append(sceneLoad.TargetSceneName);
    stringBuilder.Append(":    ");
    float num = 0.0f;
    for (int index = 0; index < 8; ++index)
    {
      SceneLoad.Phases phase = (SceneLoad.Phases) index;
      float? duration = sceneLoad.GetDuration(phase);
      if (duration.HasValue && (double) duration.Value > (double) Mathf.Epsilon)
      {
        stringBuilder.Append(phase.ToString());
        stringBuilder.Append(": ");
        stringBuilder.Append(duration.Value.ToString("0.00s"));
        stringBuilder.Append("    ");
        num += duration.Value;
      }
    }
    if ((double) num > (double) Mathf.Epsilon)
    {
      stringBuilder.Append("Total: ");
      stringBuilder.Append(num.ToString("0.00s"));
    }
    report.Color = (double) num <= 3.5 ? ((double) num <= 3.0 ? Color.white : Color.yellow) : Color.red;
    report.Content.text = stringBuilder.ToString();
    if (!sceneLoad.IsFinished || report.DidPost)
      return;
    report.DidPost = true;
  }

  private IEnumerator ReportUpload(WWW www)
  {
    yield return (object) www;
    Debug.LogFormat("Finished upload (isDone={0}, error={1}).", (object) www.isDone, (object) www.error);
  }

  private static string GetTimeStr(float? time)
  {
    return time.HasValue ? time.Value.ToString("0.00") + "s" : "N/A";
  }

  private void UpdateMemory()
  {
    double num = (double) GCManager.GetMemoryUsage() / 1024.0 / 1024.0;
    double systemMemorySize = (double) SystemInfo.systemMemorySize;
    this.memoryContent.text = $"Memory (CPU): {num.ToString("0.0")}/{systemMemorySize.ToString("0.0")} - {(GCManager.IsAutomaticCollectionEnabled ? "GC On" : "GC Off")}";
  }

  protected void OnGUI()
  {
    GUI.color = this.framesColor;
    this.LabelWithShadow(new Rect(0.0f, (float) (Screen.height - 24), (float) Screen.width, 24f), this.framesLastSecondContent);
    GUI.color = Color.white;
    this.LabelWithShadow(new Rect(0.0f, (float) (Screen.height - 48 /*0x30*/), (float) Screen.width, 24f), this.versionContent);
    GUI.color = Color.white;
    this.LabelWithShadow(new Rect(0.0f, (float) (Screen.height - 72), (float) Screen.width, 24f), this.memoryContent);
    for (int index = 0; index < this.loadReports.Count; ++index)
    {
      PerformanceHUD.LoadReport loadReport = this.loadReports[index];
      GUI.color = loadReport.Color;
      this.LabelWithShadow(new Rect(0.0f, (float) (Screen.height - 24 * (index + 4)), (float) Screen.width, 24f), loadReport.Content);
    }
    if (this.fpsFrames && this.instantaneousFrames.HasValue)
    {
      float num = this.instantaneousFrames.Value;
      if ((double) num < 57.5)
      {
        Color color = Color.yellow;
        if ((double) num < 50.5)
          color = Color.red;
        GUI.color = color;
        GUI.DrawTexture(new Rect(0.0f, 0.0f, 2f, (float) Screen.height), (Texture) Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect((float) (Screen.width - 2), 0.0f, 2f, (float) Screen.height), (Texture) Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(0.0f, 0.0f, (float) Screen.width, 2f), (Texture) Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(0.0f, (float) (Screen.height - 2), (float) Screen.width, 2f), (Texture) Texture2D.whiteTexture);
        GUI.color = Color.white;
      }
    }
    if (PerformanceHUD.ShowVibrations)
    {
      GUI.color = Color.white;
      this.LabelWithShadow(new Rect(0.0f, (float) (Screen.height - 144 /*0x90*/), (float) Screen.width, 24f), this.vibrationsContent);
    }
    if ((bool) (UnityEngine.Object) GameManager.instance && (bool) (UnityEngine.Object) GameManager.instance.sm)
    {
      SceneManager sm = GameManager.instance.sm;
      string text = $"Saturation: {sm.saturation}, Adjusted: {sm.AdjustSaturation(sm.saturation)}";
      GUI.color = Color.white;
      this.LabelWithShadow(new Rect(0.0f, (float) (Screen.height - 168), (float) Screen.width, 24f), new GUIContent(text));
    }
    StringBuilder ggInfo = new StringBuilder();
    int lineCount = 0;
    Action<string> action1 = (Action<string>) (line =>
    {
      if (lineCount > 0)
        ggInfo.Append('\n');
      ggInfo.Append(line);
      ++lineCount;
    });
    Action<string> action2 = (Action<string>) (text => ggInfo.Append(text));
    action1("Challenge Type: ");
    if (BossSceneController.IsBossScene)
    {
      if (BossSequenceController.IsInSequence)
        action2("Boss Sequence");
      else
        action2("Boss Statue");
      action1("Boss Level: ");
      action2(BossSceneController.Instance.BossLevel.ToString());
      action1("Boss Health: ");
      if (BossSceneController.Instance.BossHealthLookup.Count > 0)
      {
        foreach (KeyValuePair<HealthManager, BossSceneController.BossHealthDetails> keyValuePair in BossSceneController.Instance.BossHealthLookup)
          action1($" - {((bool) (UnityEngine.Object) keyValuePair.Key ? (object) keyValuePair.Key.gameObject.name : (object) "(missing)")} - Base: {keyValuePair.Value.baseHP}, Adjusted: {keyValuePair.Value.adjustedHP}, Current: {((bool) (UnityEngine.Object) keyValuePair.Key ? (object) keyValuePair.Key.hp.ToString() : (object) "(missing)")}");
      }
      else
        action1(" - (none)");
    }
    else
      action2("Regular");
    float height = (float) (24 + (lineCount - 1) * 16 /*0x10*/);
    this.LabelWithShadow(new Rect(0.0f, (float) (Screen.height - 168) - height, (float) Screen.width, height), new GUIContent(ggInfo.ToString()));
  }

  private void LabelWithShadow(Rect rect, GUIContent content)
  {
    Vector2 vector2 = GUI.skin.label.CalcSize(content);
    Color color = GUI.color;
    try
    {
      GUI.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
      GUI.DrawTexture(new Rect(rect.x, rect.y, vector2.x, rect.height), (Texture) Texture2D.whiteTexture);
      GUI.color = Color.black;
      GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), content);
      GUI.color = color;
      GUI.Label(new Rect(rect.x + 0.0f, rect.y + 0.0f, rect.width, rect.height), content);
    }
    finally
    {
      GUI.color = color;
    }
  }

  public class LoadReport
  {
    public Color Color;
    public GUIContent Content;
    public bool DidPost;
  }
}
