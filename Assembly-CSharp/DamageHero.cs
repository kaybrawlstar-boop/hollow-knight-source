// Decompiled with JetBrains decompiler
// Type: DamageHero
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DamageHero : MonoBehaviour
{
  public int damageDealt = 1;
  public int hazardType = 1;
  public bool shadowDashHazard;
  public bool resetOnEnable;
  private int? initialValue;

  private void OnEnable()
  {
    if (!this.resetOnEnable)
      return;
    if (!this.initialValue.HasValue)
      this.initialValue = new int?(this.damageDealt);
    else
      this.damageDealt = this.initialValue.Value;
  }
}
