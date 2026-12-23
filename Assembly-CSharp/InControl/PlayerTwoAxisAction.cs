// Decompiled with JetBrains decompiler
// Type: InControl.PlayerTwoAxisAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace InControl;

public class PlayerTwoAxisAction : TwoAxisInputControl
{
  private PlayerAction negativeXAction;
  private PlayerAction positiveXAction;
  private PlayerAction negativeYAction;
  private PlayerAction positiveYAction;
  public BindingSourceType LastInputType;

  public bool InvertXAxis { get; set; }

  public bool InvertYAxis { get; set; }

  public event Action<BindingSourceType> OnLastInputTypeChanged;

  public object UserData { get; set; }

  internal PlayerTwoAxisAction(
    PlayerAction negativeXAction,
    PlayerAction positiveXAction,
    PlayerAction negativeYAction,
    PlayerAction positiveYAction)
  {
    this.negativeXAction = negativeXAction;
    this.positiveXAction = positiveXAction;
    this.negativeYAction = negativeYAction;
    this.positiveYAction = positiveYAction;
    this.InvertXAxis = false;
    this.InvertYAxis = false;
    this.Raw = true;
  }

  internal void Update(ulong updateTick, float deltaTime)
  {
    this.ProcessActionUpdate(this.negativeXAction);
    this.ProcessActionUpdate(this.positiveXAction);
    this.ProcessActionUpdate(this.negativeYAction);
    this.ProcessActionUpdate(this.positiveYAction);
    this.UpdateWithAxes(Utility.ValueFromSides((float) (OneAxisInputControl) this.negativeXAction, (float) (OneAxisInputControl) this.positiveXAction, this.InvertXAxis), Utility.ValueFromSides((float) (OneAxisInputControl) this.negativeYAction, (float) (OneAxisInputControl) this.positiveYAction, InputManager.InvertYAxis || this.InvertYAxis), updateTick, deltaTime);
  }

  private void ProcessActionUpdate(PlayerAction action)
  {
    BindingSourceType lastInputType = this.LastInputType;
    if (action.UpdateTick > this.UpdateTick)
    {
      this.UpdateTick = action.UpdateTick;
      lastInputType = action.LastInputType;
    }
    if (this.LastInputType == lastInputType)
      return;
    this.LastInputType = lastInputType;
    if (this.OnLastInputTypeChanged == null)
      return;
    this.OnLastInputTypeChanged(lastInputType);
  }

  [Obsolete("Please set this property on device controls directly. It does nothing here.")]
  public new float LowerDeadZone
  {
    get => 0.0f;
    set
    {
    }
  }

  [Obsolete("Please set this property on device controls directly. It does nothing here.")]
  public new float UpperDeadZone
  {
    get => 0.0f;
    set
    {
    }
  }
}
