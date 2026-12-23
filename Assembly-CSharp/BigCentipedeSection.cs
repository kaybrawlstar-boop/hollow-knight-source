// Decompiled with JetBrains decompiler
// Type: BigCentipedeSection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BigCentipedeSection : MonoBehaviour
{
  private BigCentipede parent;
  private MeshRenderer meshRenderer;
  private Collider2D bodyCollider;
  private bool hasLeft;

  protected void Awake()
  {
    this.parent = this.GetComponentInParent<BigCentipede>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
  }

  protected void Update()
  {
    Vector2 position = (Vector2) this.transform.position;
    if (!this.hasLeft)
    {
      if ((double) Vector2.Dot(position, this.parent.Direction) <= (double) Vector2.Dot(this.parent.ExitPoint, this.parent.Direction))
        return;
      this.meshRenderer.enabled = false;
      this.hasLeft = true;
    }
    else
    {
      if ((double) Vector2.Dot(position, this.parent.Direction) <= (double) Vector2.Dot(this.parent.EntryPoint, this.parent.Direction) - 1.75 || (double) Vector2.Dot(position, this.parent.Direction) >= (double) Vector2.Dot(this.parent.ExitPoint, this.parent.Direction))
        return;
      this.meshRenderer.enabled = true;
      this.hasLeft = false;
    }
  }
}
