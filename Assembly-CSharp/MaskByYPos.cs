// Decompiled with JetBrains decompiler
// Type: MaskByYPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class MaskByYPos : MonoBehaviour
{
  public SpriteRenderer spriteRenderer;
  public float yPos;
  public bool maskIfAboveY;
  public bool maskIfBelowY;

  private void OnEnable()
  {
    if (!((Object) this.spriteRenderer == (Object) null))
      return;
    this.spriteRenderer = this.GetComponent<SpriteRenderer>();
  }

  private void Update()
  {
    float y = this.transform.position.y;
    if (this.maskIfAboveY)
    {
      if ((double) y < (double) this.yPos)
      {
        if (!this.spriteRenderer.enabled)
          this.spriteRenderer.enabled = true;
      }
      else if (this.spriteRenderer.enabled)
        this.spriteRenderer.enabled = false;
    }
    if (!this.maskIfBelowY)
      return;
    if ((double) y > (double) this.yPos)
    {
      if (this.spriteRenderer.enabled)
        return;
      this.spriteRenderer.enabled = true;
    }
    else
    {
      if (!this.spriteRenderer.enabled)
        return;
      this.spriteRenderer.enabled = false;
    }
  }
}
