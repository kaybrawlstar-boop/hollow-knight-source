// Decompiled with JetBrains decompiler
// Type: PlayMakerAnimatorMoveProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Animator))]
[RequireComponent(typeof (PlayMakerFSM))]
public class PlayMakerAnimatorMoveProxy : MonoBehaviour
{
  public bool applyRootMotion;

  public event Action OnAnimatorMoveEvent;

  private void Start()
  {
  }

  private void Update()
  {
  }

  private void OnAnimatorMove()
  {
    if (this.OnAnimatorMoveEvent == null)
      return;
    this.OnAnimatorMoveEvent();
  }
}
