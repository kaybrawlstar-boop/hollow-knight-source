// Decompiled with JetBrains decompiler
// Type: HiveKnightStinger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class HiveKnightStinger : MonoBehaviour
{
  public float direction;
  private float speed = 20f;
  private float time = 2f;
  private float timer;
  private bool initialised;
  private Rigidbody2D rb;
  private Vector3 startPos;

  private void OnEnable()
  {
    if (!this.initialised)
    {
      this.startPos = this.transform.localPosition;
      this.initialised = true;
    }
    else
      this.transform.localPosition = this.startPos;
    if ((UnityEngine.Object) this.rb == (UnityEngine.Object) null)
      this.rb = this.GetComponent<Rigidbody2D>();
    this.timer = this.time;
  }

  private void Update()
  {
    float num1 = this.speed * Mathf.Cos(this.direction * ((float) Math.PI / 180f));
    float num2 = this.speed * Mathf.Sin(this.direction * ((float) Math.PI / 180f));
    Vector2 vector2;
    vector2.x = num1;
    vector2.y = num2;
    this.rb.velocity = vector2;
    if ((double) this.timer > 0.0)
      this.timer -= Time.deltaTime;
    else
      this.gameObject.SetActive(false);
  }
}
