// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConstrainMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Limits the distance the object can move in X/Y per update. Used to stop Climbers/Laser bugs etc from going into space when framerate dips")]
public class ConstrainMovement : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to constrain.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Max difference in x pos allowed per update")]
  public FsmFloat xConstrain;
  [HutongGames.PlayMaker.Tooltip("Max difference in y pos allowed per update")]
  public FsmFloat yConstrain;
  private float xPrev;
  private float yPrev;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.xConstrain = new FsmFloat();
    this.yConstrain = new FsmFloat();
    this.xPrev = 0.0f;
    this.yPrev = 0.0f;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.xPrev = ownerDefaultTarget.transform.position.x;
    this.yPrev = ownerDefaultTarget.transform.position.y;
  }

  public override void OnUpdate()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    float x = ownerDefaultTarget.transform.position.x;
    float y = ownerDefaultTarget.transform.position.y;
    if ((double) x > (double) this.xPrev + (double) this.xConstrain.Value)
      x = this.xPrev + this.xConstrain.Value;
    else if ((double) x < (double) this.xPrev - (double) this.xConstrain.Value)
      x = this.xPrev - this.xConstrain.Value;
    if ((double) y > (double) this.yPrev + (double) this.yConstrain.Value)
      y = this.yPrev + this.yConstrain.Value;
    else if ((double) y < (double) this.yPrev - (double) this.yConstrain.Value)
      y = this.yPrev - this.yConstrain.Value;
    ownerDefaultTarget.transform.position = new Vector3(x, y, ownerDefaultTarget.transform.position.z);
    this.xPrev = ownerDefaultTarget.transform.position.x;
    this.yPrev = ownerDefaultTarget.transform.position.y;
  }

  public override void OnLateUpdate()
  {
  }
}
