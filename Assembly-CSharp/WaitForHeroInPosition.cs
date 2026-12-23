// Decompiled with JetBrains decompiler
// Type: WaitForHeroInPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class WaitForHeroInPosition : FsmStateAction
{
  [RequiredField]
  public FsmEvent sendEvent;
  public FsmBool skipIfAlreadyPositioned;

  public override void Reset()
  {
    this.sendEvent = (FsmEvent) null;
    this.skipIfAlreadyPositioned = new FsmBool((FsmBool) false);
  }

  public override void OnEnter()
  {
    if ((bool) (Object) HeroController.instance && !HeroController.instance.isHeroInPosition)
    {
      HeroController.HeroInPosition temp = (HeroController.HeroInPosition) null;
      temp = (HeroController.HeroInPosition) (_param1 =>
      {
        this.Fsm.Event(this.sendEvent);
        HeroController.instance.heroInPosition -= temp;
        this.Finish();
      });
      HeroController.instance.heroInPosition += temp;
    }
    else
      this.Finish();
  }
}
