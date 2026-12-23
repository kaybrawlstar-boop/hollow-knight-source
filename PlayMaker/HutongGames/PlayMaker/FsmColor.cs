// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmColor
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmColor : NamedVariable
{
  [SerializeField]
  private Color value = Color.black;

  public Color Value
  {
    get => this.value;
    set => this.value = value;
  }

  public override object RawValue
  {
    get => (object) this.value;
    set => this.value = (Color) value;
  }

  public FsmColor()
  {
  }

  public FsmColor(string name)
    : base(name)
  {
  }

  public FsmColor(FsmColor source)
    : base((NamedVariable) source)
  {
    if (source == null)
      return;
    this.value = source.value;
  }

  public override NamedVariable Clone() => (NamedVariable) new FsmColor(this);

  public override void Clear() => this.value = Color.white;

  public override VariableType VariableType => VariableType.Color;

  public override string ToString() => this.value.ToString();

  public static implicit operator FsmColor(Color value)
  {
    return new FsmColor(string.Empty) { value = value };
  }
}
