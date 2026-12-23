// Decompiled with JetBrains decompiler
// Type: DisplayCurrentLanguage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class DisplayCurrentLanguage : MonoBehaviour
{
  public Text textObject;
  public string replaceText = "({0})";

  private void Awake()
  {
    if ((bool) (Object) this.textObject)
      return;
    this.textObject = this.GetComponent<Text>();
  }

  private void OnEnable()
  {
    if (!(bool) (Object) this.textObject)
      return;
    this.textObject.text = string.Format(this.replaceText, (object) Language.Language.Get("LANG_" + Language.Language.CurrentLanguage().ToString(), "MainMenu"));
  }
}
