// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SwitchOnPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
[HutongGames.PlayMaker.Tooltip("Change behaviour based on platform.")]
public class SwitchOnPlatform : FsmStateAction
{
  public FsmEvent Standalone;
  public FsmEvent Switch;
  public FsmEvent PS4;
  public FsmEvent XB1;
  public FsmEvent Other;

  public override void Reset()
  {
    this.Standalone = (FsmEvent) null;
    this.Switch = (FsmEvent) null;
    this.PS4 = (FsmEvent) null;
    this.XB1 = (FsmEvent) null;
    this.Other = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    switch (Application.platform)
    {
      case RuntimePlatform.OSXPlayer:
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.LinuxPlayer:
        this.Fsm.Event(this.Standalone);
        break;
      case RuntimePlatform.PS4:
        this.Fsm.Event(this.PS4);
        break;
      case RuntimePlatform.XboxOne:
        this.Fsm.Event(this.XB1);
        break;
      case RuntimePlatform.Switch:
        this.Fsm.Event(this.Switch);
        break;
      default:
        this.Fsm.Event(this.Other);
        break;
    }
    this.Finish();
  }
}
