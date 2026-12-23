// Decompiled with JetBrains decompiler
// Type: ActivatePerLanguage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Language;
using System;
using UnityEngine;

#nullable disable
public class ActivatePerLanguage : MonoBehaviour
{
  public GameObject target;
  public GameObject alt;
  [Space]
  public ActivatePerLanguage.LangBoolPair[] languages;
  [Space]
  public bool defaultActivation = true;

  private void Start()
  {
    LanguageCode languageCode = Language.Language.CurrentLanguage();
    foreach (ActivatePerLanguage.LangBoolPair language in this.languages)
    {
      if (language.language == languageCode)
      {
        if ((bool) (UnityEngine.Object) this.target)
          this.target.SetActive(language.activate);
        if (!(bool) (UnityEngine.Object) this.alt)
          return;
        this.alt.SetActive(!language.activate);
        return;
      }
    }
    this.target.SetActive(this.defaultActivation);
  }

  [Serializable]
  public struct LangBoolPair
  {
    public LanguageCode language;
    public bool activate;
  }
}
