// Decompiled with JetBrains decompiler
// Type: InControl.TestInputManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace InControl;

public class TestInputManager : MonoBehaviour
{
  public Font font;
  private readonly GUIStyle style = new GUIStyle();
  private readonly List<LogMessage> logMessages = new List<LogMessage>();
  private bool isPaused;

  private void OnEnable()
  {
    Application.targetFrameRate = -1;
    QualitySettings.vSyncCount = 0;
    this.isPaused = false;
    Time.timeScale = 1f;
    Logger.OnLogMessage += (Action<LogMessage>) (logMessage => this.logMessages.Add(logMessage));
    InputManager.OnDeviceAttached += (Action<InputDevice>) (inputDevice => Debug.Log((object) ("Attached: " + inputDevice.Name)));
    InputManager.OnDeviceDetached += (Action<InputDevice>) (inputDevice => Debug.Log((object) ("Detached: " + inputDevice.Name)));
    InputManager.OnActiveDeviceChanged += (Action<InputDevice>) (inputDevice => Debug.Log((object) ("Active device changed to: " + inputDevice.Name)));
    InputManager.OnUpdate += new Action<ulong, float>(this.HandleInputUpdate);
  }

  private void HandleInputUpdate(ulong updateTick, float deltaTime)
  {
    this.CheckForPauseButton();
    int count = InputManager.Devices.Count;
    for (int index = 0; index < count; ++index)
    {
      InputDevice device = InputManager.Devices[index];
      device.Vibrate((float) (OneAxisInputControl) device.LeftTrigger, (float) (OneAxisInputControl) device.RightTrigger);
      Color rgb = Color.HSVToRGB(Mathf.Repeat(Time.realtimeSinceStartup, 1f), 1f, 1f);
      device.SetLightColor(rgb.r, rgb.g, rgb.b);
    }
  }

  private void Start()
  {
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.R))
      Utility.LoadScene(nameof (TestInputManager));
    if (!Input.GetKeyDown(KeyCode.E))
      return;
    InputManager.Enabled = !InputManager.Enabled;
  }

  private void CheckForPauseButton()
  {
    if (!Input.GetKeyDown(KeyCode.P) && !InputManager.CommandWasPressed)
      return;
    Time.timeScale = this.isPaused ? 1f : 0.0f;
    this.isPaused = !this.isPaused;
  }

  private void SetColor(Color color) => this.style.normal.textColor = color;

  private void OnGUI()
  {
    int num = Mathf.FloorToInt((float) (Screen.width / Mathf.Max(1, InputManager.Devices.Count)));
    int x1 = 10;
    int y1 = 10;
    GUI.skin.font = this.font;
    this.SetColor(Color.white);
    string text1 = $"{$"Devices: (Platform: {InputManager.Platform})"} {InputManager.ActiveDevice.Direction.Vector.ToString()}";
    if (this.isPaused)
    {
      this.SetColor(Color.red);
      text1 = "+++ PAUSED +++";
    }
    GUI.Label(new Rect((float) x1, (float) y1, (float) (x1 + num), (float) (y1 + 10)), text1, this.style);
    this.SetColor(Color.white);
    foreach (InputDevice device in InputManager.Devices)
    {
      Color color1 = device.IsActive ? new Color(0.9f, 0.7f, 0.2f) : Color.white;
      bool flag = InputManager.ActiveDevice == device;
      if (flag)
        color1 = new Color(1f, 0.9f, 0.0f);
      int y2 = 35;
      if (device.IsUnknown)
      {
        this.SetColor(Color.red);
        GUI.Label(new Rect((float) x1, (float) y2, (float) (x1 + num), (float) (y2 + 10)), "Unknown Device", this.style);
      }
      else
      {
        this.SetColor(color1);
        GUI.Label(new Rect((float) x1, (float) y2, (float) (x1 + num), (float) (y2 + 10)), device.Name, this.style);
      }
      int y3 = y2 + 15;
      this.SetColor(color1);
      if (device.IsUnknown)
      {
        GUI.Label(new Rect((float) x1, (float) y3, (float) (x1 + num), (float) (y3 + 10)), device.Meta, this.style);
        y3 += 15;
      }
      GUI.Label(new Rect((float) x1, (float) y3, (float) (x1 + num), (float) (y3 + 10)), "Style: " + device.DeviceStyle.ToString(), this.style);
      int y4 = y3 + 15;
      GUI.Label(new Rect((float) x1, (float) y4, (float) (x1 + num), (float) (y4 + 10)), "GUID: " + device.GUID.ToString(), this.style);
      int y5 = y4 + 15;
      GUI.Label(new Rect((float) x1, (float) y5, (float) (x1 + num), (float) (y5 + 10)), "SortOrder: " + device.SortOrder.ToString(), this.style);
      int y6 = y5 + 15;
      GUI.Label(new Rect((float) x1, (float) y6, (float) (x1 + num), (float) (y6 + 10)), "LastInputTick: " + device.LastInputTick.ToString(), this.style);
      int y7 = y6 + 15;
      if (device is NativeInputDevice nativeInputDevice)
      {
        string text2 = $"VID = 0x{nativeInputDevice.Info.vendorID:x}, PID = 0x{nativeInputDevice.Info.productID:x}, VER = 0x{nativeInputDevice.Info.versionNumber:x}";
        GUI.Label(new Rect((float) x1, (float) y7, (float) (x1 + num), (float) (y7 + 10)), text2, this.style);
        y7 += 15;
      }
      int y8 = y7 + 15;
      float angle;
      foreach (InputControl control in device.Controls)
      {
        if (control != null && !Utility.TargetIsAlias(control.Target))
        {
          string glyphNameForControl = !device.IsKnown || nativeInputDevice == null ? "" : nativeInputDevice.GetAppleGlyphNameForControl(control.Target);
          string str1 = device.IsKnown ? $"{control.Target} ({control.Handle}) {glyphNameForControl}" : control.Handle;
          this.SetColor(control.State ? Color.green : color1);
          string str2 = str1;
          string str3;
          if (!control.State)
          {
            str3 = "";
          }
          else
          {
            angle = control.Value;
            str3 = "= " + angle.ToString();
          }
          string text3 = $"{str2} {str3}";
          GUI.Label(new Rect((float) x1, (float) y8, (float) (x1 + num), (float) (y8 + 10)), text3, this.style);
          y8 += 15;
        }
      }
      int y9 = y8 + 15;
      Color color2 = flag ? new Color(0.85f, 0.65f, 0.12f) : Color.white;
      if (device.IsKnown)
      {
        InputControl command = device.Command;
        this.SetColor(command.State ? Color.green : color2);
        string text4 = $"{"Command"} {(command.State ? (object) ("= " + command.Value.ToString()) : (object) "")}";
        GUI.Label(new Rect((float) x1, (float) y9, (float) (x1 + num), (float) (y9 + 10)), text4, this.style);
        int y10 = y9 + 15;
        InputControl leftCommand = device.LeftCommand;
        this.SetColor(leftCommand.State ? Color.green : color2);
        string text5 = $"{(device.IsKnown ? (object) $"{leftCommand.Target} ({leftCommand.Handle})" : (object) leftCommand.Handle)} {(leftCommand.State ? (object) ("= " + leftCommand.Value.ToString()) : (object) "")}";
        GUI.Label(new Rect((float) x1, (float) y10, (float) (x1 + num), (float) (y10 + 10)), text5, this.style);
        int y11 = y10 + 15;
        InputControl rightCommand = device.RightCommand;
        this.SetColor(rightCommand.State ? Color.green : color2);
        string text6 = $"{(device.IsKnown ? (object) $"{rightCommand.Target} ({rightCommand.Handle})" : (object) rightCommand.Handle)} {(rightCommand.State ? (object) ("= " + rightCommand.Value.ToString()) : (object) "")}";
        GUI.Label(new Rect((float) x1, (float) y11, (float) (x1 + num), (float) (y11 + 10)), text6, this.style);
        int y12 = y11 + 15;
        InputControl leftStickX = device.LeftStickX;
        this.SetColor(leftStickX.State ? Color.green : color2);
        string text7 = $"{"Left Stick X"} {(leftStickX.State ? (object) ("= " + leftStickX.Value.ToString()) : (object) "")}";
        GUI.Label(new Rect((float) x1, (float) y12, (float) (x1 + num), (float) (y12 + 10)), text7, this.style);
        int y13 = y12 + 15;
        InputControl leftStickY = device.LeftStickY;
        this.SetColor(leftStickY.State ? Color.green : color2);
        string text8 = $"{"Left Stick Y"} {(leftStickY.State ? (object) ("= " + leftStickY.Value.ToString()) : (object) "")}";
        GUI.Label(new Rect((float) x1, (float) y13, (float) (x1 + num), (float) (y13 + 10)), text8, this.style);
        int y14 = y13 + 15;
        this.SetColor(device.LeftStick.State ? Color.green : color2);
        string str4;
        if (!device.LeftStick.State)
        {
          str4 = "";
        }
        else
        {
          angle = device.LeftStick.Angle;
          str4 = "= " + angle.ToString();
        }
        string text9 = $"{"Left Stick A"} {str4}";
        GUI.Label(new Rect((float) x1, (float) y14, (float) (x1 + num), (float) (y14 + 10)), text9, this.style);
        int y15 = y14 + 15;
        InputControl rightStickX = device.RightStickX;
        this.SetColor(rightStickX.State ? Color.green : color2);
        string str5;
        if (!rightStickX.State)
        {
          str5 = "";
        }
        else
        {
          angle = rightStickX.Value;
          str5 = "= " + angle.ToString();
        }
        string text10 = $"{"Right Stick X"} {str5}";
        GUI.Label(new Rect((float) x1, (float) y15, (float) (x1 + num), (float) (y15 + 10)), text10, this.style);
        int y16 = y15 + 15;
        InputControl rightStickY = device.RightStickY;
        this.SetColor(rightStickY.State ? Color.green : color2);
        string str6;
        if (!rightStickY.State)
        {
          str6 = "";
        }
        else
        {
          angle = rightStickY.Value;
          str6 = "= " + angle.ToString();
        }
        string text11 = $"{"Right Stick Y"} {str6}";
        GUI.Label(new Rect((float) x1, (float) y16, (float) (x1 + num), (float) (y16 + 10)), text11, this.style);
        int y17 = y16 + 15;
        this.SetColor(device.RightStick.State ? Color.green : color2);
        string str7;
        if (!device.RightStick.State)
        {
          str7 = "";
        }
        else
        {
          angle = device.RightStick.Angle;
          str7 = "= " + angle.ToString();
        }
        string text12 = $"{"Right Stick A"} {str7}";
        GUI.Label(new Rect((float) x1, (float) y17, (float) (x1 + num), (float) (y17 + 10)), text12, this.style);
        int y18 = y17 + 15;
        InputControl dpadX = device.DPadX;
        this.SetColor(dpadX.State ? Color.green : color2);
        string str8;
        if (!dpadX.State)
        {
          str8 = "";
        }
        else
        {
          angle = dpadX.Value;
          str8 = "= " + angle.ToString();
        }
        string text13 = $"{"DPad X"} {str8}";
        GUI.Label(new Rect((float) x1, (float) y18, (float) (x1 + num), (float) (y18 + 10)), text13, this.style);
        int y19 = y18 + 15;
        InputControl dpadY = device.DPadY;
        this.SetColor(dpadY.State ? Color.green : color2);
        string str9;
        if (!dpadY.State)
        {
          str9 = "";
        }
        else
        {
          angle = dpadY.Value;
          str9 = "= " + angle.ToString();
        }
        string text14 = $"{"DPad Y"} {str9}";
        GUI.Label(new Rect((float) x1, (float) y19, (float) (x1 + num), (float) (y19 + 10)), text14, this.style);
        y9 = y19 + 15;
      }
      this.SetColor(Color.cyan);
      InputControl anyButton = device.AnyButton;
      if ((bool) (OneAxisInputControl) anyButton)
        GUI.Label(new Rect((float) x1, (float) y9, (float) (x1 + num), (float) (y9 + 10)), "AnyButton = " + anyButton.Handle, this.style);
      x1 += num;
    }
    Color[] colorArray = new Color[3]
    {
      Color.gray,
      Color.yellow,
      Color.white
    };
    this.SetColor(Color.white);
    int x2 = 10;
    int y20 = Screen.height - 25;
    for (int index = this.logMessages.Count - 1; index >= 0; --index)
    {
      LogMessage logMessage = this.logMessages[index];
      if (logMessage.type != LogMessageType.Info)
      {
        this.SetColor(colorArray[(int) logMessage.type]);
        string text15 = logMessage.text;
        char[] chArray = new char[1]{ '\n' };
        foreach (string text16 in text15.Split(chArray))
        {
          GUI.Label(new Rect((float) x2, (float) y20, (float) Screen.width, (float) (y20 + 10)), text16, this.style);
          y20 -= 15;
        }
      }
    }
  }

  private void DrawUnityInputDebugger()
  {
    int num1 = 300;
    int x = Screen.width / 2;
    int y1 = 10;
    int num2 = 20;
    this.SetColor(Color.white);
    string[] joystickNames = Input.GetJoystickNames();
    int length = joystickNames.Length;
    for (int index1 = 0; index1 < length; ++index1)
    {
      string str = joystickNames[index1];
      int num3 = index1 + 1;
      GUI.Label(new Rect((float) x, (float) y1, (float) (x + num1), (float) (y1 + 10)), $"Joystick {num3.ToString()}: \"{str}\"", this.style);
      int y2 = y1 + num2;
      string text1 = "Buttons: ";
      for (int index2 = 0; index2 < 20; ++index2)
      {
        if (Input.GetKey($"joystick {num3.ToString()} button {index2.ToString()}"))
          text1 = $"{text1}B{index2.ToString()}  ";
      }
      GUI.Label(new Rect((float) x, (float) y2, (float) (x + num1), (float) (y2 + 10)), text1, this.style);
      int y3 = y2 + num2;
      string text2 = "Analogs: ";
      for (int index3 = 0; index3 < 20; ++index3)
      {
        float axisRaw = Input.GetAxisRaw($"joystick {num3.ToString()} analog {index3.ToString()}");
        if (Utility.AbsoluteIsOverThreshold(axisRaw, 0.2f))
          text2 = $"{text2}A{index3.ToString()}: {axisRaw.ToString("0.00")}  ";
      }
      GUI.Label(new Rect((float) x, (float) y3, (float) (x + num1), (float) (y3 + 10)), text2, this.style);
      y1 = y3 + num2 + 25;
    }
  }

  private void OnDrawGizmos()
  {
    InputDevice activeDevice = InputManager.ActiveDevice;
    Vector2 vector = activeDevice.Direction.Vector;
    Gizmos.color = Color.blue;
    Vector2 vector2_1 = new Vector2(-3f, -1f);
    Vector2 vector2_2 = vector2_1 + vector * 2f;
    Gizmos.DrawSphere((Vector3) vector2_1, 0.1f);
    Gizmos.DrawLine((Vector3) vector2_1, (Vector3) vector2_2);
    Gizmos.DrawSphere((Vector3) vector2_2, 1f);
    Gizmos.color = Color.red;
    Vector2 vector2_3 = new Vector2(3f, -1f);
    Vector2 vector2_4 = vector2_3 + activeDevice.RightStick.Vector * 2f;
    Gizmos.DrawSphere((Vector3) vector2_3, 0.1f);
    Gizmos.DrawLine((Vector3) vector2_3, (Vector3) vector2_4);
    Gizmos.DrawSphere((Vector3) vector2_4, 1f);
  }
}
