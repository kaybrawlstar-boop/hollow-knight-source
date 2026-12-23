// Decompiled with JetBrains decompiler
// Type: EndBeta
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EndBeta : MonoBehaviour
{
  private GameManager gm;
  private bool isActive;

  private void Awake()
  {
    this.gm = GameManager.instance;
    this.isActive = true;
  }

  private void Start()
  {
  }

  private void Update()
  {
  }

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (!(otherCollider.gameObject.tag == "Player") || !this.isActive)
      return;
    this.isActive = false;
  }

  public void Reactivate() => this.isActive = true;
}
