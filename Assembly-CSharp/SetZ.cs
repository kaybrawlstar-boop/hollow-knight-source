// Decompiled with JetBrains decompiler
// Type: SetZ
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class SetZ : MonoBehaviour
{
  public float z;
  public bool dontRandomize;
  public bool randomizeFromStartingValue;
  public float delayBeforeRandomizing = 0.5f;
  private float setZ;

  private void OnEnable()
  {
    this.setZ = this.z;
    if (!this.dontRandomize)
      this.setZ = Random.Range(this.z, this.z + 0.0009999f);
    if (this.randomizeFromStartingValue)
      this.setZ = Random.Range(this.transform.position.z, this.transform.position.z + 0.0009999f);
    this.StartCoroutine((IEnumerator) this.SetPosition());
  }

  private IEnumerator SetPosition()
  {
    yield return (object) new WaitForSeconds(this.delayBeforeRandomizing);
    this.transform.SetPositionZ(this.setZ);
  }
}
