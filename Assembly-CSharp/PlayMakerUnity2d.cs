// Decompiled with JetBrains decompiler
// Type: PlayMakerUnity2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class PlayMakerUnity2d : MonoBehaviour
{
  private static PlayMakerFSM fsmProxy;
  public static string PlayMakerUnity2dProxyName = "PlayMaker Unity 2D";
  private static FsmOwnerDefault goTarget;
  public static string OnCollisionEnter2DEvent = "COLLISION ENTER 2D";
  public static string OnCollisionExit2DEvent = "COLLISION EXIT 2D";
  public static string OnCollisionStay2DEvent = "COLLISION STAY 2D";
  public static string OnTriggerEnter2DEvent = "TRIGGER ENTER 2D";
  public static string OnTriggerExit2DEvent = "TRIGGER EXIT 2D";
  public static string OnTriggerStay2DEvent = "TRIGGER STAY 2D";
  private static Dictionary<Fsm, RaycastHit2D> lastRaycastHit2DInfoLUT;

  public static void RecordLastRaycastHitInfo(Fsm fsm, RaycastHit2D info)
  {
    if (PlayMakerUnity2d.lastRaycastHit2DInfoLUT == null)
      PlayMakerUnity2d.lastRaycastHit2DInfoLUT = new Dictionary<Fsm, RaycastHit2D>();
    PlayMakerUnity2d.lastRaycastHit2DInfoLUT[fsm] = info;
  }

  public static RaycastHit2D GetLastRaycastHitInfo(Fsm fsm)
  {
    if (PlayMakerUnity2d.lastRaycastHit2DInfoLUT != null)
      return PlayMakerUnity2d.lastRaycastHit2DInfoLUT[fsm];
    PlayMakerUnity2d.lastRaycastHit2DInfoLUT[fsm] = new RaycastHit2D();
    return PlayMakerUnity2d.lastRaycastHit2DInfoLUT[fsm];
  }

  private void Awake()
  {
    PlayMakerUnity2d.fsmProxy = this.GetComponent<PlayMakerFSM>();
    if ((Object) PlayMakerUnity2d.fsmProxy == (Object) null)
      Debug.LogError((object) "'PlayMaker Unity 2D' is missing.", (Object) this);
    PlayMakerUnity2d.goTarget = new FsmOwnerDefault();
    PlayMakerUnity2d.goTarget.GameObject = new FsmGameObject();
    PlayMakerUnity2d.goTarget.OwnerOption = OwnerDefaultOption.SpecifyGameObject;
    FsmEventTarget fsmEventTarget = new FsmEventTarget()
    {
      excludeSelf = (FsmBool) false,
      target = FsmEventTarget.EventTarget.GameObject,
      gameObject = PlayMakerUnity2d.goTarget,
      sendToChildren = (FsmBool) false
    };
  }

  private void OnLevelWasLoaded(int level)
  {
    if (PlayMakerUnity2d.lastRaycastHit2DInfoLUT == null)
      return;
    PlayMakerUnity2d.lastRaycastHit2DInfoLUT.Clear();
  }

  public static bool isAvailable() => (Object) PlayMakerUnity2d.fsmProxy != (Object) null;

  public static void ForwardEventToGameObject(GameObject target, string eventName)
  {
    PlayMakerUnity2d.goTarget.GameObject.Value = target;
    FsmEventTarget eventTarget = new FsmEventTarget();
    eventTarget.target = FsmEventTarget.EventTarget.GameObject;
    eventTarget.gameObject = PlayMakerUnity2d.goTarget;
    FsmEvent fsmEvent = new FsmEvent(eventName);
    PlayMakerUnity2d.fsmProxy.Fsm.Event(eventTarget, fsmEvent.Name);
  }

  public static void ForwardCollisionToCurrentState(
    GameObject target,
    PlayMakerUnity2d.Collision2DType type,
    Collision2D CollisionInfo)
  {
    foreach (PlayMakerFSM component in target.GetComponents<PlayMakerFSM>())
    {
      FsmState fsmState1 = (FsmState) null;
      foreach (FsmState fsmState2 in component.FsmStates)
      {
        if (fsmState2.Name.Equals(component.ActiveStateName))
        {
          fsmState1 = fsmState2;
          break;
        }
      }
      if (fsmState1 != null)
      {
        foreach (IFsmCollider2DStateAction action in fsmState1.Actions)
        {
          if (type == PlayMakerUnity2d.Collision2DType.OnCollisionEnter2D)
            action.DoCollisionEnter2D(CollisionInfo);
        }
      }
    }
  }

  public enum Collision2DType
  {
    OnCollisionEnter2D,
    OnCollisionStay2D,
    OnCollisionExit2D,
  }

  public enum Trigger2DType
  {
    OnTriggerEnter2D,
    OnTriggerStay2D,
    OnTriggerExit2D,
  }
}
