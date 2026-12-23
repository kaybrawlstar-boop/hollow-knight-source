// Decompiled with JetBrains decompiler
// Type: GetStaticVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class GetStaticVariable : FsmStateAction
{
  public FsmString variableName;
  [UIHint(UIHint.Variable)]
  public FsmVar storeValue;

  public override void Reset()
  {
    this.variableName = (FsmString) null;
    this.storeValue = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (!this.variableName.IsNone && !this.storeValue.IsNone && StaticVariableList.Exists(this.variableName.Value))
    {
      switch (this.storeValue.Type)
      {
        case VariableType.Float:
          this.storeValue.SetValue((object) StaticVariableList.GetValue<float>(this.variableName.Value));
          break;
        case VariableType.Int:
          this.storeValue.SetValue((object) StaticVariableList.GetValue<int>(this.variableName.Value));
          break;
        case VariableType.Bool:
          this.storeValue.SetValue((object) StaticVariableList.GetValue<bool>(this.variableName.Value));
          break;
        case VariableType.String:
          this.storeValue.SetValue((object) StaticVariableList.GetValue<string>(this.variableName.Value));
          break;
        default:
          Debug.LogWarning((object) $"Couldn't get static variable: {this.variableName.Value}, Variable type \"{this.storeValue.Type.ToString()}\" not implemented!");
          break;
      }
    }
    else
      Debug.LogWarning((object) $"Couldn't get static variable: {this.variableName.Value}");
    this.Finish();
  }
}
