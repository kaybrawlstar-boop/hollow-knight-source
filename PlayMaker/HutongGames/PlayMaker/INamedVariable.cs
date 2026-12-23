// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.INamedVariable
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

public interface INamedVariable
{
  string Name { get; }

  bool UseVariable { get; set; }

  bool UsesVariable { get; }

  bool NetworkSync { get; set; }

  bool IsNone { get; }

  string GetDisplayName();

  VariableType VariableType { get; }

  VariableType TypeConstraint { get; }

  Type ObjectType { get; set; }

  object RawValue { get; set; }

  bool TestTypeConstraint(VariableType variableType, Type objectType = null);

  void SafeAssign(object val);
}
