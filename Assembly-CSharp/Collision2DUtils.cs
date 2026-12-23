// Decompiled with JetBrains decompiler
// Type: Collision2DUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class Collision2DUtils
{
  private static ContactPoint2D[] contactsBuffer = new ContactPoint2D[1];

  public static Collision2DUtils.Collision2DSafeContact GetSafeContact(this Collision2D collision)
  {
    if (collision.GetContacts(Collision2DUtils.contactsBuffer) >= 1)
    {
      ContactPoint2D contactPoint2D = Collision2DUtils.contactsBuffer[0];
      return new Collision2DUtils.Collision2DSafeContact()
      {
        Point = contactPoint2D.point,
        Normal = contactPoint2D.normal,
        IsLegitimate = true
      };
    }
    Vector2 vector2_1 = (Vector2) collision.collider.transform.TransformPoint((Vector3) collision.collider.offset);
    Vector2 vector2_2 = (Vector2) collision.otherCollider.transform.TransformPoint((Vector3) collision.otherCollider.offset);
    return new Collision2DUtils.Collision2DSafeContact()
    {
      Point = (vector2_2 + vector2_1) * 0.5f,
      Normal = (vector2_2 - vector2_1).normalized,
      IsLegitimate = false
    };
  }

  public struct Collision2DSafeContact
  {
    public Vector2 Point;
    public Vector2 Normal;
    public bool IsLegitimate;
  }
}
