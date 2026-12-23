// Decompiled with JetBrains decompiler
// Type: SnapToGround
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Collider2D))]
public class SnapToGround : MonoBehaviour
{
  private Collider2D col;

  private void Awake() => this.col = this.GetComponent<Collider2D>();

  private void OnEnable()
  {
    float num = this.transform.position.y - this.col.bounds.min.y;
    RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) this.transform.position, Vector2.down, 10f, 256 /*0x0100*/);
    if (!((Object) raycastHit2D.collider != (Object) null))
      return;
    this.transform.SetPositionY(raycastHit2D.point.y + num);
  }
}
