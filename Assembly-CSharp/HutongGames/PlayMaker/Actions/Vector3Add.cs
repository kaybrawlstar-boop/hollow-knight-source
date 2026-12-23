// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Vector3Add
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[HutongGames.PlayMaker.Tooltip("Adds a value to Vector3 Variable.")]
public class Vector3Add : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector3 vector3Variable;
  [RequiredField]
  public FsmVector3 addVector;
  public bool everyFrame;
  public bool perSecond;

  public override void Reset()
  {
    this.vector3Variable = (FsmVector3) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.addVector = fsmVector3;
    this.everyFrame = false;
    this.perSecond = false;
  }

  public override void OnEnter()
  {
    this.DoVector3Add();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoVector3Add();

  private void DoVector3Add()
  {
    if (this.perSecond)
      this.vector3Variable.Value += this.addVector.Value * Time.deltaTime;
    else
      this.vector3Variable.Value += this.addVector.Value;
  }
}
