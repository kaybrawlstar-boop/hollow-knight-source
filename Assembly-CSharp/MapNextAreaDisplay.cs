// Decompiled with JetBrains decompiler
// Type: MapNextAreaDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class MapNextAreaDisplay : MonoBehaviour
{
  public GameMap gameMap;
  public string visitedString;
  private PlayerData pd;
  private bool activated = true;
  private bool areaVisited;

  private void OnEnable()
  {
    if (this.pd == null)
      this.pd = GameManager.instance.playerData;
    if (this.visitedString == "")
      this.areaVisited = true;
    if (!this.areaVisited)
      this.areaVisited = this.pd.GetBool(this.visitedString);
    if (this.activated)
    {
      if (this.areaVisited && this.gameMap.displayNextArea)
        return;
      this.DeactivateChildren();
    }
    else
    {
      if (!this.areaVisited || !this.gameMap.displayNextArea)
        return;
      this.ActivateChildren();
    }
  }

  private void ActivateChildren()
  {
    IEnumerator enumerator = (IEnumerator) this.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
      {
        ((Component) enumerator.Current).gameObject.SetActive(true);
        this.activated = true;
      }
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
  }

  private void DeactivateChildren()
  {
    IEnumerator enumerator = (IEnumerator) this.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
      {
        ((Component) enumerator.Current).gameObject.SetActive(false);
        this.activated = false;
      }
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
  }
}
