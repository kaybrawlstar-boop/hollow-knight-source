// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTextMeshProAlignment
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("TextMeshPro")]
[HutongGames.PlayMaker.Tooltip("Set TextMeshPro color.")]
public class SetTextMeshProAlignment : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmBool topLeft;
  public FsmBool topRight;
  public FsmBool topCentre;
  public FsmBool topJustified;
  public FsmBool centreLeft;
  public FsmBool centreRight;
  public FsmBool centreCentre;
  public FsmBool centreJustified;
  public FsmBool bottomLeft;
  public FsmBool bottomRight;
  public FsmBool bottomCentre;
  public FsmBool bottomJustified;
  private GameObject go;
  private TextMeshPro textMesh;

  public override void Reset() => this.gameObject = (FsmOwnerDefault) null;

  public override void OnEnter()
  {
    this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (this.gameObject != null)
    {
      this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      this.textMesh = this.go.GetComponent<TextMeshPro>();
      if ((Object) this.textMesh != (Object) null)
      {
        if (this.topLeft.Value)
          this.textMesh.alignment = TextAlignmentOptions.TopLeft;
        if (this.topRight.Value)
          this.textMesh.alignment = TextAlignmentOptions.TopRight;
        if (this.topCentre.Value)
          this.textMesh.alignment = TextAlignmentOptions.Top;
        if (this.topJustified.Value)
          this.textMesh.alignment = TextAlignmentOptions.TopJustified;
        if (this.centreLeft.Value)
          this.textMesh.alignment = TextAlignmentOptions.Left;
        if (this.centreRight.Value)
          this.textMesh.alignment = TextAlignmentOptions.Right;
        if (this.centreCentre.Value)
          this.textMesh.alignment = TextAlignmentOptions.Center;
        if (this.centreJustified.Value)
          this.textMesh.alignment = TextAlignmentOptions.Justified;
        if (this.bottomLeft.Value)
          this.textMesh.alignment = TextAlignmentOptions.BottomLeft;
        if (this.bottomRight.Value)
          this.textMesh.alignment = TextAlignmentOptions.BottomRight;
        if (this.bottomCentre.Value)
          this.textMesh.alignment = TextAlignmentOptions.Bottom;
        if (this.bottomJustified.Value)
          this.textMesh.alignment = TextAlignmentOptions.BottomJustified;
      }
    }
    this.Finish();
  }
}
