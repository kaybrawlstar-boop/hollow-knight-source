// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.iTweenPause
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("iTween")]
[HutongGames.PlayMaker.Tooltip("Pause an iTween action.")]
public class iTweenPause : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  public iTweenFSMType iTweenType;
  public bool includeChildren;
  public bool inScene;

  public override void Reset()
  {
    this.iTweenType = iTweenFSMType.all;
    this.includeChildren = false;
    this.inScene = false;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this.DoiTween();
    this.Finish();
  }

  private void DoiTween()
  {
    if (this.iTweenType == iTweenFSMType.all)
      iTween.Pause();
    else if (this.inScene)
    {
      iTween.Pause(Enum.GetName(typeof (iTweenFSMType), (object) this.iTweenType));
    }
    else
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      if ((UnityEngine.Object) ownerDefaultTarget == (UnityEngine.Object) null)
        return;
      iTween.Pause(ownerDefaultTarget, Enum.GetName(typeof (iTweenFSMType), (object) this.iTweenType), this.includeChildren);
    }
  }
}
