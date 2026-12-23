// Decompiled with JetBrains decompiler
// Type: BreakablePoleTopLand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BreakablePoleTopLand : MonoBehaviour
{
  public float angleMin = 165f;
  public float angleMax = 195f;
  [Space]
  public GameObject[] effects;

  private void OnCollisionEnter2D(Collision2D collision)
  {
    Collider2D otherCollider = collision.otherCollider;
    if (collision.gameObject.layer != 8)
      return;
    Vector2 point = collision.GetSafeContact().Point;
    if ((double) point.y > (double) otherCollider.bounds.center.y)
      return;
    float z = this.transform.eulerAngles.z;
    if ((double) z < (double) this.angleMin || (double) z > (double) this.angleMax)
      return;
    foreach (GameObject effect in this.effects)
      effect.Spawn((Vector3) point);
    Rigidbody2D component = this.GetComponent<Rigidbody2D>();
    if (!(bool) (Object) component)
      return;
    component.isKinematic = true;
    component.simulated = false;
    component.velocity = Vector2.zero;
    component.angularVelocity = 0.0f;
  }
}
