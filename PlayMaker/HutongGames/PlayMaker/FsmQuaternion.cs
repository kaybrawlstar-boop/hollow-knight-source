// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmQuaternion
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmQuaternion : NamedVariable
{
  [SerializeField]
  private Quaternion value;

  public Quaternion Value
  {
    get => this.value;
    set => this.value = value;
  }

  public override object RawValue
  {
    get => (object) this.value;
    set => this.value = (Quaternion) value;
  }

  public FsmQuaternion()
  {
  }

  public FsmQuaternion(string name)
    : base(name)
  {
  }

  public FsmQuaternion(FsmQuaternion source)
    : base((NamedVariable) source)
  {
    if (source == null)
      return;
    this.value = source.value;
  }

  public override NamedVariable Clone() => (NamedVariable) new FsmQuaternion(this);

  public override void Clear() => this.value = Quaternion.identity;

  public override VariableType VariableType => VariableType.Quaternion;

  public override string ToString() => this.value.eulerAngles.ToString();

  public static implicit operator FsmQuaternion(Quaternion value)
  {
    return new FsmQuaternion(string.Empty) { value = value };
  }
}
