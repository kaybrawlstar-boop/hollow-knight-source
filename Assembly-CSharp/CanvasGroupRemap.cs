// Decompiled with JetBrains decompiler
// Type: CanvasGroupRemap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (CanvasGroup))]
public class CanvasGroupRemap : MonoBehaviour
{
  private SpriteRenderer[] spriteRenderers;
  private TextMeshPro[] textMeshes;
  public CanvasGroup group;
  private float alpha;
  private bool skippedFirstUpdate;

  private void Awake()
  {
    if (!(bool) (Object) this.group)
      this.group = this.GetComponent<CanvasGroup>();
    this.spriteRenderers = this.GetComponentsInChildren<SpriteRenderer>(true);
    this.textMeshes = this.GetComponentsInChildren<TextMeshPro>(true);
    this.Sync(0.0f);
  }

  private void Update()
  {
    if (!this.skippedFirstUpdate)
    {
      this.skippedFirstUpdate = true;
    }
    else
    {
      if ((double) this.group.alpha == (double) this.alpha)
        return;
      this.alpha = this.group.alpha;
      this.Sync(this.alpha);
    }
  }

  private void Sync(float alpha)
  {
    foreach (SpriteRenderer spriteRenderer in this.spriteRenderers)
    {
      Color color = spriteRenderer.color with { a = alpha };
      spriteRenderer.color = color;
    }
    foreach (TextMeshPro textMesh in this.textMeshes)
    {
      Color color = textMesh.color with { a = alpha };
      textMesh.color = color;
    }
  }
}
