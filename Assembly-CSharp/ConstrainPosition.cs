// Decompiled with JetBrains decompiler
// Type: ConstrainPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ConstrainPosition : MonoBehaviour
{
  public bool constrainX;
  public float xMin;
  public float xMax;
  public bool constrainY;
  public float yMin;
  public float yMax;

  private void Update()
  {
    Vector3 position = this.transform.position;
    bool flag = false;
    if (this.constrainX)
    {
      if ((double) position.x < (double) this.xMin)
      {
        position.x = this.xMin;
        flag = true;
      }
      else if ((double) position.x > (double) this.xMax)
      {
        position.x = this.xMax;
        flag = true;
      }
    }
    if (this.constrainY)
    {
      if ((double) position.y < (double) this.yMin)
      {
        position.y = this.yMin;
        flag = true;
      }
      else if ((double) position.y > (double) this.yMax)
      {
        position.y = this.yMax;
        flag = true;
      }
    }
    if (!flag)
      return;
    this.transform.position = position;
  }
}
