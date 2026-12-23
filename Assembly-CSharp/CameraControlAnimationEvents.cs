// Decompiled with JetBrains decompiler
// Type: CameraControlAnimationEvents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CameraControlAnimationEvents : MonoBehaviour
{
  public void BigShake() => this.SendCameraEvent(nameof (BigShake));

  public void SmallShake() => this.SendCameraEvent(nameof (SmallShake));

  public void AverageShake() => this.SendCameraEvent(nameof (AverageShake));

  public void EnemyKillShake() => this.SendCameraEvent(nameof (EnemyKillShake));

  public void SmallRumble() => this.SetCameraBool("RumblingSmall", true);

  public void MedRumble() => this.SetCameraBool("RumblingMed", true);

  public void BigRumble() => this.SetCameraBool("RumblingBig", true);

  public void StopRumble()
  {
    this.SetCameraBool("RumblingSmall", false);
    this.SetCameraBool("RumblingMed", false);
    this.SetCameraBool("RumblingBig", false);
  }

  private void SendCameraEvent(string eventName)
  {
    if (!this.enabled)
      return;
    GameCameras.instance.cameraShakeFSM.SendEvent(eventName);
  }

  private void SetCameraBool(string boolName, bool value)
  {
    if (!this.enabled)
      return;
    GameCameras.instance.cameraShakeFSM.FsmVariables.FindFsmBool(boolName).Value = value;
  }
}
