// Decompiled with JetBrains decompiler
// Type: PreMenuInputModuleActionAdaptor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (InControlInputModule))]
public class PreMenuInputModuleActionAdaptor : MonoBehaviour
{
  private PreMenuInputModuleActionAdaptor.PreMenuInputModuleActions actions;

  private void OnEnable()
  {
    this.CreateActions();
    InControlInputModule component = this.GetComponent<InControlInputModule>();
    if (!((Object) component != (Object) null))
      return;
    component.SubmitAction = this.actions.Submit;
    component.CancelAction = this.actions.Cancel;
    component.MoveAction = this.actions.Move;
  }

  private void OnDisable() => this.DestroyActions();

  private void CreateActions()
  {
    this.actions = new PreMenuInputModuleActionAdaptor.PreMenuInputModuleActions();
    this.actions.Submit.AddDefaultBinding(InputControlType.Action1);
    this.actions.Submit.AddDefaultBinding(Key.Space);
    this.actions.Submit.AddDefaultBinding(Key.Return);
    this.actions.Cancel.AddDefaultBinding(InputControlType.Action2);
    this.actions.Cancel.AddDefaultBinding(Key.Escape);
    this.actions.Up.AddDefaultBinding(InputControlType.LeftStickUp);
    this.actions.Up.AddDefaultBinding(InputControlType.DPadUp);
    this.actions.Up.AddDefaultBinding(Key.UpArrow);
    this.actions.Down.AddDefaultBinding(InputControlType.LeftStickDown);
    this.actions.Down.AddDefaultBinding(InputControlType.DPadDown);
    this.actions.Down.AddDefaultBinding(Key.DownArrow);
    this.actions.Left.AddDefaultBinding(InputControlType.LeftStickLeft);
    this.actions.Left.AddDefaultBinding(InputControlType.DPadLeft);
    this.actions.Left.AddDefaultBinding(Key.LeftArrow);
    this.actions.Right.AddDefaultBinding(InputControlType.LeftStickRight);
    this.actions.Right.AddDefaultBinding(InputControlType.DPadRight);
    this.actions.Right.AddDefaultBinding(Key.RightArrow);
  }

  private void DestroyActions() => this.actions.Destroy();

  public class PreMenuInputModuleActions : PlayerActionSet
  {
    public PlayerAction Submit;
    public PlayerAction Cancel;
    public PlayerAction Left;
    public PlayerAction Right;
    public PlayerAction Up;
    public PlayerAction Down;
    public PlayerTwoAxisAction Move;

    public PreMenuInputModuleActions()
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
