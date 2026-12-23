// Decompiled with JetBrains decompiler
// Type: Modding.Console
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding;

internal class Console : MonoBehaviour
{
  private static GameObject _overlayCanvas;
  private static GameObject _textPanel;
  private static Font _font;
  private bool _enabled = true;
  private readonly List<string> _messages = new List<string>(25);
  private KeyCode _toggleKey = KeyCode.F10;
  private int _maxMessageCount = 25;
  private int _fontSize = 12;
  private const int MSG_LENGTH = 80 /*0x50*/;
  private static readonly string[] OSFonts = new string[4]
  {
    "Consolas",
    "Menlo",
    "Courier New",
    "DejaVu Mono"
  };

  [PublicAPI]
  public void Start()
  {
    this.LoadSettings();
    if ((UnityEngine.Object) Console._font == (UnityEngine.Object) null)
      Console._font = Font.CreateDynamicFontFromOSFont(Console.OSFonts, this._fontSize);
    if ((UnityEngine.Object) Console._font == (UnityEngine.Object) null)
      Console._font = UnityEngine.Resources.GetBuiltinResource((System.Type) typeof (Font), "Arial.ttf") as Font;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    if ((UnityEngine.Object) Console._overlayCanvas != (UnityEngine.Object) null)
      return;
    Console._overlayCanvas = CanvasUtil.CreateCanvas(RenderMode.ScreenSpaceOverlay, new Vector2(1920f, 1080f));
    Console._overlayCanvas.name = "ModdingApiConsoleLog";
    CanvasGroup component = Console._overlayCanvas.GetComponent<CanvasGroup>();
    component.interactable = false;
    component.blocksRaycasts = false;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) Console._overlayCanvas);
    Console._textPanel = CanvasUtil.CreateTextPanel(CanvasUtil.CreateImagePanel(Console._overlayCanvas, CanvasUtil.NullSprite(new byte[4]
    {
      (byte) 128 /*0x80*/,
      (byte) 0,
      (byte) 0,
      (byte) 0
    }), new CanvasUtil.RectData(new Vector2(500f, 800f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero)), string.Join(string.Empty, this._messages.ToArray()), this._fontSize, TextAnchor.LowerLeft, new CanvasUtil.RectData(new Vector2(-5f, -5f), Vector2.zero, Vector2.zero, Vector2.one), Console._font);
    Console._textPanel.GetComponent<Text>().horizontalOverflow = HorizontalWrapMode.Wrap;
  }

  private void LoadSettings()
  {
    InGameConsoleSettings consoleSettings = ModHooks.GlobalSettings.ConsoleSettings;
    this._toggleKey = consoleSettings.ToggleHotkey;
    if (this._toggleKey == KeyCode.Escape)
    {
      Logger.APILogger.LogError("Esc cannot be used as hotkey for console togging");
      this._toggleKey = consoleSettings.ToggleHotkey = KeyCode.F10;
    }
    this._maxMessageCount = consoleSettings.MaxMessageCount;
    if (this._maxMessageCount <= 0)
    {
      Logger.APILogger.LogError($"Specified max console message count {this._maxMessageCount} is invalid");
      this._maxMessageCount = consoleSettings.MaxMessageCount = 24;
    }
    this._fontSize = consoleSettings.FontSize;
    if (this._fontSize <= 0)
    {
      Logger.APILogger.LogError($"Specified console font size {this._fontSize} is invalid");
      this._fontSize = consoleSettings.FontSize = 12;
    }
    string font = consoleSettings.Font;
    if (string.IsNullOrEmpty(font))
      return;
    Console._font = Font.CreateDynamicFontFromOSFont(font, this._fontSize);
    if (!((UnityEngine.Object) Console._font == (UnityEngine.Object) null))
      return;
    Logger.APILogger.LogError($"Specified font {font} not found.");
  }

  [PublicAPI]
  public void Update()
  {
    if (!Input.GetKeyDown(this._toggleKey))
      return;
    this.StartCoroutine(this._enabled ? (IEnumerator) CanvasUtil.FadeOutCanvasGroup(Console._overlayCanvas.GetComponent<CanvasGroup>()) : (IEnumerator) CanvasUtil.FadeInCanvasGroup(Console._overlayCanvas.GetComponent<CanvasGroup>()));
    this._enabled = !this._enabled;
  }

  public void AddText(string message, LogLevel level)
  {
    IEnumerable<string> strings = Console.Chunks(message, 80 /*0x50*/);
    string str1 = $"<color={ModHooks.GlobalSettings.ConsoleSettings.DefaultColor}>";
    if (ModHooks.GlobalSettings.ConsoleSettings.UseLogColors)
    {
      string str2;
      switch (level)
      {
        case LogLevel.Fine:
          str2 = $"<color={ModHooks.GlobalSettings.ConsoleSettings.FineColor}>";
          break;
        case LogLevel.Debug:
          str2 = $"<color={ModHooks.GlobalSettings.ConsoleSettings.DebugColor}>";
          break;
        case LogLevel.Info:
          str2 = $"<color={ModHooks.GlobalSettings.ConsoleSettings.InfoColor}>";
          break;
        case LogLevel.Warn:
          str2 = $"<color={ModHooks.GlobalSettings.ConsoleSettings.WarningColor}>";
          break;
        case LogLevel.Error:
          str2 = $"<color={ModHooks.GlobalSettings.ConsoleSettings.ErrorColor}>";
          break;
        default:
          str2 = str1;
          break;
      }
      str1 = str2;
    }
    foreach (string str3 in strings)
      this._messages.Add($"{str1}{str3}</color>");
    while (this._messages.Count > this._maxMessageCount)
      this._messages.RemoveAt(0);
    if (!((UnityEngine.Object) Console._textPanel != (UnityEngine.Object) null))
      return;
    Console._textPanel.GetComponent<Text>().text = string.Join(string.Empty, this._messages.ToArray());
  }

  private static IEnumerable<string> Chunks(string str, int maxChunkSize)
  {
    for (int i = 0; i < str.Length; i += maxChunkSize)
      yield return str.Substring(i, Math.Min(maxChunkSize, str.Length - i));
  }
}
