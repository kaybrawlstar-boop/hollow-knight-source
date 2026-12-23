// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Vector3ClampMagnitude
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[HutongGames.PlayMaker.Tooltip("Clamps the Magnitude of Vector3 Variable.")]
public class Vector3ClampMagnitude : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector3 vector3Variable;
  [RequiredField]
  public FsmFloat maxLength;
  public bool everyFrame;

  public override void Reset()
  {
    this.vector3Variable = (FsmVector3) null;
    this.maxLength = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoVector3ClampMagnitude();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoVector3ClampMagnitude();

  private void DoVector3ClampMagnitude()
  {
    this.vector3Variable.Value = Vector3.ClampMagnitude(this.vector3Variable.Value, this.maxLength.Value);
  }
}
