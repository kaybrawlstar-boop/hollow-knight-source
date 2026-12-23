// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetMaterialColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Material)]
[HutongGames.PlayMaker.Tooltip("Sets a named color value in a game object's material.")]
public class SetMaterialColor : ComponentAction<Renderer>
{
  [HutongGames.PlayMaker.Tooltip("The GameObject that the material is applied to.")]
  [CheckForComponent(typeof (Renderer))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("GameObjects can have multiple materials. Specify an index to target a specific material.")]
  public FsmInt materialIndex;
  [HutongGames.PlayMaker.Tooltip("Alternatively specify a Material instead of a GameObject and Index.")]
  public FsmMaterial material;
  [UIHint(UIHint.NamedColor)]
  [HutongGames.PlayMaker.Tooltip("A named color parameter in the shader.")]
  public FsmString namedColor;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Set the parameter value.")]
  public FsmColor color;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if the value is animated.")]
  public bool everyFrame;
  private int namedColorId;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.materialIndex = (FsmInt) 0;
    this.material = (FsmMaterial) null;
    this.namedColor = (FsmString) "_Color";
    this.color = (FsmColor) Color.black;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.namedColorId = SetMaterialColor.GetNameId(this.namedColor);
    this.DoSetMaterialColor();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private static int GetNameId(FsmString fsmStr)
  {
    string name = fsmStr.Value;
    if (string.IsNullOrEmpty(name))
      name = "_Color";
    return Shader.PropertyToID(name);
  }

  public override void OnUpdate() => this.DoSetMaterialColor();

  private void DoSetMaterialColor()
  {
    if (this.color.IsNone)
      return;
    if ((Object) this.material.Value != (Object) null)
    {
      this.material.Value.SetColor(this.namedColorId, this.color.Value);
    }
    else
    {
      if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
        return;
      if ((Object) this.renderer.material == (Object) null)
        this.LogError("Missing Material!");
      else if (this.materialIndex.Value == 0)
      {
        this.renderer.material.SetColor(this.namedColorId, this.color.Value);
      }
      else
      {
        if (this.renderer.materials.Length <= this.materialIndex.Value)
          return;
        Material[] materials = this.renderer.materials;
        materials[this.materialIndex.Value].SetColor(this.namedColorId, this.color.Value);
        this.renderer.materials = materials;
      }
    }
  }
}
