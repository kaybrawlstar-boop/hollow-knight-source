// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dTextMeshSetInlineStyling
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/TextMesh")]
[HutongGames.PlayMaker.Tooltip("Set the inlineStyling flag of a TextMesh. \nChanges will not be updated if commit is OFF. This is so you can change multiple parameters without reconstructing the mesh repeatedly.\n Use tk2dtextMeshCommit or set commit to true on your last change for that mesh. \nNOTE: The Game Object must have a tk2dTextMesh attached.")]
public class Tk2dTextMeshSetInlineStyling : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dTextMesh component attached.")]
  [CheckForComponent(typeof (tk2dTextMesh))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Does the text features inline styling?")]
  [UIHint(UIHint.FsmBool)]
  public FsmBool inlineStyling;
  [HutongGames.PlayMaker.Tooltip("Commit changes")]
  [UIHint(UIHint.FsmString)]
  public FsmBool commit;
  private tk2dTextMesh _textMesh;

  private void _getTextMesh()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this._textMesh = ownerDefaultTarget.GetComponent<tk2dTextMesh>();
  }

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.inlineStyling = (FsmBool) true;
    this.commit = (FsmBool) true;
  }

  public override void OnEnter()
  {
    this._getTextMesh();
    this.DoSetInlineStyling();
    this.Finish();
  }

  private void DoSetInlineStyling()
  {
    if ((Object) this._textMesh == (Object) null)
    {
      this.LogWarning("Missing tk2dTextMesh component: ");
    }
    else
    {
      if (this._textMesh.inlineStyling == this.inlineStyling.Value)
        return;
      this._textMesh.inlineStyling = this.inlineStyling.Value;
      if (!this.commit.Value)
        return;
      this._textMesh.Commit();
    }
  }
}
