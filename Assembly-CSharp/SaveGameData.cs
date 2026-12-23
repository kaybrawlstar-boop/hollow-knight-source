// Decompiled with JetBrains decompiler
// Type: SaveGameData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
[Serializable]
public class SaveGameData
{
  public PlayerData playerData;
  public SceneData sceneData;

  public SaveGameData(PlayerData playerData, SceneData sceneData)
  {
    this.playerData = playerData;
    this.sceneData = sceneData;
  }
}
