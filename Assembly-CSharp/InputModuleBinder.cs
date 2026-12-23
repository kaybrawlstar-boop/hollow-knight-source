// Decompiled with JetBrains decompiler
// Type: InputModuleBinder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (InControlInputModule))]
public class InputModuleBinder : MonoBehaviour
{
  private InputModuleBinder.MyActionSet actions;

  private void OnEnable()
  {
    this.actions = new InputModuleBinder.MyActionSet();
    InControlInputModule component = this.GetComponent<InControlInputModule>();
    component.SubmitAction = this.actions.Submit;
    component.CancelAction = this.actions.Cancel;
    component.MoveAction = this.actions.Move;
    this.BindAndApplyActions();
    Platform.AcceptRejectInputStyleChanged += new Platform.AcceptRejectInputStyleChangedDelegate(this.OnAcceptRejectInputStyleChanged);
  }

  private void OnDisable()
  {
    Platform.AcceptRejectInputStyleChanged -= new Platform.AcceptRejectInputStyleChangedDelegate(this.OnAcceptRejectInputStyleChanged);
    this.actions.Destroy();
  }

  private void OnAcceptRejectInputStyleChanged() => this.BindAndApplyActions();

  private void BindAndApplyActions()
  {
    this.actions.Submit.ClearBindings();
    this.actions.Cancel.ClearBindings();
    switch (Platform.Current.AcceptRejectInputStyle)
    {
      case Platform.AcceptRejectInputStyles.JapaneseStyle:
        this.actions.Cancel.AddDefaultBinding(InputControlType.Action1);
        this.actions.Cancel.AddDefaultBinding(Key.Escape);
        this.actions.Submit.AddDefaultBinding(InputControlType.Action2);
        this.actions.Submit.AddDefaultBinding(Key.Space);
        this.actions.Submit.AddDefaultBinding(Key.Return);
        break;
      default:
        this.actions.Submit.AddDefaultBinding(InputControlType.Action1);
        this.actions.Submit.AddDefaultBinding(Key.Space);
        this.actions.Submit.AddDefaultBinding(Key.Return);
        this.actions.Cancel.AddDefaultBinding(InputControlType.Action2);
        this.actions.Cancel.AddDefaultBinding(Key.Escape);
        break;
    }
    this.actions.Up.ClearBindings();
    this.actions.Up.AddDefaultBinding(InputControlType.LeftStickUp);
    this.actions.Up.AddDefaultBinding(InputControlType.DPadUp);
    this.actions.Up.AddDefaultBinding(Key.UpArrow);
    this.actions.Down.ClearBindings();
    this.actions.Down.AddDefaultBinding(InputControlType.LeftStickDown);
    this.actions.Down.AddDefaultBinding(InputControlType.DPadDown);
    this.actions.Down.AddDefaultBinding(Key.DownArrow);
    this.actions.Left.ClearBindings();
    this.actions.Left.AddDefaultBinding(InputControlType.LeftStickLeft);
    this.actions.Left.AddDefaultBinding(InputControlType.DPadLeft);
    this.actions.Left.AddDefaultBinding(Key.LeftArrow);
    this.actions.Right.ClearBindings();
    this.actions.Right.AddDefaultBinding(InputControlType.LeftStickRight);
    this.actions.Right.AddDefaultBinding(InputControlType.DPadRight);
    this.actions.Right.AddDefaultBinding(Key.RightArrow);
  }

  public class MyActionSet : PlayerActionSet
  {
    public PlayerAction Submit;
    public PlayerAction Cancel;
    public PlayerAction Left;
    public PlayerAction Right;
    public PlayerAction Up;
    public PlayerAction Down;
    public PlayerTwoAxisAction Move;

    public MyActionSet()
    {
      this.Submit = this.CreatePlayerAction(nameof (Submit));
      this.Cancel = this.CreatePlayerAction(nameof (Cancel));
      this.Left = this.CreatePlayerAction("Move Left");
      this.Right = this.CreatePlayerAction("Move Right");
      this.Up = this.CreatePlayerAction("Move Up");
      this.Down = this.CreatePlayerAction("Move Down");
      this.Move = this.CreateTwoAxisPlayerAction(this.Left, this.Right, this.Down, this.Up);
    }
  }
}
