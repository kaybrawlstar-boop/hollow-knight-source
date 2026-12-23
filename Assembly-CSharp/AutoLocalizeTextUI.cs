// Decompiled with JetBrains decompiler
// Type: AutoLocalizeTextUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class AutoLocalizeTextUI : MonoBehaviour
{
  [Tooltip("UI Text component to place text.")]
  public Text textField;
  [Tooltip("The page name to reference the text from.")]
  public string sheetTitle;
  [Tooltip("The key to look up.")]
  public string textKey;
  private GameManager gm;
  private FixVerticalAlign textAligner;
  private bool hasTextAligner;

  private void Awake()
  {
    this.textAligner = this.GetComponent<FixVerticalAlign>();
    if (!(bool) (UnityEngine.Object) this.textAligner)
      return;
    this.hasTextAligner = true;
  }

  private void OnEnable()
  {
    this.gm = GameManager.instance;
    if ((bool) (UnityEngine.Object) this.gm)
      this.gm.RefreshLanguageText += new GameManager.RefreshLanguage(this.RefreshTextFromLocalization);
    this.RefreshTextFromLocalization();
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this.gm != (UnityEngine.Object) null))
      return;
    this.gm.RefreshLanguageText -= new GameManager.RefreshLanguage(this.RefreshTextFromLocalization);
  }

  public void RefreshTextFromLocalization()
  {
    this.textField.text = Language.Language.Get(this.textKey, this.sheetTitle).Replace("\\n", Environment.NewLine).Replace("<br>", Environment.NewLine);
    if (!this.hasTextAligner)
      return;
    this.textAligner.AlignText();
  }
}
