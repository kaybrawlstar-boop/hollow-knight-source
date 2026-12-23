// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Ecosystem.Utils.PlayMakerEventTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Ecosystem.Utils;

[Serializable]
public class PlayMakerEventTarget
{
  public ProxyEventTarget eventTarget;
  public GameObject gameObject;
  public bool includeChildren = true;
  public PlayMakerFSM fsmComponent;

  public PlayMakerEventTarget()
  {
  }

  public PlayMakerEventTarget(bool includeChildren = true)
  {
    this.includeChildren = includeChildren;
  }

  public PlayMakerEventTarget(ProxyEventTarget evenTarget, bool includeChildren = true)
  {
    this.eventTarget = evenTarget;
    this.includeChildren = includeChildren;
  }
}
