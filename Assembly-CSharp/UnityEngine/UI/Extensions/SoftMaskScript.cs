// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.SoftMaskScript
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[AddComponentMenu("UI/Effects/Extensions/SoftMaskScript")]
public class SoftMaskScript : MonoBehaviour
{
  private Material mat;
  private Canvas cachedCanvas;
  private Transform cachedCanvasTransform;
  private readonly Vector3[] m_WorldCorners = new Vector3[4];
  private readonly Vector3[] m_CanvasCorners = new Vector3[4];
  [Tooltip("The area that is to be used as the container.")]
  public RectTransform MaskArea;
  [Tooltip("Texture to be used to do the soft alpha")]
  public Texture AlphaMask;
  [Tooltip("At what point to apply the alpha min range 0-1")]
  [Range(0.0f, 1f)]
  public float CutOff;
  [Tooltip("Implement a hard blend based on the Cutoff")]
  public bool HardBlend;
  [Tooltip("Flip the masks alpha value")]
  public bool FlipAlphaMask;
  private Vector2 maskOffset = Vector2.zero;
  private Vector2 maskScale = Vector2.one;

  private void Start()
  {
    if ((Object) this.MaskArea == (Object) null)
      this.MaskArea = this.GetComponent<RectTransform>();
    Text component1 = this.GetComponent<Text>();
    if ((Object) component1 != (Object) null)
    {
      this.mat = new Material(Shader.Find("UI Extensions/SoftMaskShader"));
      component1.material = this.mat;
      this.cachedCanvas = component1.canvas;
      this.cachedCanvasTransform = this.cachedCanvas.transform;
      if ((Object) this.transform.parent.GetComponent<Mask>() == (Object) null)
        this.transform.parent.gameObject.AddComponent<Mask>();
      this.transform.parent.GetComponent<Mask>().enabled = false;
    }
    else
    {
      Graphic component2 = this.GetComponent<Graphic>();
      if (!((Object) component2 != (Object) null))
        return;
      this.mat = new Material(Shader.Find("UI Extensions/SoftMaskShader"));
      component2.material = this.mat;
      this.cachedCanvas = component2.canvas;
      this.cachedCanvasTransform = this.cachedCanvas.transform;
    }
  }

  private void Update()
  {
    if (!((Object) this.cachedCanvas != (Object) null))
      return;
    this.SetMask();
  }

  private void SetMask()
  {
    Rect canvasRect = this.GetCanvasRect();
    Vector2 size = canvasRect.size;
    this.maskScale.Set(1f / size.x, 1f / size.y);
    this.maskOffset = -canvasRect.min;
    this.maskOffset.Scale(this.maskScale);
    this.mat.SetTextureOffset("_AlphaMask", this.maskOffset);
    this.mat.SetTextureScale("_AlphaMask", this.maskScale);
    this.mat.SetTexture("_AlphaMask", this.AlphaMask);
    this.mat.SetFloat("_HardBlend", this.HardBlend ? 1f : 0.0f);
    this.mat.SetInt("_FlipAlphaMask", this.FlipAlphaMask ? 1 : 0);
    this.mat.SetFloat("_CutOff", this.CutOff);
  }

  public Rect GetCanvasRect()
  {
    if ((Object) this.cachedCanvas == (Object) null)
      return new Rect();
    this.MaskArea.GetWorldCorners(this.m_WorldCorners);
    for (int index = 0; index < 4; ++index)
      this.m_CanvasCorners[index] = this.cachedCanvasTransform.InverseTransformPoint(this.m_WorldCorners[index]);
    return new Rect(this.m_CanvasCorners[0].x, this.m_CanvasCorners[0].y, this.m_CanvasCorners[2].x - this.m_CanvasCorners[0].x, this.m_CanvasCorners[2].y - this.m_CanvasCorners[0].y);
  }
}
