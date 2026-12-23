// Decompiled with JetBrains decompiler
// Type: FSMActionReplacements
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class FSMActionReplacements
{
  public static void SetMaterialColor(Component me, Color color)
  {
    Renderer component = me.GetComponent<Renderer>();
    if (!((Object) component != (Object) null))
      return;
    component.material.color = color;
  }

  public static FSMActionReplacements.Directions CheckDirectionWithBrokenBehaviour(float angle)
  {
    if ((double) angle < 45.0)
      return FSMActionReplacements.Directions.Right;
    if ((double) angle < 135.0)
      return FSMActionReplacements.Directions.Up;
    if ((double) angle < 225.0)
      return FSMActionReplacements.Directions.Left;
    return (double) angle < 360.0 ? FSMActionReplacements.Directions.Down : FSMActionReplacements.Directions.Unknown;
  }

  public enum Directions
  {
    Right,
    Up,
    Left,
    Down,
    Unknown,
  }
}
