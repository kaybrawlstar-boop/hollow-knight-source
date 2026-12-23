// Decompiled with JetBrains decompiler
// Type: InControl.HollowKnightInputModule
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

#nullable disable
namespace InControl;

[AddComponentMenu("Event/Hollow Knight Input Module")]
public class HollowKnightInputModule : StandaloneInputModule
{
  [Range(0.1f, 0.9f)]
  public float analogMoveThreshold = 0.5f;
  public float moveRepeatFirstDuration = 0.8f;
  public float moveRepeatDelayDuration = 0.1f;
  [FormerlySerializedAs("allowMobileDevice")]
  public bool forceModuleActive;
  public bool allowMouseInput = true;
  public bool focusOnMouseHover;
  private InputDevice inputDevice;
  private Vector3 thisMousePosition;
  private Vector3 lastMousePosition;
  private Vector2 thisVectorState;
  private Vector2 lastVectorState;
  private float nextMoveRepeatTime;
  private float lastVectorPressedTime;
  private TwoAxisInputControl direction;

  public PlayerAction SubmitAction { get; set; }

  public PlayerAction CancelAction { get; set; }

  public PlayerAction JumpAction { get; set; }

  public PlayerAction CastAction { get; set; }

  public PlayerAction AttackAction { get; set; }

  public PlayerTwoAxisAction MoveAction { get; set; }

  protected HollowKnightInputModule()
  {
    this.direction = new TwoAxisInputControl();
    this.direction.StateThreshold = this.analogMoveThreshold;
  }

  public override void UpdateModule()
  {
    this.lastMousePosition = this.thisMousePosition;
    this.thisMousePosition = Input.mousePosition;
  }

  public override bool IsModuleSupported() => this.forceModuleActive || Input.mousePresent;

  public override bool ShouldActivateModule()
  {
    if (!this.enabled || !this.gameObject.activeInHierarchy)
      return false;
    this.UpdateInputState();
    bool flag = false | this.SubmitAction.WasPressed | this.CancelAction.WasPressed | this.JumpAction.WasPressed | this.CastAction.WasPressed | this.AttackAction.WasPressed | this.VectorWasPressed;
    if (this.allowMouseInput)
      flag = flag | this.MouseHasMoved | this.MouseButtonIsPressed;
    if (Input.touchCount > 0)
      flag = true;
    return flag;
  }

  public override void ActivateModule()
  {
    base.ActivateModule();
    this.thisMousePosition = Input.mousePosition;
    this.lastMousePosition = Input.mousePosition;
    GameObject selectedGameObject = this.eventSystem.currentSelectedGameObject;
    if ((Object) selectedGameObject == (Object) null)
      selectedGameObject = this.eventSystem.firstSelectedGameObject;
    this.eventSystem.SetSelectedGameObject(selectedGameObject, this.GetBaseEventData());
  }

  public override void Process()
  {
    bool selectedObject = this.SendUpdateEventToSelectedObject();
    if (this.eventSystem.sendNavigationEvents)
    {
      if (!selectedObject)
        selectedObject = this.SendVectorEventToSelectedObject();
      if (!selectedObject)
        this.SendButtonEventToSelectedObject();
    }
    if (!this.allowMouseInput)
      return;
    this.ProcessMouseEvent();
  }

  private bool SendButtonEventToSelectedObject()
  {
    if ((Object) this.eventSystem.currentSelectedGameObject == (Object) null || UIManager.instance.IsFadingMenu)
      return false;
    BaseEventData baseEventData = this.GetBaseEventData();
    switch (Platform.Current.GetMenuAction(this.SubmitAction.WasPressed, this.CancelAction.WasPressed, this.JumpAction.WasPressed, this.AttackAction.WasPressed, this.CastAction.WasPressed))
    {
      case Platform.MenuActions.Submit:
        ExecuteEvents.Execute<ISubmitHandler>(this.eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.submitHandler);
        break;
      case Platform.MenuActions.Cancel:
        PlayerAction playerAction = this.AttackAction.WasPressed ? this.AttackAction : this.CastAction;
        if ((!playerAction.WasPressed ? 1 : (playerAction.FindBinding((BindingSource) new MouseBindingSource(Mouse.LeftButton)) == (BindingSource) null ? 1 : 0)) != 0)
        {
          ExecuteEvents.Execute<ICancelHandler>(this.eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.cancelHandler);
          break;
        }
        break;
    }
    return baseEventData.used;
  }

  private bool SendVectorEventToSelectedObject()
  {
    if (!this.VectorWasPressed)
      return false;
    AxisEventData axisEventData = this.GetAxisEventData(this.thisVectorState.x, this.thisVectorState.y, 0.5f);
    if (axisEventData.moveDir != MoveDirection.None)
    {
      if ((Object) this.eventSystem.currentSelectedGameObject == (Object) null)
        this.eventSystem.SetSelectedGameObject(this.eventSystem.firstSelectedGameObject, this.GetBaseEventData());
      else
        ExecuteEvents.Execute<IMoveHandler>(this.eventSystem.currentSelectedGameObject, (BaseEventData) axisEventData, ExecuteEvents.moveHandler);
      this.SetVectorRepeatTimer();
    }
    return axisEventData.used;
  }

  protected override void ProcessMove(PointerEventData pointerEvent)
  {
    GameObject pointerEnter = pointerEvent.pointerEnter;
    base.ProcessMove(pointerEvent);
    if (!this.focusOnMouseHover || !((Object) pointerEnter != (Object) pointerEvent.pointerEnter))
      return;
    this.eventSystem.SetSelectedGameObject(ExecuteEvents.GetEventHandler<ISelectHandler>(pointerEvent.pointerEnter), (BaseEventData) pointerEvent);
  }

  private void Update() => this.direction.Filter(this.Device.Direction, Time.deltaTime);

  private void UpdateInputState()
  {
    this.lastVectorState = this.thisVectorState;
    this.thisVectorState = Vector2.zero;
    TwoAxisInputControl axisInputControl = (TwoAxisInputControl) this.MoveAction ?? this.direction;
    if (Utility.AbsoluteIsOverThreshold(axisInputControl.X, this.analogMoveThreshold))
      this.thisVectorState.x = Mathf.Sign(axisInputControl.X);
    if (Utility.AbsoluteIsOverThreshold(axisInputControl.Y, this.analogMoveThreshold))
      this.thisVectorState.y = Mathf.Sign(axisInputControl.Y);
    if (this.VectorIsReleased)
      this.nextMoveRepeatTime = 0.0f;
    if (!this.VectorIsPressed)
      return;
    if (this.lastVectorState == Vector2.zero)
      this.nextMoveRepeatTime = (double) Time.realtimeSinceStartup <= (double) this.lastVectorPressedTime + 0.10000000149011612 ? Time.realtimeSinceStartup + this.moveRepeatDelayDuration : Time.realtimeSinceStartup + this.moveRepeatFirstDuration;
    this.lastVectorPressedTime = Time.realtimeSinceStartup;
  }

  public InputDevice Device
  {
    set => this.inputDevice = value;
    get => this.inputDevice ?? InputManager.ActiveDevice;
  }

  private void SetVectorRepeatTimer()
  {
    this.nextMoveRepeatTime = Mathf.Max(this.nextMoveRepeatTime, Time.realtimeSinceStartup + this.moveRepeatDelayDuration);
  }

  private bool VectorIsPressed => this.thisVectorState != Vector2.zero;

  private bool VectorIsReleased => this.thisVectorState == Vector2.zero;

  private bool VectorHasChanged => this.thisVectorState != this.lastVectorState;

  private bool VectorWasPressed
  {
    get
    {
      if (this.VectorIsPressed && (double) Time.realtimeSinceStartup > (double) this.nextMoveRepeatTime)
        return true;
      return this.VectorIsPressed && this.lastVectorState == Vector2.zero;
    }
  }

  private bool MouseHasMoved
  {
    get => (double) (this.thisMousePosition - this.lastMousePosition).sqrMagnitude > 0.0;
  }

  private bool MouseButtonIsPressed => Input.GetMouseButtonDown(0);
}
