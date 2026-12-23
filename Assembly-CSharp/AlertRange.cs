// Decompiled with JetBrains decompiler
// Type: AlertRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Collider2D))]
public class AlertRange : MonoBehaviour
{
  private bool isHeroInRange;
  private Collider2D[] colliders;

  public bool IsHeroInRange => this.isHeroInRange;

  protected void Awake() => this.colliders = this.GetComponents<Collider2D>();

  protected void OnTriggerEnter2D(Collider2D other) => this.isHeroInRange = true;

  protected void OnTriggerExit2D(Collider2D other)
  {
    if (this.colliders.Length > 1 && this.StillInColliders())
      return;
    this.isHeroInRange = false;
  }

  private bool StillInColliders()
  {
    bool flag = false;
    foreach (Collider2D collider in this.colliders)
    {
      if (collider is CircleCollider2D)
      {
        CircleCollider2D circleCollider2D = (CircleCollider2D) collider;
        flag = (Object) Physics2D.OverlapCircle((Vector2) this.transform.TransformPoint((Vector3) circleCollider2D.offset), circleCollider2D.radius * Mathf.Max(this.transform.localScale.x, this.transform.localScale.y), 512 /*0x0200*/) != (Object) null;
      }
      else if (collider is BoxCollider2D)
      {
        BoxCollider2D boxCollider2D = (BoxCollider2D) collider;
        flag = (Object) Physics2D.OverlapBox((Vector2) this.transform.TransformPoint((Vector3) boxCollider2D.offset), new Vector2(boxCollider2D.size.x * this.transform.localScale.x, boxCollider2D.size.y * this.transform.localScale.y), this.transform.eulerAngles.z, 512 /*0x0200*/) != (Object) null;
      }
      if (flag)
        break;
    }
    return flag;
  }

  public static AlertRange Find(GameObject root, string childName)
  {
    if ((Object) root == (Object) null)
      return (AlertRange) null;
    bool flag = !string.IsNullOrEmpty(childName);
    Transform transform = root.transform;
    for (int index = 0; index < transform.childCount; ++index)
    {
      Transform child = transform.GetChild(index);
      AlertRange component = child.GetComponent<AlertRange>();
      if (!((Object) component == (Object) null) && (!flag || !(child.gameObject.name != childName)))
        return component;
    }
    return (AlertRange) null;
  }
}
