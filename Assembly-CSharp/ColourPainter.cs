// Decompiled with JetBrains decompiler
// Type: ColourPainter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ColourPainter : MonoBehaviour
{
  public Color colour;
  public int chance;
  public float delay;
  public List<SpriteRenderer> splatList;
  private BoxCollider2D boxCollider;
  private float timer;
  private bool active;
  private bool painted;

  private void Awake() => this.boxCollider = this.GetComponent<BoxCollider2D>();

  private void Update()
  {
    if (!this.active)
      return;
    if ((double) this.timer < (double) this.delay)
    {
      this.timer += Time.deltaTime;
    }
    else
    {
      foreach (SpriteRenderer splat in this.splatList)
        splat.color = this.colour;
      this.boxCollider.enabled = false;
      this.active = false;
    }
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!(collision.tag == "Extra Tag"))
      return;
    this.splatList.Add(collision.gameObject.GetComponent<SpriteRenderer>());
  }

  public void DoPaint()
  {
    this.splatList.Clear();
    this.timer = 0.0f;
    this.active = true;
    this.boxCollider.enabled = true;
  }
}
