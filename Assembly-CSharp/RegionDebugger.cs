// Decompiled with JetBrains decompiler
// Type: RegionDebugger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Collider2D))]
public class RegionDebugger : MonoBehaviour
{
  private void Start()
  {
    Debug.LogErrorFormat((Object) this, "Region debugger is exists in scene! These should be removed before release.");
  }
}
