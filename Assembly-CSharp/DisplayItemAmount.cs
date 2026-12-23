// Decompiled with JetBrains decompiler
// Type: DisplayItemAmount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
public class DisplayItemAmount : MonoBehaviour
{
  public string playerDataInt;
  public TextMeshPro textObject;
  private PlayerData playerData;

  private void OnEnable()
  {
    if (this.playerData == null)
      this.playerData = PlayerData.instance;
    this.textObject.text = this.playerData.GetInt(this.playerDataInt).ToString();
  }
}
