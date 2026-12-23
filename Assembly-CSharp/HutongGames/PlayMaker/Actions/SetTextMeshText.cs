// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTextMeshText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("TextMesh")]
[HutongGames.PlayMaker.Tooltip("Set TextMesh text.")]
public class SetTextMeshText : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  public FsmString textString;
  private TextMesh textMesh;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.textString = (FsmString) null;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      this.textMesh = this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<TextMesh>();
      if ((Object) this.textMesh != (Object) null)
        this.textMesh.text = this.textString.Value;
    }
    this.Finish();
  }
}
