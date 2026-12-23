// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetMaterial
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Material)]
[HutongGames.PlayMaker.Tooltip("Sets the material on a game object.")]
public class SetMaterial : ComponentAction<Renderer>
{
  [RequiredField]
  [CheckForComponent(typeof (Renderer))]
  public FsmOwnerDefault gameObject;
  public FsmInt materialIndex;
  [RequiredField]
  public FsmMaterial material;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.material = (FsmMaterial) null;
    this.materialIndex = (FsmInt) 0;
  }

  public override void OnEnter()
  {
    this.DoSetMaterial();
    this.Finish();
  }

  private void DoSetMaterial()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    if (this.materialIndex.Value == 0)
    {
      this.renderer.material = this.material.Value;
    }
    else
    {
      if (this.renderer.materials.Length <= this.materialIndex.Value)
        return;
      Material[] materials = this.renderer.materials;
      materials[this.materialIndex.Value] = this.material.Value;
      this.renderer.materials = materials;
    }
  }
}
