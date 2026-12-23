// Decompiled with JetBrains decompiler
// Type: WaveEffectControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class WaveEffectControl : MonoBehaviour
{
  private float timer;
  public Color colour;
  public SpriteRenderer spriteRenderer;
  public float accel;
  public float accelStart = 5f;
  public bool doNotRecycle;
  public bool doNotPositionZ;
  public bool blackWave;
  public bool otherColour;
  public float scaleMultiplier = 1f;

  private void Start() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void OnEnable()
  {
    this.timer = 0.0f;
    if (this.blackWave)
      this.colour = new Color(0.0f, 0.0f, 0.0f, 1f);
    else if (!this.otherColour)
      this.colour = new Color(1f, 1f, 1f, 1f);
    this.accel = this.accelStart;
    if (this.doNotPositionZ)
      return;
    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, 0.1f);
  }

  private void Update()
  {
    this.timer += Time.deltaTime * this.accel;
    float num = (float) (1.0 + (double) this.timer * 4.0) * this.scaleMultiplier;
    this.transform.localScale = new Vector3(num, num, num);
    this.spriteRenderer.color = this.spriteRenderer.color with
    {
      a = 1f - this.timer
    };
    if ((double) this.timer <= 1.0)
      return;
    if (!this.doNotRecycle)
      this.gameObject.Recycle();
    else
      this.gameObject.SetActive(false);
  }

  private void FixedUpdate()
  {
    this.accel *= 0.95f;
    if ((double) this.accel >= 0.5)
      return;
    this.accel = 0.5f;
  }
}
