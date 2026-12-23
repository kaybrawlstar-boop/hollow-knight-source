// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetBoxCollider2DSize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Set the dimensions of the first BoxCollider 2D on object")]
public class SetBoxCollider2DSize : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject1;
  public FsmFloat width;
  public FsmFloat height;
  public FsmFloat offsetX;
  public FsmFloat offsetY;

  public override void Reset()
  {
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.width = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.height = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.offsetX = fsmFloat3;
    FsmFloat fsmFloat4 = new FsmFloat();
    fsmFloat4.UseVariable = true;
    this.offsetY = fsmFloat4;
  }

  public void SetDimensions()
  {
    BoxCollider2D component = this.Fsm.GetOwnerDefaultTarget(this.gameObject1).GetComponent<BoxCollider2D>();
    Vector2 size = component.size;
    if (!this.width.IsNone)
      size.x = this.width.Value;
    if (!this.height.IsNone)
      size.y = this.height.Value;
    if (!this.offsetX.IsNone)
      component.offset = (Vector2) new Vector3(this.offsetX.Value, component.offset.y);
    if (!this.offsetY.IsNone)
      component.offset = (Vector2) new Vector3(component.offset.x, this.offsetY.Value);
    component.size = size;
  }

  public override void OnEnter()
  {
    this.SetDimensions();
    this.Finish();
  }
}
