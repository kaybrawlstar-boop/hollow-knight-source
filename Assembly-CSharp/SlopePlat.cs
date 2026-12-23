// Decompiled with JetBrains decompiler
// Type: SlopePlat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SlopePlat : MonoBehaviour
{
  public float heroXLeft;
  public float heroXRight;
  public float platYLeft;
  public float platYRight;
  private GameObject hero;

  private void Start() => this.hero = GameObject.FindWithTag("Player");

  private void Update()
  {
    float x = this.hero.transform.position.x;
    if ((double) x <= (double) this.heroXLeft)
      this.transform.localPosition = new Vector3(this.transform.localPosition.x, this.platYLeft, this.transform.localPosition.z);
    else if ((double) x >= (double) this.heroXRight)
      this.transform.localPosition = new Vector3(this.transform.localPosition.x, this.platYRight, this.transform.localPosition.z);
    else
      this.transform.localPosition = new Vector3(this.transform.localPosition.x, Mathf.Lerp(this.platYLeft, this.platYRight, Mathf.InverseLerp(this.heroXLeft, this.heroXRight, x)), this.transform.localPosition.z);
  }
}
