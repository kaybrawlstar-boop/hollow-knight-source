// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmFloat
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmFloat : NamedVariable
{
  [SerializeField]
  private float value;

  public float Value
  {
    get => this.CastVariable == null ? this.value : this.CastVariable.ToFloat();
    set => this.value = value;
  }

  public override object RawValue
  {
    get => (object) this.value;
    set => this.value = (float) value;
  }

  public override void SafeAssign(object val)
  {
    if (val is float num1)
      this.value = num1;
    if (!(val is int num2))
      return;
    this.value = (float) num2;
  }

  public FsmFloat()
  {
  }

  public FsmFloat(string name)
    : base(name)
  {
  }

  public FsmFloat(FsmFloat source)
    : base((NamedVariable) source)
  {
    if (source == null)
      return;
    this.value = source.value;
  }

  public override NamedVariable Clone() => (NamedVariable) new FsmFloat(this);

  public override VariableType VariableType => VariableType.Float;

  public override string ToString() => this.Value.ToString();

  public override int ToInt() => (int) this.value;

  public override void Clear() => this.value = 0.0f;

  public static implicit operator FsmFloat(float value)
  {
    return new FsmFloat(string.Empty) { value = value };
  }
}
