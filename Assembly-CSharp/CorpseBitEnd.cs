// Decompiled with JetBrains decompiler
// Type: CorpseBitEnd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CorpseBitEnd : MonoBehaviour
{
  public float timer;
  private bool stopped;

  private void Update()
  {
    if ((double) this.timer <= 0.0 && !this.stopped)
    {
      Rigidbody2D component = this.GetComponent<Rigidbody2D>();
      if ((bool) (Object) component)
        component.isKinematic = true;
      component.velocity = new Vector2(0.0f, 0.0f);
      component.angularVelocity = 0.0f;
      this.GetComponent<ObjectBounce>().StopBounce();
      this.GetComponent<PolygonCollider2D>().enabled = false;
      this.stopped = true;
    }
    else
      this.timer -= Time.deltaTime;
  }
}
