// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayerPrefsGetString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("PlayerPrefs")]
[HutongGames.PlayMaker.Tooltip("Returns the value corresponding to key in the preference file if it exists.")]
public class PlayerPrefsGetString : FsmStateAction
{
  [CompoundArray("Count", "Key", "Variable")]
  [HutongGames.PlayMaker.Tooltip("Case sensitive key.")]
  public FsmString[] keys;
  [UIHint(UIHint.Variable)]
  public FsmString[] variables;

  public override void Reset()
  {
    this.keys = new FsmString[1];
    this.variables = new FsmString[1];
  }

  public override void OnEnter()
  {
    for (int index = 0; index < this.keys.Length; ++index)
    {
      if (!this.keys[index].IsNone || !this.keys[index].Value.Equals(""))
        this.variables[index].Value = PlayerPrefs.GetString(this.keys[index].Value, this.variables[index].IsNone ? "" : this.variables[index].Value);
    }
    this.Finish();
  }
}
