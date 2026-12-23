// Decompiled with JetBrains decompiler
// Type: PlayMakerUnity2DProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using Modding;
using UnityEngine;

#nullable disable
public class PlayMakerUnity2DProxy : MonoBehaviour
{
  public bool debug;
  [HideInInspector]
  public bool HandleCollisionEnter2D;
  [HideInInspector]
  public bool HandleCollisionExit2D;
  [HideInInspector]
  public bool HandleCollisionStay2D;
  [HideInInspector]
  public bool HandleTriggerEnter2D;
  [HideInInspector]
  public bool HandleTriggerExit2D;
  [HideInInspector]
  public bool HandleTriggerStay2D;
  [HideInInspector]
  public Collision2D lastCollision2DInfo;
  [HideInInspector]
  public Collider2D lastTrigger2DInfo;
  private PlayMakerUnity2DProxy.OnCollisionEnter2dDelegate OnCollisionEnter2dDelegates;
  private PlayMakerUnity2DProxy.OnCollisionStay2dDelegate OnCollisionStay2dDelegates;
  private PlayMakerUnity2DProxy.OnCollisionExit2dDelegate OnCollisionExit2dDelegates;
  private PlayMakerUnity2DProxy.OnTriggerEnter2dDelegate OnTriggerEnter2dDelegates;
  private PlayMakerUnity2DProxy.OnTriggerStay2dDelegate OnTriggerStay2dDelegates;
  private PlayMakerUnity2DProxy.OnTriggerExit2dDelegate OnTriggerExit2dDelegates;

  public void AddOnCollisionEnter2dDelegate(
    PlayMakerUnity2DProxy.OnCollisionEnter2dDelegate del)
  {
    this.OnCollisionEnter2dDelegates += del;
  }

  public void RemoveOnCollisionEnter2dDelegate(
    PlayMakerUnity2DProxy.OnCollisionEnter2dDelegate del)
  {
    this.OnCollisionEnter2dDelegates -= del;
  }

  public void AddOnCollisionStay2dDelegate(
    PlayMakerUnity2DProxy.OnCollisionStay2dDelegate del)
  {
    this.OnCollisionStay2dDelegates += del;
  }

  public void RemoveOnCollisionStay2dDelegate(
    PlayMakerUnity2DProxy.OnCollisionStay2dDelegate del)
  {
    this.OnCollisionStay2dDelegates -= del;
  }

  public void AddOnCollisionExit2dDelegate(
    PlayMakerUnity2DProxy.OnCollisionExit2dDelegate del)
  {
    this.OnCollisionExit2dDelegates += del;
  }

  public void RemoveOnCollisionExit2dDelegate(
    PlayMakerUnity2DProxy.OnCollisionExit2dDelegate del)
  {
    this.OnCollisionExit2dDelegates -= del;
  }

  public void AddOnTriggerEnter2dDelegate(PlayMakerUnity2DProxy.OnTriggerEnter2dDelegate del)
  {
    this.OnTriggerEnter2dDelegates += del;
  }

  public void RemoveOnTriggerEnter2dDelegate(PlayMakerUnity2DProxy.OnTriggerEnter2dDelegate del)
  {
    this.OnTriggerEnter2dDelegates -= del;
  }

  public void AddOnTriggerStay2dDelegate(PlayMakerUnity2DProxy.OnTriggerStay2dDelegate del)
  {
    this.OnTriggerStay2dDelegates += del;
  }

  public void RemoveOnTriggerStay2dDelegate(PlayMakerUnity2DProxy.OnTriggerStay2dDelegate del)
  {
    this.OnTriggerStay2dDelegates -= del;
  }

  public void AddOnTriggerExit2dDelegate(PlayMakerUnity2DProxy.OnTriggerExit2dDelegate del)
  {
    this.OnTriggerExit2dDelegates += del;
  }

  public void RemoveOnTriggerExit2dDelegate(PlayMakerUnity2DProxy.OnTriggerExit2dDelegate del)
  {
    this.OnTriggerExit2dDelegates -= del;
  }

  [ContextMenu("Help")]
  public void help() => Application.OpenURL("https://hutonggames.fogbugz.com/default.asp?W1150");

  public void Start()
  {
    if (!PlayMakerUnity2d.isAvailable())
    {
      Debug.LogError((object) "PlayMakerUnity2DProxy requires the 'PlayMaker Unity 2D' Prefab in the Scene.\nUse the menu 'PlayMaker/Addons/Unity 2D/Components/Add PlayMakerUnity2D to Scene' to correct the situation", (Object) this);
      this.enabled = false;
    }
    else
    {
      ModHooks.OnColliderCreate(this.gameObject);
      this.RefreshImplementation();
    }
  }

  public void RefreshImplementation() => this.CheckGameObjectEventsImplementation();

  private void OnCollisionEnter2D(Collision2D coll)
  {
    if (this.HandleCollisionEnter2D)
    {
      this.lastCollision2DInfo = coll;
      PlayMakerUnity2d.ForwardEventToGameObject(this.gameObject, PlayMakerUnity2d.OnCollisionEnter2DEvent);
    }
    if (this.OnCollisionEnter2dDelegates == null)
      return;
    this.OnCollisionEnter2dDelegates(coll);
  }

  private void OnCollisionStay2D(Collision2D coll)
  {
    if (this.debug)
      Debug.Log((object) ("OnCollisionStay2D " + this.HandleCollisionStay2D.ToString()), (Object) this.gameObject);
    if (this.HandleCollisionStay2D)
    {
      this.lastCollision2DInfo = coll;
      PlayMakerUnity2d.ForwardEventToGameObject(this.gameObject, PlayMakerUnity2d.OnCollisionStay2DEvent);
    }
    if (this.OnCollisionStay2dDelegates == null)
      return;
    this.OnCollisionStay2dDelegates(coll);
  }

  private void OnCollisionExit2D(Collision2D coll)
  {
    if (this.debug)
      Debug.Log((object) ("OnCollisionExit2D " + this.HandleCollisionExit2D.ToString()), (Object) this.gameObject);
    if (this.HandleCollisionExit2D)
    {
      this.lastCollision2DInfo = coll;
      PlayMakerUnity2d.ForwardEventToGameObject(this.gameObject, PlayMakerUnity2d.OnCollisionExit2DEvent);
    }
    if (this.OnCollisionExit2dDelegates == null)
      return;
    this.OnCollisionExit2dDelegates(coll);
  }

  private void OnTriggerEnter2D(Collider2D coll)
  {
    if (this.debug)
      Debug.Log((object) $"{this.gameObject.name} OnTriggerEnter2D {coll.gameObject.name}", (Object) this.gameObject);
    if (this.HandleTriggerEnter2D)
    {
      this.lastTrigger2DInfo = coll;
      PlayMakerUnity2d.ForwardEventToGameObject(this.gameObject, PlayMakerUnity2d.OnTriggerEnter2DEvent);
    }
    if (this.OnTriggerEnter2dDelegates == null)
      return;
    this.OnTriggerEnter2dDelegates(coll);
  }

  private void OnTriggerStay2D(Collider2D coll)
  {
    if (this.debug)
      Debug.Log((object) $"{this.gameObject.name} OnTriggerStay2D {coll.gameObject.name}", (Object) this.gameObject);
    if (this.HandleTriggerStay2D)
    {
      this.lastTrigger2DInfo = coll;
      PlayMakerUnity2d.ForwardEventToGameObject(this.gameObject, PlayMakerUnity2d.OnTriggerStay2DEvent);
    }
    if (this.OnTriggerStay2dDelegates == null)
      return;
    this.OnTriggerStay2dDelegates(coll);
  }

  private void OnTriggerExit2D(Collider2D coll)
  {
    if (this.debug)
      Debug.Log((object) $"{this.gameObject.name} OnTriggerExit2D {coll.gameObject.name}", (Object) this.gameObject);
    if (this.HandleTriggerExit2D)
    {
      this.lastTrigger2DInfo = coll;
      PlayMakerUnity2d.ForwardEventToGameObject(this.gameObject, PlayMakerUnity2d.OnTriggerExit2DEvent);
    }
    if (this.OnTriggerExit2dDelegates == null)
      return;
    this.OnTriggerExit2dDelegates(coll);
  }

  private void CheckGameObjectEventsImplementation()
  {
    foreach (PlayMakerFSM component in this.GetComponents<PlayMakerFSM>())
      this.CheckFsmEventsImplementation(component);
  }

  private void CheckFsmEventsImplementation(PlayMakerFSM fsm)
  {
    foreach (FsmTransition globalTransition in fsm.FsmGlobalTransitions)
      this.CheckTransition(globalTransition.EventName);
    foreach (FsmState fsmState in fsm.FsmStates)
    {
      foreach (FsmTransition transition in fsmState.Transitions)
        this.CheckTransition(transition.EventName);
    }
  }

  private void CheckTransition(string transitionName)
  {
    if (transitionName.Equals(PlayMakerUnity2d.OnCollisionEnter2DEvent))
      this.HandleCollisionEnter2D = true;
    if (transitionName.Equals(PlayMakerUnity2d.OnCollisionExit2DEvent))
      this.HandleCollisionExit2D = true;
    if (transitionName.Equals(PlayMakerUnity2d.OnCollisionStay2DEvent))
      this.HandleCollisionStay2D = true;
    if (transitionName.Equals(PlayMakerUnity2d.OnTriggerEnter2DEvent))
      this.HandleTriggerEnter2D = true;
    if (transitionName.Equals(PlayMakerUnity2d.OnTriggerExit2DEvent))
      this.HandleTriggerExit2D = true;
    if (!transitionName.Equals(PlayMakerUnity2d.OnTriggerStay2DEvent))
      return;
    this.HandleTriggerStay2D = true;
  }

  public void orig_Start()
  {
    if (!PlayMakerUnity2d.isAvailable())
    {
      Debug.LogError((object) "PlayMakerUnity2DProxy requires the 'PlayMaker Unity 2D' Prefab in the Scene.\nUse the menu 'PlayMaker/Addons/Unity 2D/Components/Add PlayMakerUnity2D to Scene' to correct the situation", (Object) this);
      this.enabled = false;
    }
    else
      this.RefreshImplementation();
  }

  public delegate void OnCollisionEnter2dDelegate(Collision2D collisionInfo);

  public delegate void OnCollisionStay2dDelegate(Collision2D collisionInfo);

  public delegate void OnCollisionExit2dDelegate(Collision2D collisionInfo);

  public delegate void OnTriggerEnter2dDelegate(Collider2D collisionInfo);

  public delegate void OnTriggerStay2dDelegate(Collider2D collisionInfo);

  public delegate void OnTriggerExit2dDelegate(Collider2D collisionInfo);
}
