// Decompiled with JetBrains decompiler
// Type: HUDCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class HUDCamera : MonoBehaviour
{
  private GameCameras gc;
  private InputHandler ih;
  private bool shouldEnablePause;

  private void OnEnable()
  {
    if (!(bool) (Object) this.gc)
      this.gc = GameCameras.instance;
    if (!(bool) (Object) this.ih)
      this.ih = GameManager.instance.inputHandler;
    if (this.ih.pauseAllowed)
    {
      this.shouldEnablePause = true;
      this.ih.PreventPause();
    }
    else
      this.shouldEnablePause = false;
    this.Invoke("MoveMenuToHUDCamera", 0.5f);
  }

  private void MoveMenuToHUDCamera()
  {
    this.gc.MoveMenuToHUDCamera();
    if (!this.shouldEnablePause)
      return;
    this.ih.AllowPause();
    this.shouldEnablePause = false;
  }
}
