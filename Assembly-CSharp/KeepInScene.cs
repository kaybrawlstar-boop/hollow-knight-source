// Decompiled with JetBrains decompiler
// Type: KeepInScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class KeepInScene : MonoBehaviour
{
  private GameManager gm;
  private float minX;
  private float maxX;
  private float minY = -10f;
  private float maxY;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.maxX = this.gm.sceneWidth;
    this.maxY = this.gm.sceneHeight;
  }

  private void OnEnable()
  {
    this.gm = GameManager.instance;
    this.maxX = this.gm.sceneWidth;
    this.maxY = this.gm.sceneHeight;
  }

  private void Update()
  {
    Vector3 position = this.transform.position;
    bool flag = false;
    if ((double) position.x < (double) this.minX)
    {
      position.x = this.minX;
      flag = true;
    }
    else if ((double) position.x > (double) this.maxX)
    {
      position.x = this.maxX;
      flag = true;
    }
    if ((double) position.y < (double) this.minY)
    {
      position.y = this.minY;
      flag = true;
    }
    else if ((double) position.y > (double) this.maxY)
    {
      position.y = this.maxY;
      flag = true;
    }
    if (!flag)
      return;
    this.transform.position = position;
  }
}
