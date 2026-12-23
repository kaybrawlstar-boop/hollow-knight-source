// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FloatAddV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("Adds a value to a Float Variable.")]
public class FloatAddV2 : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Float variable to add to.")]
  public FsmFloat floatVariable;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Amount to add.")]
  public FsmFloat add;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;
  [HutongGames.PlayMaker.Tooltip("Used with Every Frame. Adds the value over one second to make the operation frame rate independent.")]
  public bool perSecond;
  public bool fixedUpdate;
  [UIHint(UIHint.Variable)]
  public FsmBool activeBool;

  public override void Reset()
  {
    this.floatVariable = (FsmFloat) null;
    this.add = (FsmFloat) null;
    this.everyFrame = false;
    this.perSecond = false;
    this.fixedUpdate = false;
    this.activeBool = (FsmBool) false;
  }

  public override void Awake()
  {
    if (!this.fixedUpdate)
      return;
    this.Fsm.HandleFixedUpdate = true;
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.DoFloatAdd();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.fixedUpdate)
      return;
    this.DoFloatAdd();
  }

  public override void OnFixedUpdate()
  {
    if (!this.fixedUpdate)
      return;
    this.DoFloatAdd();
  }

  private void DoFloatAdd()
  {
    if (!this.activeBool.IsNone && !this.activeBool.Value)
      return;
    if (!this.perSecond)
      this.floatVariable.Value += this.add.Value;
    else
      this.floatVariable.Value += this.add.Value * Time.deltaTime;
  }
}
