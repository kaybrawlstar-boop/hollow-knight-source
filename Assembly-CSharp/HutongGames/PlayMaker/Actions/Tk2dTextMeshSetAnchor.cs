// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dTextMeshSetAnchor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/TextMesh")]
[HutongGames.PlayMaker.Tooltip("Set the anchor of a TextMesh. \nChanges will not be updated if commit is OFF. This is so you can change multiple parameters without reconstructing the mesh repeatedly.\n Use tk2dtextMeshCommit or set commit to true on your last change for that mesh. \nNOTE: The Game Object must have a tk2dTextMesh attached.")]
public class Tk2dTextMeshSetAnchor : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dTextMesh component attached.")]
  [CheckForComponent(typeof (tk2dTextMesh))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The anchor")]
  public TextAnchor textAnchor;
  [HutongGames.PlayMaker.Tooltip("The anchor as a string (text Anchor setting will be ignore if set). \npossible values ( case insensitive): LowerLeft,LowerCenter,LowerRight,MiddleLeft,MiddleCenter,MiddleRight,UpperLeft,UpperCenter or UpperRight ")]
  [UIHint(UIHint.FsmString)]
  public FsmString OrTextAnchorString;
  [HutongGames.PlayMaker.Tooltip("Commit changes")]
  [UIHint(UIHint.FsmBool)]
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
    this.textAnchor = TextAnchor.LowerLeft;
    this.OrTextAnchorString = (FsmString) "";
    this.commit = (FsmBool) true;
  }

  public override void OnEnter()
  {
    this._getTextMesh();
    this.DoSetAnchor();
    this.Finish();
  }

  private void DoSetAnchor()
  {
    if ((Object) this._textMesh == (Object) null)
    {
      this.LogWarning("Missing tk2dTextMesh component: " + this._textMesh.gameObject.name);
    }
    else
    {
      bool flag = false;
      TextAnchor textAnchor = this.textAnchor;
      if (this.OrTextAnchorString.Value != "")
      {
        bool isValid = false;
        TextAnchor anchorFromString = this.getTextAnchorFromString(this.OrTextAnchorString.Value, out isValid);
        if (isValid)
          textAnchor = anchorFromString;
      }
      if (this._textMesh.anchor != textAnchor)
      {
        this._textMesh.anchor = textAnchor;
        flag = true;
      }
      if (!(this.commit.Value & flag))
        return;
      this._textMesh.Commit();
    }
  }

  public override string ErrorCheck()
  {
    if (this.OrTextAnchorString.Value != "")
    {
      bool isValid = false;
      int anchorFromString = (int) this.getTextAnchorFromString(this.OrTextAnchorString.Value, out isValid);
      if (!isValid)
        return $"Text Anchor string '{this.OrTextAnchorString.Value}' is not valid. Use (case insensitive): LowerLeft,LowerCenter,LowerRight,MiddleLeft,MiddleCenter,MiddleRight,UpperLeft,UpperCenter or UpperRight";
    }
    return (string) null;
  }

  private TextAnchor getTextAnchorFromString(string textAnchorString, out bool isValid)
  {
    isValid = true;
    switch (textAnchorString.ToLower())
    {
      case "lowercenter":
        return TextAnchor.LowerCenter;
      case "lowerleft":
        return TextAnchor.LowerLeft;
      case "lowerright":
        return TextAnchor.LowerRight;
      case "middlecenter":
        return TextAnchor.MiddleCenter;
      case "middleleft":
        return TextAnchor.MiddleLeft;
      case "middleright":
        return TextAnchor.MiddleRight;
      case "uppercenter":
        return TextAnchor.UpperCenter;
      case "upperleft":
        return TextAnchor.UpperLeft;
      case "upperright":
        return TextAnchor.UpperRight;
      default:
        isValid = false;
        return TextAnchor.LowerLeft;
    }
  }
}
