// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendEventByScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.StateMachine)]
[HutongGames.PlayMaker.Tooltip("Gets the Scale of a Game Object sends an event based on positivity or negativity of x/y value")]
public class SendEventByScale : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Where to send the event.")]
  public FsmEventTarget eventTarget;
  [HutongGames.PlayMaker.Tooltip("If false, check Y scale")]
  public bool xScale;
  public FsmEvent positiveEvent;
  public FsmEvent negativeEvent;
  public Space space;

  public override void Reset()
  {
    this.xScale = true;
    this.gameObject = (FsmOwnerDefault) null;
    this.space = Space.World;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    Vector3 vector3 = this.space == Space.World ? ownerDefaultTarget.transform.lossyScale : ownerDefaultTarget.transform.localScale;
    if ((!this.xScale ? (double) vector3.y : (double) vector3.x) > 0.0)
      this.Fsm.Event(this.eventTarget, this.positiveEvent);
    else
      this.Fsm.Event(this.eventTarget, this.negativeEvent);
    this.Finish();
  }
}
