// Decompiled with JetBrains decompiler
// Type: UpdateTextWithSliderValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class UpdateTextWithSliderValue : MonoBehaviour
{
  public Slider slider;
  private Text textUI;
  public float value;

  private void Start()
  {
    this.textUI = this.GetComponent<Text>();
    this.textUI.text = this.slider.value.ToString();
  }

  public void UpdateValue() => this.textUI.text = this.slider.value.ToString();
}
