// Decompiled with JetBrains decompiler
// Type: CaptureAnimationEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CaptureAnimationEvent : MonoBehaviour
{
  private PlayerData playerData;

  private void Start() => this.playerData = PlayerData.instance;

  public void SetPlayerDataBoolTrue(string boolName) => this.playerData.SetBool(boolName, true);

  public void SetPlayerDataBoolFalse(string boolName) => this.playerData.SetBool(boolName, false);

  public void IncrementPlayerDataInt(string intName) => this.playerData.IncrementInt(intName);

  public void DecrementPlayerDataInt(string intName) => this.playerData.DecrementInt(intName);

  public bool GetPlayerDataBool(string boolName) => this.playerData.GetBool(boolName);

  public int GetPlayerDataInt(string intName) => this.playerData.GetInt(intName);

  public float GetPlayerDataFloat(string floatName) => this.playerData.GetFloat(floatName);

  public string GetPlayerDataString(string stringName) => this.playerData.GetString(stringName);

  public void EquipCharm(int charmNum) => this.playerData.EquipCharm(charmNum);

  public void UnequipCharm(int charmNum) => this.playerData.UnequipCharm(charmNum);

  public void UpdateBlueHealth() => this.playerData.UpdateBlueHealth();
}
