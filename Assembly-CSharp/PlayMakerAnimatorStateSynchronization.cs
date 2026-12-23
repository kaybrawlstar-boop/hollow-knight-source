// Decompiled with JetBrains decompiler
// Type: PlayMakerAnimatorStateSynchronization
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
public class PlayMakerAnimatorStateSynchronization : MonoBehaviour
{
  public int LayerIndex;
  public PlayMakerFSM Fsm;
  public bool EveryFrame = true;
  public bool debug;
  private Animator animator;
  private int lastState;
  private int lastTransition;
  private Dictionary<int, FsmState> fsmStateLUT;

  private void Start()
  {
    this.animator = this.GetComponent<Animator>();
    if (!((Object) this.Fsm != (Object) null))
      return;
    string layerName = this.animator.GetLayerName(this.LayerIndex);
    this.fsmStateLUT = new Dictionary<int, FsmState>();
    foreach (FsmState state in this.Fsm.Fsm.States)
    {
      string name = state.Name;
      this.RegisterHash(state.Name, state);
      string str = layerName + ".";
      if (!name.StartsWith(str))
        this.RegisterHash($"{layerName}.{state.Name}", state);
    }
  }

  private void RegisterHash(string key, FsmState state)
  {
    int hash = Animator.StringToHash(key);
    this.fsmStateLUT.Add(hash, state);
    if (!this.debug)
      return;
    Debug.Log((object) $"registered {key} ->{hash.ToString()}");
  }

  private void Update()
  {
    if (!this.EveryFrame)
      return;
    this.Synchronize();
  }

  public void Synchronize()
  {
    if ((Object) this.animator == (Object) null || (Object) this.Fsm == (Object) null)
      return;
    bool flag = false;
    if (this.animator.IsInTransition(this.LayerIndex))
    {
      int nameHash = this.animator.GetAnimatorTransitionInfo(this.LayerIndex).nameHash;
      int userNameHash = this.animator.GetAnimatorTransitionInfo(this.LayerIndex).userNameHash;
      if (this.lastTransition != nameHash)
      {
        if (this.debug)
          Debug.Log((object) "is in transition");
        if (this.fsmStateLUT.ContainsKey(userNameHash))
        {
          FsmState state = this.fsmStateLUT[userNameHash];
          if (this.Fsm.Fsm.ActiveState != state)
          {
            this.SwitchState(this.Fsm.Fsm, state);
            flag = true;
          }
        }
        if (!flag && this.fsmStateLUT.ContainsKey(nameHash))
        {
          FsmState state = this.fsmStateLUT[nameHash];
          if (this.Fsm.Fsm.ActiveState != state)
          {
            this.SwitchState(this.Fsm.Fsm, state);
            flag = true;
          }
        }
        if (!flag && this.debug)
          Debug.LogWarning((object) ("Fsm is missing animator transition name or username for hash:" + nameHash.ToString()));
        this.lastTransition = nameHash;
      }
    }
    if (flag)
      return;
    int nameHash1 = this.animator.GetCurrentAnimatorStateInfo(this.LayerIndex).nameHash;
    if (this.lastState == nameHash1)
      return;
    if (this.debug)
      Debug.Log((object) "Net state switch");
    if (this.fsmStateLUT.ContainsKey(nameHash1))
    {
      FsmState state = this.fsmStateLUT[nameHash1];
      if (this.Fsm.Fsm.ActiveState != state)
        this.SwitchState(this.Fsm.Fsm, state);
    }
    else if (this.debug)
      Debug.LogWarning((object) ("Fsm is missing animator state hash:" + nameHash1.ToString()));
    this.lastState = nameHash1;
  }

  private void SwitchState(HutongGames.PlayMaker.Fsm fsm, FsmState state)
  {
    MethodInfo method = ((object) fsm).GetType().GetMethod(nameof (SwitchState), BindingFlags.Instance | BindingFlags.NonPublic);
    if (!(method != (MethodInfo) null))
      return;
    method.Invoke((object) fsm, new object[1]
    {
      (object) state
    });
  }
}
