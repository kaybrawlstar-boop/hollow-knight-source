// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmVector2
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmVector2 : NamedVariable
{
  [SerializeField]
  private Vector2 value;

  public Vector2 Value
  {
    get => this.value;
    set => this.value = value;
  }

  public override object RawValue
  {
    get => (object) this.value;
    set => this.value = (Vector2) value;
  }

  public FsmVector2()
  {
  }

  public FsmVector2(string name)
    : base(name)
  {
  }

  public FsmVector2(FsmVector2 source)
    : base((NamedVariable) source)
  {
    if (source == null)
      return;
    this.value = source.value;
  }

  public override NamedVariable Clone() => (NamedVariable) new FsmVector2(this);

  public override void Clear() => this.value = new Vector2();

  public override VariableType VariableType => VariableType.Vector2;

  public override string ToString() => this.value.ToString();

  public static implicit operator FsmVector2(Vector2 value)
  {
    return new FsmVector2(string.Empty) { value = value };
  }
}
