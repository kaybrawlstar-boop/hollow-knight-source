// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmVarOverride
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmVarOverride
{
  public NamedVariable variable;
  public FsmVar fsmVar;
  public bool isEdited;

  public FsmVarOverride(FsmVarOverride source)
  {
    this.variable = new NamedVariable(source.variable.Name);
    this.fsmVar = new FsmVar(source.fsmVar);
    this.isEdited = source.isEdited;
  }

  public FsmVarOverride(NamedVariable namedVar)
  {
    this.variable = namedVar;
    this.fsmVar = new FsmVar((INamedVariable) this.variable);
    this.isEdited = false;
  }

  public void Apply(FsmVariables variables)
  {
    this.variable = variables.GetVariable(this.variable.Name);
    this.fsmVar.ApplyValueTo((INamedVariable) this.variable);
  }
}
