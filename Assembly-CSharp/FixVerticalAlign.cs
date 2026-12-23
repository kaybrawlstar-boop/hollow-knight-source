// Decompiled with JetBrains decompiler
// Type: FixVerticalAlign
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
[ExecuteInEditMode]
[RequireComponent(typeof (Text))]
public class FixVerticalAlign : MonoBehaviour
{
  private Text text;
  public FixVerticalAlign.LabelFixType labelFixType;

  private void OnEnable()
  {
    if (this.labelFixType == FixVerticalAlign.LabelFixType.Normal)
    {
      this.AlignText();
    }
    else
    {
      if (this.labelFixType != FixVerticalAlign.LabelFixType.KeyMap)
        return;
      this.AlignTextKeymap();
    }
  }

  private void Start()
  {
    if (this.labelFixType == FixVerticalAlign.LabelFixType.Normal)
    {
      this.AlignText();
    }
    else
    {
      if (this.labelFixType != FixVerticalAlign.LabelFixType.KeyMap)
        return;
      this.AlignTextKeymap();
    }
  }

  public void AlignText()
  {
    this.text = this.GetComponent<Text>();
    if (string.IsNullOrEmpty(this.text.text))
      return;
    if (this.text.text[this.text.text.Length - 1] != '\n')
      this.text.text += "\n";
    this.text.lineSpacing = -0.33f;
  }

  public void AlignTextKeymap()
  {
    this.text = this.GetComponent<Text>();
    if (string.IsNullOrEmpty(this.text.text))
      return;
    if (this.text.text[this.text.text.Length - 1] != '\n')
      this.text.text += "\n";
    this.text.lineSpacing = -0.05f;
  }

  public enum LabelFixType
  {
    Normal,
    KeyMap,
  }
}
