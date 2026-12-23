// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IsPointerOverUiObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine.EventSystems;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[Tooltip("Checks if Pointer is over an uGui object and returns an event or bool, optionaly takes a pointer id, else use the current event")]
public class IsPointerOverUiObject : FsmStateAction
{
  [Tooltip("Optional PointerId. Leave to none to use the current event")]
  public FsmInt pointerId;
  [Tooltip("Event to send when the Pointer is over an uGui object.")]
  public FsmEvent pointerOverUI;
  [Tooltip("Event to send when the Pointer is NOT over an uGui object.")]
  public FsmEvent pointerNotOverUI;
  [UIHint(UIHint.Variable)]
  public FsmBool isPointerOverUI;
  [Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    FsmInt fsmInt = new FsmInt();
    fsmInt.UseVariable = true;
    this.pointerId = fsmInt;
    this.pointerOverUI = (FsmEvent) null;
    this.pointerNotOverUI = (FsmEvent) null;
    this.isPointerOverUI = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoCheckPointer();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoCheckPointer();

  private void DoCheckPointer()
  {
    bool flag = false;
    if (this.pointerId.IsNone)
      flag = EventSystem.current.IsPointerOverGameObject();
    else if (EventSystem.current.currentInputModule is PointerInputModule)
      flag = (EventSystem.current.currentInputModule as PointerInputModule).IsPointerOverGameObject(this.pointerId.Value);
    this.isPointerOverUI.Value = flag;
    if (flag)
      this.Fsm.Event(this.pointerOverUI);
    else
      this.Fsm.Event(this.pointerNotOverUI);
  }
}
