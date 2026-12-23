// Decompiled with JetBrains decompiler
// Type: SetTextMeshProGameText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Language;
using TMPro;
using UnityEngine;

#nullable disable
public class SetTextMeshProGameText : MonoBehaviour
{
  private TextMeshPro textMesh;
  public string sheetName;
  public string convName;

  private void Awake() => this.textMesh = this.GetComponent<TextMeshPro>();

  private void Start() => this.UpdateText();

  public void UpdateText()
  {
    if (!(bool) (Object) this.textMesh)
      return;
    this.textMesh.text = Language.Language.Get(this.convName, this.sheetName);
    this.textMesh.text = this.textMesh.text.Replace("<br>", "\n");
  }

  private void ChangedLanguage(LanguageCode code) => this.UpdateText();
}
