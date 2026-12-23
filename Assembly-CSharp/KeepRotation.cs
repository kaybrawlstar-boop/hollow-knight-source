// Decompiled with JetBrains decompiler
// Type: KeepRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class KeepRotation : MonoBehaviour
{
  public float angle;
  private Transform tf;
  private Vector3 rotation;

  private void Start()
  {
    this.tf = this.GetComponent<Transform>();
    this.rotation = new Vector3(0.0f, 0.0f, this.angle);
  }

  private void Update()
  {
    if (!((Object) this.tf != (Object) null))
      return;
    this.tf.localEulerAngles = this.rotation;
  }
}
