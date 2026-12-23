// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetKeyDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Sends an Event when a Key is pressed.")]
public class GetKeyDown : FsmStateAction
{
  [RequiredField]
  public KeyCode key;
  public FsmEvent sendEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;

  public override void Reset()
  {
    this.sendEvent = (FsmEvent) null;
    this.key = KeyCode.None;
    this.storeResult = (FsmBool) null;
  }

  public override void OnUpdate()
  {
    bool keyDown = Input.GetKeyDown(this.key);
    if (keyDown)
      this.Fsm.Event(this.sendEvent);
    this.storeResult.Value = keyDown;
  }
}
