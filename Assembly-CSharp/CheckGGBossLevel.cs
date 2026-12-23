// Decompiled with JetBrains decompiler
// Type: CheckGGBossLevel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class CheckGGBossLevel : FsmStateAction
{
  public FsmEvent notGG;
  public FsmEvent level1;
  public FsmEvent level2;
  public FsmEvent level3;

  public override void Reset()
  {
    this.notGG = (FsmEvent) null;
    this.level1 = (FsmEvent) null;
    this.level2 = (FsmEvent) null;
    this.level3 = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) BossSceneController.Instance)
    {
      switch (BossSceneController.Instance.BossLevel)
      {
        case 0:
          this.Fsm.Event(this.level1);
          break;
        case 1:
          this.Fsm.Event(this.level2);
          break;
        case 2:
          this.Fsm.Event(this.level3);
          break;
      }
    }
    else
      this.Fsm.Event(this.notGG);
    this.Finish();
  }
}
