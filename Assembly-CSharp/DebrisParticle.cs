// Decompiled with JetBrains decompiler
// Type: DebrisParticle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
[RequireComponent(typeof (tk2dSprite))]
public class DebrisParticle : MonoBehaviour
{
  private Rigidbody2D body;
  private tk2dSprite sprite;
  [SerializeField]
  private string[] randomSpriteIds;
  [SerializeField]
  private float startZ;
  [SerializeField]
  private float scaleMin;
  [SerializeField]
  private float scaleMax;
  [SerializeField]
  private float blackChance;
  private bool didSpin;

  protected void Reset()
  {
    this.startZ = 0.019f;
    this.scaleMin = 1.25f;
    this.scaleMax = 2f;
    this.blackChance = 0.333333343f;
  }

  protected void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.sprite = this.GetComponent<tk2dSprite>();
  }

  protected void OnEnable()
  {
    if (this.randomSpriteIds.Length != 0)
      this.sprite.SetSprite(this.sprite.Collection, this.randomSpriteIds[Random.Range(0, this.randomSpriteIds.Length)]);
    Vector3 position = this.transform.position with
    {
      z = this.startZ
    };
    this.transform.position = position;
    float num = Random.Range(this.scaleMin, this.scaleMax);
    this.transform.localScale = this.transform.localScale with
    {
      x = num,
      y = num
    };
    if ((double) Random.Range(0.0f, 1f) < (double) this.blackChance)
    {
      this.sprite.color = Color.black;
      position.z -= 0.05f;
      this.transform.position = position;
    }
    else
      this.sprite.color = Color.white;
    this.didSpin = false;
  }

  protected void Update()
  {
    if (this.didSpin)
      return;
    this.didSpin = true;
    this.body.AddTorque(-this.body.velocity.x, ForceMode2D.Force);
  }
}
