// Decompiled with JetBrains decompiler
// Type: GameCompletionScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using TMPro;
using UnityEngine;

#nullable disable
public class GameCompletionScreen : MonoBehaviour
{
  public TextMeshPro percentageNumber;
  public TextMeshPro playTimeNumber;
  private GameManager gm;

  private void Start()
  {
    this.gm = GameManager.instance;
    PlayerData playerData = this.gm.playerData;
    playerData.CountGameCompletion();
    SaveStats saveStats = new SaveStats(playerData.GetInt("maxHealthBase"), playerData.GetInt("geo"), playerData.GetVariable<MapZone>("mapZone"), playerData.GetFloat("playTime"), playerData.GetInt("MPReserveMax"), playerData.GetInt("permadeathMode"), playerData.GetBool("bossRushMode"), playerData.GetFloat("completionPercentage"), playerData.GetBool("unlockedCompletionRate"));
    this.percentageNumber.text = saveStats.GetCompletionPercentage();
    this.playTimeNumber.text = saveStats.GetPlaytimeHHMMSS();
  }
}
