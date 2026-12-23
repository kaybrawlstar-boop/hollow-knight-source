// Decompiled with JetBrains decompiler
// Type: SendEnemyMessageTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class SendEnemyMessageTrigger : MonoBehaviour
{
  [UnityEngine.Tooltip("If there is an enemy_message FSM on this gameobject, this value will be gotten from it.")]
  public string eventName = "";
  private List<GameObject> enteredEnemies = new List<GameObject>();

  private void Start()
  {
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(this.gameObject, "enemy_message");
    if (!((Object) fsmOnGameObject != (Object) null))
      return;
    FsmString fsmString = fsmOnGameObject.FsmVariables.FindFsmString("Event");
    if (fsmString != null)
      this.eventName = fsmString.Value;
    fsmOnGameObject.enabled = false;
  }

  private void FixedUpdate() => this.enteredEnemies.Clear();

  private void OnTriggerStay2D(Collider2D collision)
  {
    GameObject gameObject = collision.attachedRigidbody.gameObject;
    if (this.enteredEnemies.Contains(gameObject))
      return;
    this.enteredEnemies.Add(gameObject);
    this.SendEvent(collision.gameObject);
  }

  private void SendEvent(GameObject obj)
  {
    if (!(this.eventName != ""))
      return;
    FSMUtility.SendEventToGameObject(obj, this.eventName);
    if (string.IsNullOrEmpty(this.eventName))
      return;
    switch (this.eventName)
    {
      case "GO LEFT":
        SendEnemyMessageTrigger.SendWalkerGoInDirection(obj, -1);
        break;
      case "GO RIGHT":
        SendEnemyMessageTrigger.SendWalkerGoInDirection(obj, 1);
        break;
    }
  }

  private static void SendWalkerGoInDirection(GameObject target, int facing)
  {
    Walker component = target.GetComponent<Walker>();
    if (!((Object) component != (Object) null))
      return;
    component.RecieveGoMessage(facing);
  }
}
