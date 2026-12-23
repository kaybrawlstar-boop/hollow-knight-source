// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.ActionTarget
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ActionTarget : Attribute
{
  private readonly Type objectType;
  private readonly string fieldName;
  private readonly bool allowPrefabs;

  public Type ObjectType => this.objectType;

  public string FieldName => this.fieldName;

  public bool AllowPrefabs => this.allowPrefabs;

  public ActionTarget(Type objectType, string fieldName = "", bool allowPrefabs = false)
  {
    this.objectType = objectType;
    this.fieldName = fieldName;
    this.allowPrefabs = allowPrefabs;
  }

  public bool IsSameAs(ActionTarget actionTarget)
  {
    return this.objectType == actionTarget.objectType && this.fieldName == actionTarget.fieldName;
  }

  public override string ToString()
  {
    return $"ActionTarget: {(this.objectType != null ? this.objectType.FullName : "null")} , {(!string.IsNullOrEmpty(this.fieldName) ? this.fieldName : "none")}";
  }
}
