// Decompiled with JetBrains decompiler
// Type: CrystalPieceSize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CrystalPieceSize : MonoBehaviour
{
  private void OnEnable()
  {
    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, Random.Range(-0.01f, 0.01f));
    float num = Random.Range(0, 100) >= 75 ? Random.Range(0.9f, 1.2f) : Random.Range(0.65f, 0.85f);
    this.transform.localScale = new Vector3(num, num, num);
  }
}
