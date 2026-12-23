// Decompiled with JetBrains decompiler
// Type: CameraShake
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CameraShake : MonoBehaviour
{
  private static List<CameraShake> cameraShakes;
  private PlayMakerFSM cameraShakeFSM;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private void Init() => CameraShake.cameraShakes = new List<CameraShake>();

  protected void Awake()
  {
    this.cameraShakeFSM = PlayMakerFSM.FindFsmOnGameObject(this.gameObject, nameof (CameraShake));
  }

  protected void OnEnable() => CameraShake.cameraShakes.Add(this);

  protected void OnDisable() => CameraShake.cameraShakes.Remove(this);

  public void ShakeSingle(CameraShakeCues cue)
  {
    if (!((Object) this.cameraShakeFSM != (Object) null))
      return;
    this.cameraShakeFSM.SendEvent(cue.ToString());
  }

  public static void Shake(CameraShakeCues cue)
  {
    for (int index = 0; index < CameraShake.cameraShakes.Count; ++index)
    {
      CameraShake cameraShake = CameraShake.cameraShakes[index];
      if ((Object) cameraShake != (Object) null)
        cameraShake.ShakeSingle(cue);
    }
  }
}
