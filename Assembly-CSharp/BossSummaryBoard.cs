// Decompiled with JetBrains decompiler
// Type: BossSummaryBoard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BossSummaryBoard : MonoBehaviour
{
  public List<BossStatue> bossStatues = new List<BossStatue>();
  [Space]
  public GameObject bossSummaryUI;
  private BossSummaryUI ui;

  private void Start()
  {
    if (!(bool) (Object) this.bossSummaryUI)
      return;
    GameObject gameObject = Object.Instantiate<GameObject>(this.bossSummaryUI);
    this.ui = gameObject.GetComponent<BossSummaryUI>();
    if ((bool) (Object) this.ui)
      this.ui.SetupUI(this.bossStatues);
    gameObject.SetActive(false);
  }

  public void Show()
  {
    if (!(bool) (Object) this.ui)
      return;
    this.ui.Show();
  }

  public void Hide()
  {
    if (!(bool) (Object) this.ui)
      return;
    this.ui.Hide();
  }
}
