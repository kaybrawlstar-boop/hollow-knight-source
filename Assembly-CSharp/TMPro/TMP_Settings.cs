// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_Settings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TMPro;

[ExecuteInEditMode]
[Serializable]
public class TMP_Settings : ScriptableObject
{
  private static TMP_Settings s_Instance;
  [SerializeField]
  private bool m_enableWordWrapping;
  [SerializeField]
  private bool m_enableKerning;
  [SerializeField]
  private bool m_enableExtraPadding;
  [SerializeField]
  private bool m_enableTintAllSprites;
  [SerializeField]
  private bool m_enableParseEscapeCharacters;
  [SerializeField]
  private int m_missingGlyphCharacter;
  [SerializeField]
  private bool m_warningsDisabled;
  [SerializeField]
  private TMP_FontAsset m_defaultFontAsset;
  [SerializeField]
  private string m_defaultFontAssetPath;
  [SerializeField]
  private float m_defaultFontSize;
  [SerializeField]
  private float m_defaultTextContainerWidth;
  [SerializeField]
  private float m_defaultTextContainerHeight;
  [SerializeField]
  private List<TMP_FontAsset> m_fallbackFontAssets;
  [SerializeField]
  private bool m_matchMaterialPreset;
  [SerializeField]
  private TMP_SpriteAsset m_defaultSpriteAsset;
  [SerializeField]
  private string m_defaultSpriteAssetPath;
  [SerializeField]
  private TMP_StyleSheet m_defaultStyleSheet;
  [SerializeField]
  private TextAsset m_leadingCharacters;
  [SerializeField]
  private TextAsset m_followingCharacters;
  [SerializeField]
  private TMP_Settings.LineBreakingTable m_linebreakingRules;

  public static bool enableWordWrapping => TMP_Settings.instance.m_enableWordWrapping;

  public static bool enableKerning => TMP_Settings.instance.m_enableKerning;

  public static bool enableExtraPadding => TMP_Settings.instance.m_enableExtraPadding;

  public static bool enableTintAllSprites => TMP_Settings.instance.m_enableTintAllSprites;

  public static bool enableParseEscapeCharacters
  {
    get => TMP_Settings.instance.m_enableParseEscapeCharacters;
  }

  public static int missingGlyphCharacter => TMP_Settings.instance.m_missingGlyphCharacter;

  public static bool warningsDisabled => TMP_Settings.instance.m_warningsDisabled;

  public static TMP_FontAsset defaultFontAsset => TMP_Settings.instance.m_defaultFontAsset;

  public static string defaultFontAssetPath => TMP_Settings.instance.m_defaultFontAssetPath;

  public static float defaultFontSize => TMP_Settings.instance.m_defaultFontSize;

  public static float defaultTextContainerWidth
  {
    get => TMP_Settings.instance.m_defaultTextContainerWidth;
  }

  public static float defaultTextContainerHeight
  {
    get => TMP_Settings.instance.m_defaultTextContainerHeight;
  }

  public static List<TMP_FontAsset> fallbackFontAssets
  {
    get => TMP_Settings.instance.m_fallbackFontAssets;
  }

  public static bool matchMaterialPreset => TMP_Settings.instance.m_matchMaterialPreset;

  public static TMP_SpriteAsset defaultSpriteAsset => TMP_Settings.instance.m_defaultSpriteAsset;

  public static string defaultSpriteAssetPath => TMP_Settings.instance.m_defaultSpriteAssetPath;

  public static TMP_StyleSheet defaultStyleSheet => TMP_Settings.instance.m_defaultStyleSheet;

  public static TextAsset leadingCharacters => TMP_Settings.instance.m_leadingCharacters;

  public static TextAsset followingCharacters => TMP_Settings.instance.m_followingCharacters;

  public static TMP_Settings.LineBreakingTable linebreakingRules
  {
    get
    {
      if (TMP_Settings.instance.m_linebreakingRules == null)
        TMP_Settings.LoadLinebreakingRules();
      return TMP_Settings.instance.m_linebreakingRules;
    }
  }

  public static TMP_Settings instance
  {
    get
    {
      if ((UnityEngine.Object) TMP_Settings.s_Instance == (UnityEngine.Object) null)
        TMP_Settings.s_Instance = UnityEngine.Resources.Load("TMP Settings") as TMP_Settings;
      return TMP_Settings.s_Instance;
    }
  }

  public static TMP_Settings LoadDefaultSettings()
  {
    if ((UnityEngine.Object) TMP_Settings.s_Instance == (UnityEngine.Object) null)
    {
      TMP_Settings tmpSettings = UnityEngine.Resources.Load("TMP Settings") as TMP_Settings;
      if ((UnityEngine.Object) tmpSettings != (UnityEngine.Object) null)
        TMP_Settings.s_Instance = tmpSettings;
    }
    return TMP_Settings.s_Instance;
  }

  public static TMP_Settings GetSettings()
  {
    return (UnityEngine.Object) TMP_Settings.instance == (UnityEngine.Object) null ? (TMP_Settings) null : TMP_Settings.instance;
  }

  public static TMP_FontAsset GetFontAsset()
  {
    return (UnityEngine.Object) TMP_Settings.instance == (UnityEngine.Object) null ? (TMP_FontAsset) null : TMP_Settings.instance.m_defaultFontAsset;
  }

  public static TMP_SpriteAsset GetSpriteAsset()
  {
    return (UnityEngine.Object) TMP_Settings.instance == (UnityEngine.Object) null ? (TMP_SpriteAsset) null : TMP_Settings.instance.m_defaultSpriteAsset;
  }

  public static TMP_StyleSheet GetStyleSheet()
  {
    return (UnityEngine.Object) TMP_Settings.instance == (UnityEngine.Object) null ? (TMP_StyleSheet) null : TMP_Settings.instance.m_defaultStyleSheet;
  }

  public static void LoadLinebreakingRules()
  {
    if ((UnityEngine.Object) TMP_Settings.instance == (UnityEngine.Object) null)
      return;
    if (TMP_Settings.s_Instance.m_linebreakingRules == null)
      TMP_Settings.s_Instance.m_linebreakingRules = new TMP_Settings.LineBreakingTable();
    TMP_Settings.s_Instance.m_linebreakingRules.leadingCharacters = TMP_Settings.GetCharacters(TMP_Settings.s_Instance.m_leadingCharacters);
    TMP_Settings.s_Instance.m_linebreakingRules.followingCharacters = TMP_Settings.GetCharacters(TMP_Settings.s_Instance.m_followingCharacters);
  }

  private static Dictionary<int, char> GetCharacters(TextAsset file)
  {
    Dictionary<int, char> characters = new Dictionary<int, char>();
    foreach (char key in file.text)
    {
      if (!characters.ContainsKey((int) key))
        characters.Add((int) key, key);
    }
    return characters;
  }

  public class LineBreakingTable
  {
    public Dictionary<int, char> leadingCharacters;
    public Dictionary<int, char> followingCharacters;
  }
}
