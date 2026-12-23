// Decompiled with JetBrains decompiler
// Type: SetStaticVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class SetStaticVariable : FsmStateAction
{
  public FsmString variableName;
  public FsmVar setValue;

  public override void Reset()
  {
    this.variableName = (FsmString) null;
    this.setValue = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (!this.variableName.IsNone && !this.setValue.IsNone)
    {
      System.Type realType = this.setValue.RealType;
      object valueFromFsmVar = PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.setValue);
      switch (this.setValue.Type)
      {
        case VariableType.Float:
          StaticVariableList.SetValue<float>(this.variableName.Value, (float) valueFromFsmVar);
          break;
        case VariableType.Int:
          StaticVariableList.SetValue<int>(this.variableName.Value, (int) valueFromFsmVar);
          break;
        case VariableType.Bool:
          StaticVariableList.SetValue<bool>(this.variableName.Value, (bool) valueFromFsmVar);
          break;
        case VariableType.String:
          StaticVariableList.SetValue<string>(this.variableName.Value, (string) valueFromFsmVar);
          break;
        default:
          Debug.LogWarning((object) $"Couldn't set static variable: {this.variableName.Value}, Variable type \"{this.setValue.Type.ToString()}\" not implemented!");
          break;
      }
    }
    else
      Debug.LogWarning((object) $"Couldn't set static variable: {this.variableName.Value}");
    this.Finish();
  }
}
