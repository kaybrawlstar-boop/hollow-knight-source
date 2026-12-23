// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmTemplateControl
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmTemplateControl
{
  public FsmTemplate fsmTemplate;
  public FsmVarOverride[] fsmVarOverrides = new FsmVarOverride[0];
  [NonSerialized]
  private Fsm runFsm;

  public int ID { get; set; }

  public Fsm RunFsm
  {
    get => this.runFsm;
    private set => this.runFsm = value;
  }

  public FsmTemplateControl() => this.fsmVarOverrides = new FsmVarOverride[0];

  public FsmTemplateControl(FsmTemplateControl source)
  {
    this.fsmTemplate = source.fsmTemplate;
    this.fsmVarOverrides = FsmTemplateControl.CopyOverrides(source);
  }

  public void SetFsmTemplate(FsmTemplate template)
  {
    this.fsmTemplate = template;
    this.ClearOverrides();
    this.UpdateOverrides();
  }

  public Fsm InstantiateFsm()
  {
    this.RunFsm = new Fsm(this.fsmTemplate.fsm);
    this.ApplyOverrides(this.RunFsm);
    return this.RunFsm;
  }

  private static FsmVarOverride[] CopyOverrides(FsmTemplateControl source)
  {
    FsmVarOverride[] fsmVarOverrideArray = new FsmVarOverride[source.fsmVarOverrides.Length];
    for (int index = 0; index < source.fsmVarOverrides.Length; ++index)
      fsmVarOverrideArray[index] = new FsmVarOverride(source.fsmVarOverrides[index]);
    return fsmVarOverrideArray;
  }

  private void ClearOverrides() => this.fsmVarOverrides = new FsmVarOverride[0];

  public void UpdateOverrides()
  {
    if ((UnityEngine.Object) this.fsmTemplate != (UnityEngine.Object) null)
    {
      List<FsmVarOverride> fsmVarOverrideList1 = new List<FsmVarOverride>((IEnumerable<FsmVarOverride>) this.fsmVarOverrides);
      List<FsmVarOverride> fsmVarOverrideList2 = new List<FsmVarOverride>();
      foreach (NamedVariable allNamedVariable in this.fsmTemplate.fsm.Variables.GetAllNamedVariables())
      {
        NamedVariable namedVariable = allNamedVariable;
        if (namedVariable.ShowInInspector)
        {
          FsmVarOverride fsmVarOverride = fsmVarOverrideList1.Find((Predicate<FsmVarOverride>) (o => o.variable.Name == namedVariable.Name));
          fsmVarOverrideList2.Add(fsmVarOverride ?? new FsmVarOverride(namedVariable));
        }
      }
      this.fsmVarOverrides = fsmVarOverrideList2.ToArray();
    }
    else
      this.fsmVarOverrides = new FsmVarOverride[0];
  }

  public void UpdateValues()
  {
    foreach (FsmVarOverride fsmVarOverride in this.fsmVarOverrides)
      fsmVarOverride.fsmVar.UpdateValue();
  }

  public void ApplyOverrides(Fsm overrideFsm)
  {
    foreach (FsmVarOverride fsmVarOverride in this.fsmVarOverrides)
      fsmVarOverride.Apply(overrideFsm.Variables);
  }
}
