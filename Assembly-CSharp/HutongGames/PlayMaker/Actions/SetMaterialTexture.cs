// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetMaterialTexture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Material)]
[HutongGames.PlayMaker.Tooltip("Sets a named texture in a game object's material.")]
public class SetMaterialTexture : ComponentAction<Renderer>
{
  [HutongGames.PlayMaker.Tooltip("The GameObject that the material is applied to.")]
  [CheckForComponent(typeof (Renderer))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("GameObjects can have multiple materials. Specify an index to target a specific material.")]
  public FsmInt materialIndex;
  [HutongGames.PlayMaker.Tooltip("Alternatively specify a Material instead of a GameObject and Index.")]
  public FsmMaterial material;
  [UIHint(UIHint.NamedTexture)]
  [HutongGames.PlayMaker.Tooltip("A named parameter in the shader.")]
  public FsmString namedTexture;
  public FsmTexture texture;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.materialIndex = (FsmInt) 0;
    this.material = (FsmMaterial) null;
    this.namedTexture = (FsmString) "_MainTex";
    this.texture = (FsmTexture) null;
  }

  public override void OnEnter()
  {
    this.DoSetMaterialTexture();
    this.Finish();
  }

  private void DoSetMaterialTexture()
  {
    string name = this.namedTexture.Value;
    if (name == "")
      name = "_MainTex";
    if ((Object) this.material.Value != (Object) null)
    {
      this.material.Value.SetTexture(name, this.texture.Value);
    }
    else
    {
      if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
        return;
      if ((Object) this.renderer.material == (Object) null)
        this.LogError("Missing Material!");
      else if (this.materialIndex.Value == 0)
      {
        this.renderer.material.SetTexture(name, this.texture.Value);
      }
      else
      {
        if (this.renderer.materials.Length <= this.materialIndex.Value)
          return;
        Material[] materials = this.renderer.materials;
        materials[this.materialIndex.Value].SetTexture(name, this.texture.Value);
        this.renderer.materials = materials;
      }
    }
  }
}
