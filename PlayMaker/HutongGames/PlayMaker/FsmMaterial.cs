// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmMaterial
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmMaterial : FsmObject
{
  public override System.Type ObjectType => typeof (Material);

  public Material Value
  {
    get => base.Value as Material;
    set => this.Value = (UnityEngine.Object) value;
  }

  public FsmMaterial()
  {
  }

  public FsmMaterial(string name)
    : base(name)
  {
  }

  public FsmMaterial(FsmObject source)
    : base(source)
  {
  }

  public override NamedVariable Clone() => (NamedVariable) new FsmMaterial((FsmObject) this);

  public override VariableType VariableType => VariableType.Material;

  public override bool TestTypeConstraint(VariableType variableType, System.Type _objectType = null)
  {
    return variableType == VariableType.Unknown || variableType == VariableType.Material;
  }
}
