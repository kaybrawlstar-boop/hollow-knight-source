// Decompiled with JetBrains decompiler
// Type: FSMUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class FSMUtility
{
  private const int FsmListPoolSizeMax = 20;
  private static List<List<PlayMakerFSM>> fsmListPool = new List<List<PlayMakerFSM>>();

  private static List<PlayMakerFSM> ObtainFsmList()
  {
    if (FSMUtility.fsmListPool.Count <= 0)
      return new List<PlayMakerFSM>();
    List<PlayMakerFSM> fsmList = FSMUtility.fsmListPool[FSMUtility.fsmListPool.Count - 1];
    FSMUtility.fsmListPool.RemoveAt(FSMUtility.fsmListPool.Count - 1);
    return fsmList;
  }

  private static void ReleaseFsmList(List<PlayMakerFSM> fsmList)
  {
    fsmList.Clear();
    if (FSMUtility.fsmListPool.Count >= 20)
      return;
    FSMUtility.fsmListPool.Add(fsmList);
  }

  public static bool ContainsFSM(GameObject go, string fsmName)
  {
    if ((Object) go == (Object) null)
      return false;
    List<PlayMakerFSM> fsmList = FSMUtility.ObtainFsmList();
    go.GetComponents<PlayMakerFSM>((List<PlayMakerFSM>) fsmList);
    bool flag = false;
    for (int index = 0; index < fsmList.Count; ++index)
    {
      if (fsmList[index].FsmName == fsmName)
      {
        flag = true;
        break;
      }
    }
    FSMUtility.ReleaseFsmList(fsmList);
    return flag;
  }

  public static PlayMakerFSM LocateFSM(GameObject go, string fsmName)
  {
    if ((Object) go == (Object) null)
      return (PlayMakerFSM) null;
    List<PlayMakerFSM> fsmList = FSMUtility.ObtainFsmList();
    go.GetComponents<PlayMakerFSM>((List<PlayMakerFSM>) fsmList);
    PlayMakerFSM playMakerFsm1 = (PlayMakerFSM) null;
    for (int index = 0; index < fsmList.Count; ++index)
    {
      PlayMakerFSM playMakerFsm2 = fsmList[index];
      if (playMakerFsm2.FsmName == fsmName)
      {
        playMakerFsm1 = playMakerFsm2;
        break;
      }
    }
    FSMUtility.ReleaseFsmList(fsmList);
    return playMakerFsm1;
  }

  public static PlayMakerFSM LocateMyFSM(this GameObject go, string fsmName)
  {
    return FSMUtility.LocateFSM(go, fsmName);
  }

  public static PlayMakerFSM GetFSM(GameObject go) => go.GetComponent<PlayMakerFSM>();

  public static void SendEventToGameObject(GameObject go, string eventName, bool isRecursive = false)
  {
    if (!((Object) go != (Object) null))
      return;
    FSMUtility.SendEventToGameObject(go, FsmEvent.FindEvent(eventName), isRecursive);
  }

  public static void SendEventToGameObject(GameObject go, FsmEvent ev, bool isRecursive = false)
  {
    if (!((Object) go != (Object) null))
      return;
    List<PlayMakerFSM> fsmList = FSMUtility.ObtainFsmList();
    go.GetComponents<PlayMakerFSM>((List<PlayMakerFSM>) fsmList);
    for (int index = 0; index < fsmList.Count; ++index)
      fsmList[index].Fsm.Event(ev);
    FSMUtility.ReleaseFsmList(fsmList);
    if (!isRecursive)
      return;
    Transform transform = go.transform;
    for (int index = 0; index < transform.childCount; ++index)
      FSMUtility.SendEventToGameObject(transform.GetChild(index).gameObject, ev, isRecursive);
  }

  public static GameObject GetSafe(this FsmOwnerDefault ownerDefault, FsmStateAction stateAction)
  {
    return ownerDefault.OwnerOption == OwnerDefaultOption.UseOwner ? stateAction.Owner : ownerDefault.GameObject.Value;
  }

  public static bool GetBool(PlayMakerFSM fsm, string variableName)
  {
    return fsm.FsmVariables.FindFsmBool(variableName).Value;
  }

  public static int GetInt(PlayMakerFSM fsm, string variableName)
  {
    return fsm.FsmVariables.FindFsmInt(variableName).Value;
  }

  public static float GetFloat(PlayMakerFSM fsm, string variableName)
  {
    return fsm.FsmVariables.FindFsmFloat(variableName).Value;
  }

  public static string GetString(PlayMakerFSM fsm, string variableName)
  {
    return fsm.FsmVariables.FindFsmString(variableName).Value;
  }

  public static Vector3 GetVector3(PlayMakerFSM fsm, string variableName)
  {
    return fsm.FsmVariables.FindFsmVector3(variableName).Value;
  }

  public static void SetBool(PlayMakerFSM fsm, string variableName, bool value)
  {
    fsm.FsmVariables.GetFsmBool(variableName).Value = value;
  }

  public static void SetInt(PlayMakerFSM fsm, string variableName, int value)
  {
    fsm.FsmVariables.GetFsmInt(variableName).Value = value;
  }

  public static void SetFloat(PlayMakerFSM fsm, string variableName, float value)
  {
    fsm.FsmVariables.GetFsmFloat(variableName).Value = value;
  }

  public static void SetString(PlayMakerFSM fsm, string variableName, string value)
  {
    fsm.FsmVariables.GetFsmString(variableName).Value = value;
  }

  public static PlayMakerFSM FindFSMWithPersistentBool(PlayMakerFSM[] fsmArray)
  {
    for (int index = 0; index < fsmArray.Length; ++index)
    {
      if (fsmArray[index].FsmVariables.FindFsmBool("Activated") != null)
        return fsmArray[index];
    }
    return (PlayMakerFSM) null;
  }

  public static PlayMakerFSM FindFSMWithPersistentInt(PlayMakerFSM[] fsmArray)
  {
    for (int index = 0; index < fsmArray.Length; ++index)
    {
      if (fsmArray[index].FsmVariables.FindFsmInt("Value") != null)
        return fsmArray[index];
    }
    return (PlayMakerFSM) null;
  }

  public abstract class CheckFsmStateAction : FsmStateAction
  {
    public FsmEvent trueEvent;
    public FsmEvent falseEvent;

    public abstract bool IsTrue { get; }

    public override void Reset()
    {
      this.trueEvent = (FsmEvent) null;
      this.falseEvent = (FsmEvent) null;
    }

    public override void OnEnter()
    {
      if (this.IsTrue)
        this.Fsm.Event(this.trueEvent);
      else
        this.Fsm.Event(this.falseEvent);
      this.Finish();
    }
  }

  public abstract class GetIntFsmStateAction : FsmStateAction
  {
    [UIHint(UIHint.Variable)]
    public FsmInt storeValue;

    public abstract int IntValue { get; }

    public override void Reset() => this.storeValue = (FsmInt) null;

    public override void OnEnter()
    {
      if (!this.storeValue.IsNone)
        this.storeValue.Value = this.IntValue;
      this.Finish();
    }
  }

  public abstract class SetBoolFsmStateAction : FsmStateAction
  {
    public FsmBool setValue;

    public abstract bool BoolValue { set; }

    public override void Reset() => this.setValue = (FsmBool) null;

    public override void OnEnter()
    {
      if (!this.setValue.IsNone)
        this.BoolValue = this.setValue.Value;
      this.Finish();
    }
  }
}
