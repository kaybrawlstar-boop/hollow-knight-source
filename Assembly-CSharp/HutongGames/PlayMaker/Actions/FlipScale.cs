// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FlipScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Sets the Scale of a Game Object. To leave any axis unchanged, set variable to 'None'.")]
public class FlipScale : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to scale.")]
  public FsmOwnerDefault gameObject;
  public bool flipHorizontally;
  public bool flipVertically;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;
  [HutongGames.PlayMaker.Tooltip("Perform in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
  public bool lateUpdate;

  public override void Reset()
  {
    this.flipHorizontally = false;
    this.flipVertically = false;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoFlipScale();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.lateUpdate)
      return;
    this.DoFlipScale();
  }

  public override void OnLateUpdate()
  {
    if (this.lateUpdate)
      this.DoFlipScale();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoFlipScale()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    Vector3 localScale = ownerDefaultTarget.transform.localScale;
    if (this.flipHorizontally)
      localScale.x = -localScale.x;
    if (this.flipVertically)
      localScale.y = -localScale.y;
    ownerDefaultTarget.transform.localScale = localScale;
  }
}
