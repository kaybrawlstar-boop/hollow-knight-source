// Decompiled with JetBrains decompiler
// Type: SpawnStagMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SpawnStagMenu : MonoBehaviour
{
  private PlayMakerFSM fsm;

  private void Start()
  {
    if ((bool) (Object) HeroController.instance)
    {
      HeroController.HeroInPosition temp = (HeroController.HeroInPosition) null;
      temp = (HeroController.HeroInPosition) (_param1 =>
      {
        this.SendEvent();
        HeroController.instance.heroInPosition -= temp;
      });
      HeroController.instance.heroInPosition += temp;
    }
    else
      this.SendEvent();
  }

  private void SendEvent()
  {
    if ((bool) (Object) GameCameras.instance)
      this.fsm = GameCameras.instance.openStagFSM;
    if (!(bool) (Object) this.fsm)
      return;
    this.fsm.SendEvent("SPAWN");
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.fsm)
      return;
    this.fsm.SendEvent("DESPAWN");
  }
}
