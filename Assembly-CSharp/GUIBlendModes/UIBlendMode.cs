// Decompiled with JetBrains decompiler
// Type: GUIBlendModes.UIBlendMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace GUIBlendModes;

[AddComponentMenu("UI/Effects/Blend Mode")]
[RequireComponent(typeof (MaskableGraphic))]
[ExecuteInEditMode]
public class UIBlendMode : MonoBehaviour
{
  [SerializeField]
  private BlendMode editorBlendMode;
  private BlendMode blendMode;
  [SerializeField]
  private bool editorShaderOptimization;
  private bool shaderOptimization;
  private MaskableGraphic source;
  private bool isDisabled;

  public BlendMode BlendMode
  {
    get => this.blendMode;
    set => this.SetBlendMode(value, this.ShaderOptimization);
  }

  public bool ShaderOptimization
  {
    get => this.shaderOptimization;
    set => this.SetBlendMode(this.BlendMode, value);
  }

  private void OnEnable()
  {
    this.isDisabled = false;
    this.SetBlendMode(this.editorBlendMode, this.editorShaderOptimization);
  }

  private void OnDisable()
  {
    this.isDisabled = true;
    this.SetBlendMode(BlendMode.Normal);
  }

  public void SetBlendMode(BlendMode blendMode, bool shaderOptimization = false)
  {
    if (this.blendMode == blendMode && this.shaderOptimization == shaderOptimization)
      return;
    if (!(bool) (Object) this.source)
      this.source = this.GetComponent<MaskableGraphic>();
    this.source.material = BlendMaterials.GetMaterial(blendMode, this.source is Text, shaderOptimization);
    this.blendMode = blendMode;
    this.shaderOptimization = shaderOptimization;
    if (this.isDisabled)
      return;
    this.editorBlendMode = blendMode;
    this.editorShaderOptimization = shaderOptimization;
  }

  public void SyncEditor()
  {
    if (!Application.isEditor || this.isDisabled || this.BlendMode == this.editorBlendMode && this.ShaderOptimization == this.editorShaderOptimization)
      return;
    this.SetBlendMode(this.editorBlendMode, this.editorShaderOptimization);
  }
}
