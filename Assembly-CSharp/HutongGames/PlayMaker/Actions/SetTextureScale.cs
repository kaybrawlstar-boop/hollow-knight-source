// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTextureScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Material)]
[HutongGames.PlayMaker.Tooltip("Sets the Scale of a named texture in a Game Object's Material. Useful for special effects.")]
public class SetTextureScale : ComponentAction<Renderer>
{
  [RequiredField]
  [CheckForComponent(typeof (Renderer))]
  public FsmOwnerDefault gameObject;
  public FsmInt materialIndex;
  [UIHint(UIHint.NamedColor)]
  public FsmString namedTexture;
  [RequiredField]
  public FsmFloat scaleX;
  [RequiredField]
  public FsmFloat scaleY;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.materialIndex = (FsmInt) 0;
    this.namedTexture = (FsmString) "_MainTex";
    this.scaleX = (FsmFloat) 1f;
    this.scaleY = (FsmFloat) 1f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetTextureScale();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetTextureScale();

  private void DoSetTextureScale()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    if ((Object) this.renderer.material == (Object) null)
      this.LogError("Missing Material!");
    else if (this.materialIndex.Value == 0)
    {
      this.renderer.material.SetTextureScale(this.namedTexture.Value, new Vector2(this.scaleX.Value, this.scaleY.Value));
    }
    else
    {
      if (this.renderer.materials.Length <= this.materialIndex.Value)
        return;
      Material[] materials = this.renderer.materials;
      materials[this.materialIndex.Value].SetTextureScale(this.namedTexture.Value, new Vector2(this.scaleX.Value, this.scaleY.Value));
      this.renderer.materials = materials;
    }
  }
}
