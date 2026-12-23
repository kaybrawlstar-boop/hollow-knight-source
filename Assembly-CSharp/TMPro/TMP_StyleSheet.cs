// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_StyleSheet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TMPro;

[Serializable]
public class TMP_StyleSheet : ScriptableObject
{
  private static TMP_StyleSheet s_Instance;
  [SerializeField]
  private List<TMP_Style> m_StyleList = new List<TMP_Style>(1);
  private Dictionary<int, TMP_Style> m_StyleDictionary = new Dictionary<int, TMP_Style>();

  public static TMP_StyleSheet instance
  {
    get
    {
      if ((UnityEngine.Object) TMP_StyleSheet.s_Instance == (UnityEngine.Object) null)
      {
        TMP_StyleSheet.s_Instance = TMP_Settings.defaultStyleSheet;
        if ((UnityEngine.Object) TMP_StyleSheet.s_Instance == (UnityEngine.Object) null)
          TMP_StyleSheet.s_Instance = UnityEngine.Resources.Load("Style Sheets/TMP Default Style Sheet") as TMP_StyleSheet;
        if ((UnityEngine.Object) TMP_StyleSheet.s_Instance == (UnityEngine.Object) null)
          return (TMP_StyleSheet) null;
        TMP_StyleSheet.s_Instance.LoadStyleDictionaryInternal();
      }
      return TMP_StyleSheet.s_Instance;
    }
  }

  public static TMP_StyleSheet LoadDefaultStyleSheet() => TMP_StyleSheet.instance;

  public static TMP_Style GetStyle(int hashCode)
  {
    return TMP_StyleSheet.instance.GetStyleInternal(hashCode);
  }

  private TMP_Style GetStyleInternal(int hashCode)
  {
    TMP_Style tmpStyle;
    return this.m_StyleDictionary.TryGetValue(hashCode, out tmpStyle) ? tmpStyle : (TMP_Style) null;
  }

  public void UpdateStyleDictionaryKey(int old_key, int new_key)
  {
    if (!this.m_StyleDictionary.ContainsKey(old_key))
      return;
    TMP_Style style = this.m_StyleDictionary[old_key];
    this.m_StyleDictionary.Add(new_key, style);
    this.m_StyleDictionary.Remove(old_key);
  }

  public static void RefreshStyles() => TMP_StyleSheet.s_Instance.LoadStyleDictionaryInternal();

  private void LoadStyleDictionaryInternal()
  {
    this.m_StyleDictionary.Clear();
    for (int index = 0; index < this.m_StyleList.Count; ++index)
    {
      this.m_StyleList[index].RefreshStyle();
      if (!this.m_StyleDictionary.ContainsKey(this.m_StyleList[index].hashCode))
        this.m_StyleDictionary.Add(this.m_StyleList[index].hashCode, this.m_StyleList[index]);
    }
  }
}
