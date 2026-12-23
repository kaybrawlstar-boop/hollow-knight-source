// Decompiled with JetBrains decompiler
// Type: OverscanSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class OverscanSetting : MonoBehaviour
{
  private GameSettings gs;
  public Slider slider;
  public MenuButton doneButton;
  public MenuButton backButton;
  public Text textUI;
  public float value;

  private void Start()
  {
    this.gs = GameManager.instance.gameSettings;
    this.textUI.text = this.slider.value.ToString();
  }

  public void UpdateValue() => this.textUI.text = this.slider.value.ToString();

  public void UpdateTextValue(float value) => this.textUI.text = value.ToString();

  public void SetOverscan(float value) => GameCameras.instance.SetOverscan(value * 0.01f);

  public void RefreshValueFromSettings()
  {
    if (this.gs == null)
      this.gs = GameManager.instance.gameSettings;
    this.slider.value = this.gs.overScanAdjustment * 100f;
  }

  public void DoneMode()
  {
    this.doneButton.gameObject.SetActive(true);
    this.backButton.gameObject.SetActive(false);
    this.slider.navigation = new Navigation()
    {
      mode = Navigation.Mode.Explicit,
      selectOnDown = (Selectable) this.doneButton,
      selectOnUp = (Selectable) this.doneButton
    };
  }

  public void NormalMode()
  {
    this.doneButton.gameObject.SetActive(false);
    this.backButton.gameObject.SetActive(true);
    this.slider.navigation = new Navigation()
    {
      mode = Navigation.Mode.Explicit,
      selectOnDown = (Selectable) this.backButton,
      selectOnUp = (Selectable) this.backButton
    };
  }
}
