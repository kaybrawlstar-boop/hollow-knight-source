// Decompiled with JetBrains decompiler
// Type: BossDoorCompletionStates
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Reflection;
using UnityEngine;

#nullable disable
public class BossDoorCompletionStates : MonoBehaviour
{
  public BossDoorCompletionStates.CompletionState[] completionStates;
  [Space]
  [Tooltip("OPTIONAL - using an int, will ensure each state is seen at least once. (Requires a 2D trigger on this GameObject)")]
  public string stateSeenPlayerData;
  private int completedIndex;

  private void Start()
  {
    this.completedIndex = 0;
    foreach (FieldInfo field in typeof (PlayerData).GetFields())
    {
      if (field.FieldType == typeof (BossSequenceDoor.Completion) && ((BossSequenceDoor.Completion) field.GetValue((object) GameManager.instance.playerData)).completed)
        ++this.completedIndex;
    }
    if (!string.IsNullOrEmpty(this.stateSeenPlayerData))
    {
      int num = GameManager.instance.GetPlayerDataInt(this.stateSeenPlayerData) + 1;
      if (this.completedIndex > num)
        this.completedIndex = num;
    }
    if (this.completedIndex >= this.completionStates.Length)
      this.completedIndex = this.completionStates.Length - 1;
    for (int index = 0; index < this.completionStates.Length; ++index)
    {
      if ((bool) (UnityEngine.Object) this.completionStates[index].stateObject)
        this.completionStates[index].stateObject.SetActive(false);
    }
    BossDoorCompletionStates.CompletionState completionState = this.completionStates[this.completedIndex];
    if (!(bool) (UnityEngine.Object) completionState.stateObject)
      return;
    completionState.stateObject.SetActive(true);
    if (string.IsNullOrEmpty(completionState.sendEvent))
      return;
    FSMUtility.SendEventToGameObject(completionState.stateObject, completionState.sendEvent);
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (string.IsNullOrEmpty(this.stateSeenPlayerData))
      return;
    GameManager.instance.SetPlayerDataInt(this.stateSeenPlayerData, this.completedIndex);
  }

  [Serializable]
  public class CompletionState
  {
    public GameObject stateObject;
    public string sendEvent;
  }
}
