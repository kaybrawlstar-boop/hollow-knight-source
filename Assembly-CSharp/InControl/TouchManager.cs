// Decompiled with JetBrains decompiler
// Type: InControl.TouchManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

#nullable disable
namespace InControl;

[ExecuteInEditMode]
public class TouchManager : SingletonMonoBehavior<TouchManager>
{
  [Space(10f)]
  public Camera touchCamera;
  public TouchManager.GizmoShowOption controlsShowGizmos = TouchManager.GizmoShowOption.Always;
  [HideInInspector]
  public bool enableControlsOnTouch;
  [SerializeField]
  [HideInInspector]
  private bool _controlsEnabled = true;
  [HideInInspector]
  public int controlsLayer = 5;
  private InputDevice device;
  private Vector3 viewSize;
  private Vector2 screenSize;
  private Vector2 halfScreenSize;
  private float percentToWorld;
  private float halfPercentToWorld;
  private float pixelToWorld;
  private float halfPixelToWorld;
  private TouchControl[] touchControls;
  private TouchPool cachedTouches;
  private List<Touch> activeTouches;
  private ReadOnlyCollection<Touch> readOnlyActiveTouches;
  private bool isReady;
  private readonly Touch[] mouseTouches = new Touch[3];

  public static event Action OnSetup;

  protected TouchManager()
  {
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) this.GetComponent<InControlManager>() == (UnityEngine.Object) null)
    {
      Logger.LogError("Touch Manager component can only be added to the InControl Manager object.");
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this);
    }
    else
    {
      if (this.EnforceSingleton)
        return;
      this.touchControls = this.GetComponentsInChildren<TouchControl>(true);
      if (!Application.isPlaying)
        return;
      InputManager.OnSetup += new Action(this.Setup);
      InputManager.OnUpdateDevices += new Action<ulong, float>(this.UpdateDevice);
      InputManager.OnCommitDevices += new Action<ulong, float>(this.CommitDevice);
    }
  }

  private void OnDisable()
  {
    if (Application.isPlaying)
    {
      InputManager.OnSetup -= new Action(this.Setup);
      InputManager.OnUpdateDevices -= new Action<ulong, float>(this.UpdateDevice);
      InputManager.OnCommitDevices -= new Action<ulong, float>(this.CommitDevice);
    }
    this.Reset();
  }

  private void Setup()
  {
    this.UpdateScreenSize(this.GetCurrentScreenSize());
    this.CreateDevice();
    this.CreateTouches();
    if (TouchManager.OnSetup == null)
      return;
    TouchManager.OnSetup();
    TouchManager.OnSetup = (Action) null;
  }

  private void Reset()
  {
    this.device = (InputDevice) null;
    for (int index = 0; index < 3; ++index)
      this.mouseTouches[index] = (Touch) null;
    this.cachedTouches = (TouchPool) null;
    this.activeTouches = (List<Touch>) null;
    this.readOnlyActiveTouches = (ReadOnlyCollection<Touch>) null;
    this.touchControls = (TouchControl[]) null;
    TouchManager.OnSetup = (Action) null;
  }

  private IEnumerator UpdateScreenSizeAtEndOfFrame()
  {
    yield return (object) new WaitForEndOfFrame();
    this.UpdateScreenSize(this.GetCurrentScreenSize());
    yield return (object) null;
  }

  private void Update()
  {
    Vector2 currentScreenSize = this.GetCurrentScreenSize();
    if (!this.isReady)
    {
      this.StartCoroutine((IEnumerator) this.UpdateScreenSizeAtEndOfFrame());
      this.UpdateScreenSize(currentScreenSize);
      this.isReady = true;
    }
    else
    {
      if (this.screenSize != currentScreenSize)
        this.UpdateScreenSize(currentScreenSize);
      if (TouchManager.OnSetup == null)
        return;
      TouchManager.OnSetup();
      TouchManager.OnSetup = (Action) null;
    }
  }

  private void CreateDevice()
  {
    this.device = (InputDevice) new TouchInputDevice();
    this.device.AddControl(InputControlType.LeftStickLeft, "LeftStickLeft");
    this.device.AddControl(InputControlType.LeftStickRight, "LeftStickRight");
    this.device.AddControl(InputControlType.LeftStickUp, "LeftStickUp");
    this.device.AddControl(InputControlType.LeftStickDown, "LeftStickDown");
    this.device.AddControl(InputControlType.RightStickLeft, "RightStickLeft");
    this.device.AddControl(InputControlType.RightStickRight, "RightStickRight");
    this.device.AddControl(InputControlType.RightStickUp, "RightStickUp");
    this.device.AddControl(InputControlType.RightStickDown, "RightStickDown");
    this.device.AddControl(InputControlType.DPadUp, "DPadUp");
    this.device.AddControl(InputControlType.DPadDown, "DPadDown");
    this.device.AddControl(InputControlType.DPadLeft, "DPadLeft");
    this.device.AddControl(InputControlType.DPadRight, "DPadRight");
    this.device.AddControl(InputControlType.LeftTrigger, "LeftTrigger");
    this.device.AddControl(InputControlType.RightTrigger, "RightTrigger");
    this.device.AddControl(InputControlType.LeftBumper, "LeftBumper");
    this.device.AddControl(InputControlType.RightBumper, "RightBumper");
    for (InputControlType controlType = InputControlType.Action1; controlType <= InputControlType.Action12; ++controlType)
      this.device.AddControl(controlType, controlType.ToString());
    this.device.AddControl(InputControlType.Menu, "Menu");
    for (InputControlType controlType = InputControlType.Button0; controlType <= InputControlType.Button19; ++controlType)
      this.device.AddControl(controlType, controlType.ToString());
    InputManager.AttachDevice(this.device);
  }

  private void UpdateDevice(ulong updateTick, float deltaTime)
  {
    this.UpdateTouches(updateTick, deltaTime);
    this.SubmitControlStates(updateTick, deltaTime);
  }

  private void CommitDevice(ulong updateTick, float deltaTime)
  {
    this.CommitControlStates(updateTick, deltaTime);
  }

  private void SubmitControlStates(ulong updateTick, float deltaTime)
  {
    int length = this.touchControls.Length;
    for (int index = 0; index < length; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
        touchControl.SubmitControlState(updateTick, deltaTime);
    }
  }

  private void CommitControlStates(ulong updateTick, float deltaTime)
  {
    int length = this.touchControls.Length;
    for (int index = 0; index < length; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
        touchControl.CommitControlState(updateTick, deltaTime);
    }
  }

  private void UpdateScreenSize(Vector2 currentScreenSize)
  {
    this.touchCamera.rect = new Rect(0.0f, 0.0f, 0.99f, 1f);
    this.touchCamera.rect = new Rect(0.0f, 0.0f, 1f, 1f);
    this.screenSize = currentScreenSize;
    this.halfScreenSize = this.screenSize / 2f;
    this.viewSize = this.ConvertViewToWorldPoint(Vector2.one) * 0.02f;
    this.percentToWorld = Mathf.Min(this.viewSize.x, this.viewSize.y);
    this.halfPercentToWorld = this.percentToWorld / 2f;
    if ((UnityEngine.Object) this.touchCamera != (UnityEngine.Object) null)
    {
      this.halfPixelToWorld = this.touchCamera.orthographicSize / this.screenSize.y;
      this.pixelToWorld = this.halfPixelToWorld * 2f;
    }
    if (this.touchControls == null)
      return;
    int length = this.touchControls.Length;
    for (int index = 0; index < length; ++index)
      this.touchControls[index].ConfigureControl();
  }

  private void CreateTouches()
  {
    this.cachedTouches = new TouchPool();
    for (int index = 0; index < 3; ++index)
    {
      this.mouseTouches[index] = new Touch();
      this.mouseTouches[index].fingerId = -2;
    }
    this.activeTouches = new List<Touch>(32 /*0x20*/);
    this.readOnlyActiveTouches = new ReadOnlyCollection<Touch>((IList<Touch>) this.activeTouches);
  }

  private void UpdateTouches(ulong updateTick, float deltaTime)
  {
    this.activeTouches.Clear();
    this.cachedTouches.FreeEndedTouches();
    for (int button = 0; button < 3; ++button)
    {
      if (this.mouseTouches[button].SetWithMouseData(button, updateTick, deltaTime))
        this.activeTouches.Add(this.mouseTouches[button]);
    }
    for (int index = 0; index < Input.touchCount; ++index)
    {
      UnityEngine.Touch touch = Input.GetTouch(index);
      Touch orCreateTouch = this.cachedTouches.FindOrCreateTouch(touch.fingerId);
      orCreateTouch.SetWithTouchData(touch, updateTick, deltaTime);
      this.activeTouches.Add(orCreateTouch);
    }
    int count = this.cachedTouches.Touches.Count;
    for (int index = 0; index < count; ++index)
    {
      Touch touch = this.cachedTouches.Touches[index];
      if (touch.phase != TouchPhase.Ended && (long) touch.updateTick != (long) updateTick)
      {
        touch.phase = TouchPhase.Ended;
        this.activeTouches.Add(touch);
      }
    }
    this.InvokeTouchEvents();
  }

  private void SendTouchBegan(Touch touch)
  {
    int length = this.touchControls.Length;
    for (int index = 0; index < length; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
        touchControl.TouchBegan(touch);
    }
  }

  private void SendTouchMoved(Touch touch)
  {
    int length = this.touchControls.Length;
    for (int index = 0; index < length; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
        touchControl.TouchMoved(touch);
    }
  }

  private void SendTouchEnded(Touch touch)
  {
    int length = this.touchControls.Length;
    for (int index = 0; index < length; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
        touchControl.TouchEnded(touch);
    }
  }

  private void InvokeTouchEvents()
  {
    int count = this.activeTouches.Count;
    if (this.enableControlsOnTouch && count > 0 && !this.controlsEnabled)
    {
      TouchManager.Device.RequestActivation();
      this.controlsEnabled = true;
    }
    for (int index = 0; index < count; ++index)
    {
      Touch activeTouch = this.activeTouches[index];
      switch (activeTouch.phase)
      {
        case TouchPhase.Began:
          this.SendTouchBegan(activeTouch);
          continue;
        case TouchPhase.Moved:
          this.SendTouchMoved(activeTouch);
          continue;
        case TouchPhase.Stationary:
          continue;
        case TouchPhase.Ended:
          this.SendTouchEnded(activeTouch);
          continue;
        case TouchPhase.Canceled:
          this.SendTouchEnded(activeTouch);
          continue;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  private bool TouchCameraIsValid()
  {
    if ((UnityEngine.Object) this.touchCamera == (UnityEngine.Object) null || Utility.IsZero(this.touchCamera.orthographicSize))
      return false;
    Rect rect = this.touchCamera.rect;
    if (Utility.IsZero(rect.width))
    {
      rect = this.touchCamera.rect;
      if (Utility.IsZero(rect.height))
        return false;
    }
    rect = this.touchCamera.pixelRect;
    if (Utility.IsZero(rect.width))
    {
      rect = this.touchCamera.pixelRect;
      if (Utility.IsZero(rect.height))
        return false;
    }
    return true;
  }

  private Vector3 ConvertScreenToWorldPoint(Vector2 point)
  {
    return this.TouchCameraIsValid() ? this.touchCamera.ScreenToWorldPoint(new Vector3(point.x, point.y, -this.touchCamera.transform.position.z)) : Vector3.zero;
  }

  private Vector3 ConvertViewToWorldPoint(Vector2 point)
  {
    return this.TouchCameraIsValid() ? this.touchCamera.ViewportToWorldPoint(new Vector3(point.x, point.y, -this.touchCamera.transform.position.z)) : Vector3.zero;
  }

  private Vector3 ConvertScreenToViewPoint(Vector2 point)
  {
    return this.TouchCameraIsValid() ? this.touchCamera.ScreenToViewportPoint(new Vector3(point.x, point.y, -this.touchCamera.transform.position.z)) : Vector3.zero;
  }

  private Vector2 GetCurrentScreenSize()
  {
    return this.TouchCameraIsValid() ? new Vector2((float) this.touchCamera.pixelWidth, (float) this.touchCamera.pixelHeight) : new Vector2((float) Screen.width, (float) Screen.height);
  }

  public bool controlsEnabled
  {
    get => this._controlsEnabled;
    set
    {
      if (this._controlsEnabled == value)
        return;
      int length = this.touchControls.Length;
      for (int index = 0; index < length; ++index)
        this.touchControls[index].enabled = value;
      this._controlsEnabled = value;
    }
  }

  public static ReadOnlyCollection<Touch> Touches
  {
    get => SingletonMonoBehavior<TouchManager>.Instance.readOnlyActiveTouches;
  }

  public static int TouchCount => SingletonMonoBehavior<TouchManager>.Instance.activeTouches.Count;

  public static Touch GetTouch(int touchIndex)
  {
    return SingletonMonoBehavior<TouchManager>.Instance.activeTouches[touchIndex];
  }

  public static Touch GetTouchByFingerId(int fingerId)
  {
    return SingletonMonoBehavior<TouchManager>.Instance.cachedTouches.FindTouch(fingerId);
  }

  public static Vector3 ScreenToWorldPoint(Vector2 point)
  {
    return SingletonMonoBehavior<TouchManager>.Instance.ConvertScreenToWorldPoint(point);
  }

  public static Vector3 ViewToWorldPoint(Vector2 point)
  {
    return SingletonMonoBehavior<TouchManager>.Instance.ConvertViewToWorldPoint(point);
  }

  public static Vector3 ScreenToViewPoint(Vector2 point)
  {
    return SingletonMonoBehavior<TouchManager>.Instance.ConvertScreenToViewPoint(point);
  }

  public static float ConvertToWorld(float value, TouchUnitType unitType)
  {
    return value * (unitType == TouchUnitType.Pixels ? TouchManager.PixelToWorld : TouchManager.PercentToWorld);
  }

  public static Rect PercentToWorldRect(Rect rect)
  {
    return new Rect((rect.xMin - 50f) * TouchManager.ViewSize.x, (rect.yMin - 50f) * TouchManager.ViewSize.y, rect.width * TouchManager.ViewSize.x, rect.height * TouchManager.ViewSize.y);
  }

  public static Rect PixelToWorldRect(Rect rect)
  {
    return new Rect(Mathf.Round(rect.xMin - TouchManager.HalfScreenSize.x) * TouchManager.PixelToWorld, Mathf.Round(rect.yMin - TouchManager.HalfScreenSize.y) * TouchManager.PixelToWorld, Mathf.Round(rect.width) * TouchManager.PixelToWorld, Mathf.Round(rect.height) * TouchManager.PixelToWorld);
  }

  public static Rect ConvertToWorld(Rect rect, TouchUnitType unitType)
  {
    return unitType != TouchUnitType.Pixels ? TouchManager.PercentToWorldRect(rect) : TouchManager.PixelToWorldRect(rect);
  }

  public static Camera Camera => SingletonMonoBehavior<TouchManager>.Instance.touchCamera;

  public static InputDevice Device => SingletonMonoBehavior<TouchManager>.Instance.device;

  public static Vector3 ViewSize => SingletonMonoBehavior<TouchManager>.Instance.viewSize;

  public static float PercentToWorld => SingletonMonoBehavior<TouchManager>.Instance.percentToWorld;

  public static float HalfPercentToWorld
  {
    get => SingletonMonoBehavior<TouchManager>.Instance.halfPercentToWorld;
  }

  public static float PixelToWorld => SingletonMonoBehavior<TouchManager>.Instance.pixelToWorld;

  public static float HalfPixelToWorld
  {
    get => SingletonMonoBehavior<TouchManager>.Instance.halfPixelToWorld;
  }

  public static Vector2 ScreenSize => SingletonMonoBehavior<TouchManager>.Instance.screenSize;

  public static Vector2 HalfScreenSize
  {
    get => SingletonMonoBehavior<TouchManager>.Instance.halfScreenSize;
  }

  public static TouchManager.GizmoShowOption ControlsShowGizmos
  {
    get => SingletonMonoBehavior<TouchManager>.Instance.controlsShowGizmos;
  }

  public static bool ControlsEnabled
  {
    get => SingletonMonoBehavior<TouchManager>.Instance.controlsEnabled;
    set => SingletonMonoBehavior<TouchManager>.Instance.controlsEnabled = value;
  }

  public static implicit operator bool(TouchManager instance) => (UnityEngine.Object) instance != (UnityEngine.Object) null;

  public enum GizmoShowOption
  {
    Never,
    WhenSelected,
    UnlessPlaying,
    Always,
  }
}
