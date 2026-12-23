// Decompiled with JetBrains decompiler
// Type: RequestFadeSceneIn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;

#nullable disable
public class RequestFadeSceneIn : MonoBehaviour
{
  public float waitBeforeFade;
  public CameraFadeInType fadeInSpeed;

  private IEnumerator Start()
  {
    yield return (object) new WaitForSeconds(this.waitBeforeFade);
    if (this.fadeInSpeed == CameraFadeInType.SLOW)
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN SLOWLY");
    else if (this.fadeInSpeed == CameraFadeInType.NORMAL)
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
    else if (this.fadeInSpeed == CameraFadeInType.INSTANT)
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN INSTANT");
  }
}
