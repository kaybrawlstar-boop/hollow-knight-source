// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMaterialColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Material)]
[HutongGames.PlayMaker.Tooltip("Gets a named color value from a game object's material.")]
public class GetMaterialColor : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("The GameObject that the material is applied to.")]
  [CheckForComponent(typeof (Renderer))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("GameObjects can have multiple materials. Specify an index to target a specific material.")]
  public FsmInt materialIndex;
  [HutongGames.PlayMaker.Tooltip("Alternatively specify a Material instead of a GameObject and Index.")]
  public FsmMaterial material;
  [UIHint(UIHint.NamedColor)]
  [HutongGames.PlayMaker.Tooltip("The named color parameter in the shader.")]
  public FsmString namedColor;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the parameter value.")]
  public FsmColor color;
  public FsmEvent fail;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.materialIndex = (FsmInt) 0;
    this.material = (FsmMaterial) null;
    this.namedColor = (FsmString) "_Color";
    this.color = (FsmColor) null;
    this.fail = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.DoGetMaterialColor();
    this.Finish();
  }

  private void DoGetMaterialColor()
  {
    if (this.color.IsNone)
      return;
    string name = this.namedColor.Value;
    if (name == "")
      name = "_Color";
    if ((Object) this.material.Value != (Object) null)
    {
      if (!this.material.Value.HasProperty(name))
        this.Fsm.Event(this.fail);
      else
        this.color.Value = this.material.Value.GetColor(name);
    }
    else
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      if ((Object) ownerDefaultTarget == (Object) null)
        return;
      if ((Object) ownerDefaultTarget.GetComponent<Renderer>() == (Object) null)
        this.LogError("Missing Renderer!");
      else if ((Object) ownerDefaultTarget.GetComponent<Renderer>().material == (Object) null)
        this.LogError("Missing Material!");
      else if (this.materialIndex.Value == 0)
      {
        if (!ownerDefaultTarget.GetComponent<Renderer>().material.HasProperty(name))
          this.Fsm.Event(this.fail);
        else
          this.color.Value = ownerDefaultTarget.GetComponent<Renderer>().material.GetColor(name);
      }
      else
      {
        if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length <= this.materialIndex.Value)
          return;
        Material[] materials = ownerDefaultTarget.GetComponent<Renderer>().materials;
        if (!materials[this.materialIndex.Value].HasProperty(name))
          this.Fsm.Event(this.fail);
        else
          this.color.Value = materials[this.materialIndex.Value].GetColor(name);
      }
    }
  }
}
