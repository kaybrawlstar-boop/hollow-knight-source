// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Vector3AddXYZ
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[HutongGames.PlayMaker.Tooltip("Adds a XYZ values to Vector3 Variable.")]
public class Vector3AddXYZ : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmVector3 vector3Variable;
  public FsmFloat addX;
  public FsmFloat addY;
  public FsmFloat addZ;
  public bool everyFrame;
  public bool perSecond;

  public override void Reset()
  {
    this.vector3Variable = (FsmVector3) null;
    this.addX = (FsmFloat) 0.0f;
    this.addY = (FsmFloat) 0.0f;
    this.addZ = (FsmFloat) 0.0f;
    this.everyFrame = false;
    this.perSecond = false;
  }

  public override void OnEnter()
  {
    this.DoVector3AddXYZ();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoVector3AddXYZ();

  private void DoVector3AddXYZ()
  {
    Vector3 vector3 = new Vector3(this.addX.Value, this.addY.Value, this.addZ.Value);
    if (this.perSecond)
      this.vector3Variable.Value += vector3 * Time.deltaTime;
    else
      this.vector3Variable.Value += vector3;
  }
}
