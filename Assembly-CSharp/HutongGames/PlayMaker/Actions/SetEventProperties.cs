// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetEventProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[Tooltip("Sets Event Data before sending an event. Get the Event Data, Get Event Properties action.")]
public class SetEventProperties : FsmStateAction
{
  [CompoundArray("Event Properties", "Key", "Data")]
  public FsmString[] keys;
  public FsmVar[] datas;
  public static Dictionary<string, object> properties;

  public override void Reset()
  {
    this.keys = new FsmString[1];
    this.datas = new FsmVar[1];
  }

  public override void OnEnter()
  {
    SetEventProperties.properties = new Dictionary<string, object>();
    for (int index = 0; index < this.keys.Length; ++index)
      SetEventProperties.properties[this.keys[index].Value] = PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.datas[index]);
    this.Finish();
  }
}
