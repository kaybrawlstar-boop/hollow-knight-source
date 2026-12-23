// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetEventProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[HutongGames.PlayMaker.Tooltip("Gets properties on the last event that caused a state change. Use Set Event Properties to define these values when sending events")]
public class GetEventProperties : FsmStateAction
{
  [CompoundArray("Event Properties", "Key", "Data")]
  public FsmString[] keys;
  [UIHint(UIHint.Variable)]
  public FsmVar[] datas;

  public override void Reset()
  {
    this.keys = new FsmString[1];
    this.datas = new FsmVar[1];
  }

  public override void OnEnter()
  {
    try
    {
      if (SetEventProperties.properties == null)
        throw new ArgumentException("no properties");
      for (int index = 0; index < this.keys.Length; ++index)
      {
        if (SetEventProperties.properties.ContainsKey(this.keys[index].Value))
          PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.datas[index], SetEventProperties.properties[this.keys[index].Value]);
      }
    }
    catch (Exception ex)
    {
      Debug.Log((object) ("no properties found " + ex?.ToString()));
    }
    this.Finish();
  }
}
