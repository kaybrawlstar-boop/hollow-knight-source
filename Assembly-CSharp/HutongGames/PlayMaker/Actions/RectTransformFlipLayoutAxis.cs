// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RectTransformFlipLayoutAxis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("RectTransform")]
[HutongGames.PlayMaker.Tooltip("Flips the horizontal and vertical axes of the RectTransform size and alignment, and optionally its children as well.")]
public class RectTransformFlipLayoutAxis : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (RectTransform))]
  [HutongGames.PlayMaker.Tooltip("The GameObject target.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The axis to flip")]
  public RectTransformFlipLayoutAxis.RectTransformFlipOptions axis;
  [HutongGames.PlayMaker.Tooltip("Flips around the pivot if true. Flips within the parent rect if false.")]
  public FsmBool keepPositioning;
  [HutongGames.PlayMaker.Tooltip("Flip the children as well?")]
  public FsmBool recursive;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.axis = RectTransformFlipLayoutAxis.RectTransformFlipOptions.Both;
    this.keepPositioning = (FsmBool) null;
    this.recursive = (FsmBool) null;
  }

  public override void OnEnter()
  {
    this.DoFlip();
    this.Finish();
  }

  private void DoFlip()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!((Object) ownerDefaultTarget != (Object) null))
      return;
    RectTransform component = ownerDefaultTarget.GetComponent<RectTransform>();
    if (!((Object) component != (Object) null))
      return;
    if (this.axis == RectTransformFlipLayoutAxis.RectTransformFlipOptions.Both)
      RectTransformUtility.FlipLayoutAxes(component, this.keepPositioning.Value, this.recursive.Value);
    else if (this.axis == RectTransformFlipLayoutAxis.RectTransformFlipOptions.Horizontal)
    {
      RectTransformUtility.FlipLayoutOnAxis(component, 0, this.keepPositioning.Value, this.recursive.Value);
    }
    else
    {
      if (this.axis != RectTransformFlipLayoutAxis.RectTransformFlipOptions.Vertical)
        return;
      RectTransformUtility.FlipLayoutOnAxis(component, 1, this.keepPositioning.Value, this.recursive.Value);
    }
  }

  public enum RectTransformFlipOptions
  {
    Horizontal,
    Vertical,
    Both,
  }
}
