// Decompiled with JetBrains decompiler
// Type: SaveConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class SaveConfig : ScriptableObject
{
  [SerializeField]
  public SaveConfig.SaveSet saveToUse;
  [SerializeField]
  public PlayerData defaultPlayerData;
  [SerializeField]
  public PlayerData testPlayerData;
  [SerializeField]
  public PlayerData fullPlayerData;

  public enum SaveSet
  {
    Default,
    Test,
    Full,
  }
}
