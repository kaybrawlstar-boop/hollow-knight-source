// Decompiled with JetBrains decompiler
// Type: CameraRepositionToHero
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class CameraRepositionToHero : FsmStateAction
{
  public override void OnEnter()
  {
    if ((bool) (Object) GameManager.instance && (bool) (Object) GameManager.instance.cameraCtrl)
      GameManager.instance.cameraCtrl.PositionToHero(false);
    this.Finish();
  }
}
