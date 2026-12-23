// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetBoxCollider2DSizeVector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Set the dimensions of the first BoxCollider 2D on object. Uses vector2s")]
public class SetBoxCollider2DSizeVector : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject1;
  public FsmVector2 size;
  public FsmVector2 offset;

  public override void Reset()
  {
    FsmVector2 fsmVector2_1 = new FsmVector2();
    fsmVector2_1.UseVariable = true;
    this.size = fsmVector2_1;
    FsmVector2 fsmVector2_2 = new FsmVector2();
    fsmVector2_2.UseVariable = true;
    this.offset = fsmVector2_2;
  }

  public void SetDimensions()
  {
    BoxCollider2D component = this.Fsm.GetOwnerDefaultTarget(this.gameObject1).GetComponent<BoxCollider2D>();
    if (!this.size.IsNone)
      component.size = this.size.Value;
    if (this.offset.IsNone)
      return;
    component.offset = this.offset.Value;
  }

  public override void OnEnter()
  {
    this.SetDimensions();
    this.Finish();
  }
}
