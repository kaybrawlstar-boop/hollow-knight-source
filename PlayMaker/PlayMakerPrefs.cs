// Decompiled with JetBrains decompiler
// Type: PlayMakerPrefs
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using UnityEngine;

#nullable disable
public class PlayMakerPrefs : ScriptableObject
{
  private static PlayMakerPrefs instance;
  private static readonly Color[] defaultColors = new Color[8]
  {
    Color.grey,
    new Color(0.545098066f, 0.670588255f, 0.9411765f),
    new Color(0.243137255f, 0.7607843f, 0.6901961f),
    new Color(0.431372553f, 0.7607843f, 0.243137255f),
    new Color(1f, 0.8745098f, 0.1882353f),
    new Color(1f, 0.5529412f, 0.1882353f),
    new Color(0.7607843f, 0.243137255f, 0.2509804f),
    new Color(0.545098066f, 0.243137255f, 0.7607843f)
  };
  private static readonly string[] defaultColorNames = new string[8]
  {
    "Default",
    "Blue",
    "Cyan",
    "Green",
    "Yellow",
    "Orange",
    "Red",
    "Purple"
  };
  [Tooltip("Output performance warnings to Unity log.\nNote, logging can cause hitches, so you should disabled this in final builds!")]
  [SerializeField]
  private bool logPerformanceWarnings = true;
  [Tooltip("Show Event Handler Components automatically added on GameObjects.\nNormally you want to hide these to keep the Inspector cleaner.")]
  [SerializeField]
  private bool showEventHandlerComponents;
  [Tooltip("Colors used by States etc.")]
  [SerializeField]
  private Color[] colors = new Color[24]
  {
    Color.grey,
    new Color(0.545098066f, 0.670588255f, 0.9411765f),
    new Color(0.243137255f, 0.7607843f, 0.6901961f),
    new Color(0.431372553f, 0.7607843f, 0.243137255f),
    new Color(1f, 0.8745098f, 0.1882353f),
    new Color(1f, 0.5529412f, 0.1882353f),
    new Color(0.7607843f, 0.243137255f, 0.2509804f),
    new Color(0.545098066f, 0.243137255f, 0.7607843f),
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey,
    Color.grey
  };
  [Tooltip("Descriptive names for each color.")]
  [SerializeField]
  private string[] colorNames = new string[24]
  {
    "Default",
    "Blue",
    "Cyan",
    "Green",
    "Yellow",
    "Orange",
    "Red",
    "Purple",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    "",
    ""
  };
  [SerializeField]
  private Color tweenFromColor = new Color(0.007843138f, 0.4117647f, 0.9843137f);
  [SerializeField]
  private Color tweenToColor = new Color(0.992156863f, 0.5882353f, 0.0156862754f);
  private static Color[] minimapColors;

  public static PlayMakerPrefs Instance
  {
    get
    {
      if ((Object) PlayMakerPrefs.instance == (Object) null)
      {
        PlayMakerPrefs.instance = Resources.Load(nameof (PlayMakerPrefs)) as PlayMakerPrefs;
        if ((Object) PlayMakerPrefs.instance == (Object) null)
          PlayMakerPrefs.instance = ScriptableObject.CreateInstance<PlayMakerPrefs>();
      }
      return PlayMakerPrefs.instance;
    }
  }

  public static bool LogPerformanceWarnings
  {
    get => PlayMakerPrefs.Instance.logPerformanceWarnings;
    set => PlayMakerPrefs.Instance.logPerformanceWarnings = value;
  }

  public static bool ShowEventHandlerComponents
  {
    get => PlayMakerPrefs.Instance.showEventHandlerComponents;
    set => PlayMakerPrefs.Instance.showEventHandlerComponents = value;
  }

  public static Color TweenFromColor
  {
    get => PlayMakerPrefs.Instance.tweenFromColor;
    set => PlayMakerPrefs.Instance.tweenFromColor = value;
  }

  public static Color TweenToColor
  {
    get => PlayMakerPrefs.Instance.tweenToColor;
    set => PlayMakerPrefs.Instance.tweenToColor = value;
  }

  public static Color[] Colors
  {
    get => PlayMakerPrefs.Instance.colors;
    set => PlayMakerPrefs.Instance.colors = value;
  }

  public static string[] ColorNames
  {
    get => PlayMakerPrefs.Instance.colorNames;
    set => PlayMakerPrefs.Instance.colorNames = value;
  }

  public void ResetDefaultColors()
  {
    this.tweenFromColor = new Color(0.9372549f, 0.345098048f, 0.007843138f);
    this.tweenToColor = new Color(0.992156863f, 0.5882353f, 0.0156862754f);
    for (int index = 0; index < PlayMakerPrefs.defaultColors.Length; ++index)
    {
      this.colors[index] = PlayMakerPrefs.defaultColors[index];
      this.colorNames[index] = PlayMakerPrefs.defaultColorNames[index];
    }
  }

  public static Color[] MinimapColors
  {
    get
    {
      if (PlayMakerPrefs.minimapColors == null)
        PlayMakerPrefs.UpdateMinimapColors();
      return PlayMakerPrefs.minimapColors;
    }
  }

  public static void SaveChanges() => PlayMakerPrefs.UpdateMinimapColors();

  private static void UpdateMinimapColors()
  {
    PlayMakerPrefs.minimapColors = new Color[PlayMakerPrefs.Colors.Length];
    for (int index = 0; index < PlayMakerPrefs.Colors.Length; ++index)
    {
      Color color = PlayMakerPrefs.Colors[index];
      PlayMakerPrefs.minimapColors[index] = new Color(color.r, color.g, color.b, 0.5f);
    }
  }
}
