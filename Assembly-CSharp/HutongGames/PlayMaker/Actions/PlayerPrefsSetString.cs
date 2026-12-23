// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayerPrefsSetString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("PlayerPrefs")]
[HutongGames.PlayMaker.Tooltip("Sets the value of the preference identified by key.")]
public class PlayerPrefsSetString : FsmStateAction
{
  [CompoundArray("Count", "Key", "Value")]
  [HutongGames.PlayMaker.Tooltip("Case sensitive key.")]
  public FsmString[] keys;
  public FsmString[] values;

  public override void Reset()
  {
    this.keys = new FsmString[1];
    this.values = new FsmString[1];
  }

  public override void OnEnter()
  {
    for (int index = 0; index < this.keys.Length; ++index)
    {
      if (!this.keys[index].IsNone || !this.keys[index].Value.Equals(""))
        PlayerPrefs.SetString(this.keys[index].Value, this.values[index].IsNone ? "" : this.values[index].Value);
    }
    this.Finish();
  }
}
