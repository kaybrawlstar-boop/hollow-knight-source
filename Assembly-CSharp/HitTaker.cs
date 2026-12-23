// Decompiled with JetBrains decompiler
// Type: HitTaker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class HitTaker
{
  private const int DefaultRecursionDepth = 3;

  public static void Hit(
    GameObject targetGameObject,
    HitInstance damageInstance,
    int recursionDepth = 3)
  {
    if (!((Object) targetGameObject != (Object) null))
      return;
    Transform transform = targetGameObject.transform;
    for (int index = 0; index < recursionDepth; ++index)
    {
      transform.GetComponent<IHitResponder>()?.Hit(damageInstance);
      transform = transform.parent;
      if ((Object) transform == (Object) null)
        break;
    }
  }
}
