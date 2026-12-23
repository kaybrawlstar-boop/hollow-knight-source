// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.NamedVariable
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class NamedVariable : INameable, INamedVariable, IComparable
{
  [SerializeField]
  private bool useVariable;
  [SerializeField]
  private string name;
  [SerializeField]
  private string tooltip = "";
  [SerializeField]
  private bool showInInspector;
  [SerializeField]
  private bool networkSync;
  [NonSerialized]
  protected object obj;

  public NamedVariable CastVariable
  {
    get => this.obj as NamedVariable;
    set => this.obj = (object) value;
  }

  public string Name
  {
    get => this.name;
    set => this.name = value;
  }

  public virtual VariableType VariableType
  {
    get => throw new Exception("VariableType not implemented: " + this.GetType().FullName);
  }

  public virtual System.Type ObjectType
  {
    get => (System.Type) null;
    set
    {
    }
  }

  public virtual VariableType TypeConstraint => this.VariableType;

  public virtual object RawValue
  {
    set => throw new NotImplementedException();
    get => throw new NotImplementedException();
  }

  public string Tooltip
  {
    get => this.tooltip;
    set => this.tooltip = value;
  }

  public bool UseVariable
  {
    get => this.useVariable;
    set => this.useVariable = value;
  }

  public bool ShowInInspector
  {
    get => this.showInInspector;
    set => this.showInInspector = value;
  }

  public bool NetworkSync
  {
    get => this.networkSync;
    set => this.networkSync = value;
  }

  public static bool IsNullOrNone(NamedVariable variable) => variable == null || variable.IsNone;

  public bool IsNone => this.useVariable && string.IsNullOrEmpty(this.name);

  public bool UsesVariable => this.useVariable && !string.IsNullOrEmpty(this.name);

  public NamedVariable()
  {
    this.name = "";
    this.tooltip = "";
  }

  public NamedVariable(string name)
  {
    this.name = name;
    if (string.IsNullOrEmpty(name))
      return;
    this.useVariable = true;
  }

  public NamedVariable(NamedVariable source)
  {
    if (source == null)
      return;
    this.useVariable = source.useVariable;
    this.name = source.name;
    this.showInInspector = source.showInInspector;
    this.tooltip = source.tooltip;
    this.networkSync = source.networkSync;
  }

  public virtual void Init()
  {
  }

  public virtual bool TestTypeConstraint(VariableType variableType, System.Type objectType = null)
  {
    return variableType == VariableType.Unknown || this.TypeConstraint == variableType;
  }

  public virtual void SafeAssign(object val) => throw new NotImplementedException();

  public virtual NamedVariable Clone() => throw new NotImplementedException();

  public string GetDisplayName() => string.IsNullOrEmpty(this.Name) ? "None" : this.Name;

  public virtual float ToFloat() => 0.0f;

  public virtual int ToInt() => 0;

  public virtual void Clear() => throw new NotImplementedException();

  public int CompareTo(object obj)
  {
    return !(obj is NamedVariable namedVariable) ? 0 : string.CompareOrdinal(this.name, namedVariable.name);
  }
}
