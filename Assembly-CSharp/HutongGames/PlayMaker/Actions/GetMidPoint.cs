// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMidPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Gets the mid point between two objects")]
public class GetMidPoint : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  public FsmGameObject target;
  [UIHint(UIHint.Variable)]
  public FsmVector3 midPoint;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.midPoint = (FsmVector3) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetPosition();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetPosition();

  private void DoGetPosition()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
    {
      Debug.Log((object) "lol");
    }
    else
    {
      Vector3 position1 = ownerDefaultTarget.transform.position;
      Vector3 position2 = this.target.Value.transform.position;
      this.midPoint.Value = new Vector3(position1.x + (float) (((double) position2.x - (double) position1.x) / 2.0), position1.y + (float) (((double) position2.y - (double) position1.y) / 2.0), position1.z + (float) (((double) position2.z - (double) position1.z) / 2.0));
    }
  }
}
