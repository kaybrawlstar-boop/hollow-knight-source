// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetButtonDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Sends an Event when a Button is pressed.")]
public class GetButtonDown : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The name of the button. Set in the Unity Input Manager.")]
  public FsmString buttonName;
  [HutongGames.PlayMaker.Tooltip("Event to send if the button is pressed.")]
  public FsmEvent sendEvent;
  [HutongGames.PlayMaker.Tooltip("Set to True if the button is pressed.")]
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;

  public override void Reset()
  {
    this.buttonName = (FsmString) "Fire1";
    this.sendEvent = (FsmEvent) null;
    this.storeResult = (FsmBool) null;
  }

  public override void OnUpdate()
  {
    bool buttonDown = Input.GetButtonDown(this.buttonName.Value);
    if (buttonDown)
      this.Fsm.Event(this.sendEvent);
    this.storeResult.Value = buttonDown;
  }
}
