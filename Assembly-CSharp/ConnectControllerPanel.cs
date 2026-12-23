// Decompiled with JetBrains decompiler
// Type: ConnectControllerPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
public class ConnectControllerPanel : MonoBehaviour
{
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private float fadeRate;

  protected void Start()
  {
    if (!Platform.Current.WillEverPauseOnControllerDisconnected)
      this.enabled = false;
    else
      this.UpdateContent();
  }

  protected void Update() => this.UpdateContent();

  private void UpdateContent()
  {
    InputDevice activeDevice = InputManager.ActiveDevice;
    GameManager instance = GameManager.instance;
    float target = !Platform.Current.IsPausingOnControllerDisconnected ? 0.0f : 1f;
    if ((double) this.canvasGroup.alpha == (double) target)
      return;
    this.canvasGroup.alpha = Mathf.MoveTowards(this.canvasGroup.alpha, target, this.fadeRate * Time.unscaledDeltaTime);
  }
}
