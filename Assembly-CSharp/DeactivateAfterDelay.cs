// Decompiled with JetBrains decompiler
// Type: DeactivateAfterDelay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DeactivateAfterDelay : MonoBehaviour
{
  public float time;
  public bool stayInPlace;
  private float timer;
  private Vector3 worldPos;
  private Vector3 startPos;

  private void Awake()
  {
    if (!this.stayInPlace)
      return;
    this.startPos = this.transform.localPosition;
  }

  private void OnEnable()
  {
    this.timer = this.time;
    if (!this.stayInPlace)
      return;
    this.transform.localPosition = this.startPos;
    this.worldPos = this.transform.position;
  }

  private void Update()
  {
    if ((double) this.timer > 0.0)
    {
      this.timer -= Time.deltaTime;
      if (!this.stayInPlace)
        return;
      this.transform.position = this.worldPos;
    }
    else
      this.gameObject.SetActive(false);
  }
}
