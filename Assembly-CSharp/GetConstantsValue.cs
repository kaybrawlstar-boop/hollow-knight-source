// Decompiled with JetBrains decompiler
// Type: GetConstantsValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GetConstantsValue : FsmStateAction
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
    if (!this.variableName.IsNone && !this.storeValue.IsNone)
    {
      switch (this.storeValue.Type)
      {
        case VariableType.Float:
          this.storeValue.SetValue((object) Constants.GetConstantValue<float>(this.variableName.Value));
          break;
        case VariableType.Int:
          this.storeValue.SetValue((object) Constants.GetConstantValue<int>(this.variableName.Value));
          break;
        case VariableType.Bool:
          this.storeValue.SetValue((object) Constants.GetConstantValue<bool>(this.variableName.Value));
          break;
        case VariableType.String:
          this.storeValue.SetValue((object) Constants.GetConstantValue<string>(this.variableName.Value));
          break;
        default:
          Debug.LogWarning((object) $"Couldn't get constant value: {this.variableName.Value}, Variable type \"{this.storeValue.Type.ToString()}\" not implemented!");
          break;
      }
    }
    else
      Debug.LogWarning((object) $"Couldn't get constant value: {this.variableName.Value}, please ensure variableName and storeValue are not empty.");
    this.Finish();
  }
}
