// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GameObjectTagSwitch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[HutongGames.PlayMaker.Tooltip("Sends an Event based on a Game Object's Tag.")]
public class GameObjectTagSwitch : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The GameObject to test.")]
  public FsmGameObject gameObject;
  [CompoundArray("Tag Switches", "Compare Tag", "Send Event")]
  [UIHint(UIHint.Tag)]
  public FsmString[] compareTo;
  public FsmEvent[] sendEvent;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.compareTo = new FsmString[1];
    this.sendEvent = new FsmEvent[1];
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoTagSwitch();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoTagSwitch();

  private void DoTagSwitch()
  {
    GameObject gameObject = this.gameObject.Value;
    if ((Object) gameObject == (Object) null)
      return;
    for (int index = 0; index < this.compareTo.Length; ++index)
    {
      if (gameObject.tag == this.compareTo[index].Value)
      {
        this.Fsm.Event(this.sendEvent[index]);
        break;
      }
    }
  }
}
