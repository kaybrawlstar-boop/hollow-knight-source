// Decompiled with JetBrains decompiler
// Type: InControl.PlayerActionSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;

#nullable disable
namespace InControl;

public abstract class PlayerActionSet
{
  public BindingSourceType LastInputType;
  public ulong LastInputTypeChangedTick;
  public InputDeviceClass LastDeviceClass;
  public InputDeviceStyle LastDeviceStyle;
  private List<PlayerAction> actions = new List<PlayerAction>();
  private List<PlayerOneAxisAction> oneAxisActions = new List<PlayerOneAxisAction>();
  private List<PlayerTwoAxisAction> twoAxisActions = new List<PlayerTwoAxisAction>();
  private Dictionary<string, PlayerAction> actionsByName = new Dictionary<string, PlayerAction>();
  private BindingListenOptions listenOptions = new BindingListenOptions();
  internal PlayerAction listenWithAction;
  private InputDevice activeDevice;
  private const ushort currentDataFormatVersion = 2;

  public InputDevice Device { get; set; }

  public List<InputDevice> IncludeDevices { get; private set; }

  public List<InputDevice> ExcludeDevices { get; private set; }

  public ReadOnlyCollection<PlayerAction> Actions { get; private set; }

  public ulong UpdateTick { get; protected set; }

  public event Action<BindingSourceType> OnLastInputTypeChanged;

  public bool Enabled { get; set; }

  public bool PreventInputWhileListeningForBinding { get; set; }

  public object UserData { get; set; }

  protected PlayerActionSet()
  {
    this.Enabled = true;
    this.PreventInputWhileListeningForBinding = true;
    this.Device = (InputDevice) null;
    this.IncludeDevices = new List<InputDevice>();
    this.ExcludeDevices = new List<InputDevice>();
    this.Actions = new ReadOnlyCollection<PlayerAction>((IList<PlayerAction>) this.actions);
    InputManager.AttachPlayerActionSet(this);
  }

  public void Destroy()
  {
    this.OnLastInputTypeChanged = (Action<BindingSourceType>) null;
    InputManager.DetachPlayerActionSet(this);
  }

  protected PlayerAction CreatePlayerAction(string name) => new PlayerAction(name, this);

  internal void AddPlayerAction(PlayerAction action)
  {
    action.Device = this.FindActiveDevice();
    if (this.actionsByName.ContainsKey(action.Name))
      throw new InControlException($"Action '{action.Name}' already exists in this set.");
    this.actions.Add(action);
    this.actionsByName.Add(action.Name, action);
  }

  protected PlayerOneAxisAction CreateOneAxisPlayerAction(
    PlayerAction negativeAction,
    PlayerAction positiveAction)
  {
    PlayerOneAxisAction axisPlayerAction = new PlayerOneAxisAction(negativeAction, positiveAction);
    this.oneAxisActions.Add(axisPlayerAction);
    return axisPlayerAction;
  }

  protected PlayerTwoAxisAction CreateTwoAxisPlayerAction(
    PlayerAction negativeXAction,
    PlayerAction positiveXAction,
    PlayerAction negativeYAction,
    PlayerAction positiveYAction)
  {
    PlayerTwoAxisAction axisPlayerAction = new PlayerTwoAxisAction(negativeXAction, positiveXAction, negativeYAction, positiveYAction);
    this.twoAxisActions.Add(axisPlayerAction);
    return axisPlayerAction;
  }

  public PlayerAction this[string actionName]
  {
    get
    {
      PlayerAction playerAction;
      if (this.actionsByName.TryGetValue(actionName, out playerAction))
        return playerAction;
      throw new KeyNotFoundException($"Action '{actionName}' does not exist in this action set.");
    }
  }

  public PlayerAction GetPlayerActionByName(string actionName)
  {
    PlayerAction playerAction;
    return this.actionsByName.TryGetValue(actionName, out playerAction) ? playerAction : (PlayerAction) null;
  }

  internal void Update(ulong updateTick, float deltaTime)
  {
    InputDevice device = this.Device ?? this.FindActiveDevice();
    BindingSourceType lastInputType = this.LastInputType;
    ulong inputTypeChangedTick = this.LastInputTypeChangedTick;
    InputDeviceClass lastDeviceClass = this.LastDeviceClass;
    InputDeviceStyle lastDeviceStyle = this.LastDeviceStyle;
    int count1 = this.actions.Count;
    for (int index = 0; index < count1; ++index)
    {
      PlayerAction action = this.actions[index];
      action.Update(updateTick, deltaTime, device);
      if (action.UpdateTick > this.UpdateTick)
      {
        this.UpdateTick = action.UpdateTick;
        this.activeDevice = action.ActiveDevice;
      }
      if (action.LastInputTypeChangedTick > inputTypeChangedTick)
      {
        lastInputType = action.LastInputType;
        inputTypeChangedTick = action.LastInputTypeChangedTick;
        lastDeviceClass = action.LastDeviceClass;
        lastDeviceStyle = action.LastDeviceStyle;
      }
    }
    int count2 = this.oneAxisActions.Count;
    for (int index = 0; index < count2; ++index)
      this.oneAxisActions[index].Update(updateTick, deltaTime);
    int count3 = this.twoAxisActions.Count;
    for (int index = 0; index < count3; ++index)
      this.twoAxisActions[index].Update(updateTick, deltaTime);
    if (inputTypeChangedTick <= this.LastInputTypeChangedTick)
      return;
    bool flag = lastInputType != this.LastInputType;
    this.LastInputType = lastInputType;
    this.LastInputTypeChangedTick = inputTypeChangedTick;
    this.LastDeviceClass = lastDeviceClass;
    this.LastDeviceStyle = lastDeviceStyle;
    if (!(this.OnLastInputTypeChanged != null & flag))
      return;
    this.OnLastInputTypeChanged(lastInputType);
  }

  public void Reset()
  {
    int count = this.actions.Count;
    for (int index = 0; index < count; ++index)
      this.actions[index].ResetBindings();
  }

  private InputDevice FindActiveDevice()
  {
    bool flag1 = this.IncludeDevices.Count > 0;
    bool flag2 = this.ExcludeDevices.Count > 0;
    if (!(flag1 | flag2))
      return InputManager.ActiveDevice;
    InputDevice device1 = InputDevice.Null;
    int count = InputManager.Devices.Count;
    for (int index = 0; index < count; ++index)
    {
      InputDevice device2 = InputManager.Devices[index];
      if (device2 != device1 && device2.LastInputAfter(device1) && !device2.Passive && (!flag2 || !this.ExcludeDevices.Contains(device2)) && (!flag1 || this.IncludeDevices.Contains(device2)))
        device1 = device2;
    }
    return device1;
  }

  public void ClearInputState()
  {
    int count1 = this.actions.Count;
    for (int index = 0; index < count1; ++index)
      this.actions[index].ClearInputState();
    int count2 = this.oneAxisActions.Count;
    for (int index = 0; index < count2; ++index)
      this.oneAxisActions[index].ClearInputState();
    int count3 = this.twoAxisActions.Count;
    for (int index = 0; index < count3; ++index)
      this.twoAxisActions[index].ClearInputState();
  }

  public bool HasBinding(BindingSource binding)
  {
    if (binding == (BindingSource) null)
      return false;
    int count = this.actions.Count;
    for (int index = 0; index < count; ++index)
    {
      if (this.actions[index].HasBinding(binding))
        return true;
    }
    return false;
  }

  public void RemoveBinding(BindingSource binding)
  {
    if (binding == (BindingSource) null)
      return;
    int count = this.actions.Count;
    for (int index = 0; index < count; ++index)
      this.actions[index].RemoveBinding(binding);
  }

  public bool IsListeningForBinding => this.listenWithAction != null;

  public BindingListenOptions ListenOptions
  {
    get => this.listenOptions;
    set => this.listenOptions = value ?? new BindingListenOptions();
  }

  public InputDevice ActiveDevice => this.activeDevice ?? InputDevice.Null;

  public byte[] SaveData()
  {
    using (MemoryStream output = new MemoryStream())
    {
      using (BinaryWriter writer = new BinaryWriter((Stream) output, Encoding.UTF8))
      {
        writer.Write((byte) 66);
        writer.Write((byte) 73);
        writer.Write((byte) 78);
        writer.Write((byte) 68);
        writer.Write((ushort) 2);
        int count = this.actions.Count;
        writer.Write(count);
        for (int index = 0; index < count; ++index)
          this.actions[index].Save(writer);
      }
      return output.ToArray();
    }
  }

  public void LoadData(byte[] data)
  {
    if (data == null)
      return;
    try
    {
      using (MemoryStream input = new MemoryStream(data))
      {
        using (BinaryReader reader = new BinaryReader((Stream) input))
        {
          ushort dataFormatVersion = reader.ReadUInt32() == 1145981250U ? reader.ReadUInt16() : throw new Exception("Unknown data format.");
          if (dataFormatVersion < (ushort) 1 || dataFormatVersion > (ushort) 2)
            throw new Exception("Unknown data format version: " + dataFormatVersion.ToString());
          int num = reader.ReadInt32();
          for (int index = 0; index < num; ++index)
          {
            PlayerAction playerAction;
            if (this.actionsByName.TryGetValue(reader.ReadString(), out playerAction))
              playerAction.Load(reader, dataFormatVersion);
          }
        }
      }
    }
    catch (Exception ex)
    {
      Logger.LogError("Provided state could not be loaded:\n" + ex.Message);
      this.Reset();
    }
  }

  public string Save() => Convert.ToBase64String(this.SaveData());

  public void Load(string data)
  {
    if (data == null)
      return;
    try
    {
      this.LoadData(Convert.FromBase64String(data));
    }
    catch (Exception ex)
    {
      Logger.LogError("Provided state could not be loaded:\n" + ex.Message);
      this.Reset();
    }
  }
}
