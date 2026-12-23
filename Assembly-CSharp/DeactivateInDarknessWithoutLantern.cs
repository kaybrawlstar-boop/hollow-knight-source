// Decompiled with JetBrains decompiler
// Type: DeactivateInDarknessWithoutLantern
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DeactivateInDarknessWithoutLantern : MonoBehaviour
{
  private GameManager gm;
  private PlayerData pd;
  private SceneManager sm;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.pd = this.gm.playerData;
    this.sm = this.gm.sm;
    if (this.sm.darknessLevel != 2 || this.pd.GetBool("hasLantern"))
      return;
    this.gameObject.SetActive(false);
  }
}
