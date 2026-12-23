// Decompiled with JetBrains decompiler
// Type: FireGrimmBall
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class FireGrimmBall : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject storedObject;
  public FsmFloat tweenY;
  public FsmFloat force;

  public override void Reset()
  {
    this.storedObject = (FsmGameObject) null;
    this.tweenY = (FsmFloat) null;
    this.force = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) this.storedObject.Value)
    {
      GrimmballControl component = this.storedObject.Value.GetComponent<GrimmballControl>();
      if ((bool) (Object) component)
      {
        component.TweenY = this.tweenY.Value;
        component.Force = this.force.Value;
        component.Fire();
      }
    }
    this.Finish();
  }
}
