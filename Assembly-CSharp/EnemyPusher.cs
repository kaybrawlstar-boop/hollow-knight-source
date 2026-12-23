// Decompiled with JetBrains decompiler
// Type: EnemyPusher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyPusher : MonoBehaviour
{
  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!(collision.transform.root.gameObject.name != collision.otherCollider.transform.root.gameObject.name))
      return;
    Physics2D.IgnoreCollision(collision.collider, collision.otherCollider);
  }
}
