// Decompiled with JetBrains decompiler
// Type: LiftPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class LiftPlatform : MonoBehaviour
{
  public GameObject part1;
  public GameObject part2;
  public ParticleSystem dustParticle;
  public AudioSource audioSource;
  private float part1_start_y;
  private float part2_start_y;
  private int state;
  private float timer;

  private void Start()
  {
    this.part1_start_y = this.part1.transform.position.y;
    this.part2_start_y = this.part2.transform.position.y;
  }

  private void Update()
  {
    if (this.state == 1)
    {
      if ((double) this.timer < 0.11999999731779099)
      {
        this.part1.transform.position = new Vector3(this.part1.transform.position.x, this.part1_start_y - this.timer * 0.75f, this.part1.transform.position.z);
        this.part2.transform.position = new Vector3(this.part2.transform.position.x, this.part2_start_y - this.timer * 0.75f, this.part2.transform.position.z);
        this.timer += Time.deltaTime;
      }
      else
      {
        this.part1.transform.position = new Vector3(this.part1.transform.position.x, this.part1_start_y - 0.09f, this.part1.transform.position.z);
        this.part2.transform.position = new Vector3(this.part2.transform.position.x, this.part2_start_y - 0.09f, this.part2.transform.position.z);
        this.state = 2;
        this.timer = 0.12f;
      }
    }
    if (this.state != 2)
      return;
    if ((double) this.timer > 0.0)
    {
      this.part1.transform.position = new Vector3(this.part1.transform.position.x, this.part1_start_y - this.timer * 0.75f, this.part1.transform.position.z);
      this.part2.transform.position = new Vector3(this.part2.transform.position.x, this.part2_start_y - this.timer * 0.75f, this.part2.transform.position.z);
      this.timer -= Time.deltaTime;
    }
    else
    {
      this.part1.transform.position = new Vector3(this.part1.transform.position.x, this.part1_start_y, this.part1.transform.position.z);
      this.part2.transform.position = new Vector3(this.part2.transform.position.x, this.part2_start_y, this.part2.transform.position.z);
      this.state = 0;
    }
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (this.state != 0 || collision.collider.gameObject.layer == 16 /*0x10*/ || collision.collider.gameObject.layer == 18 || (double) collision.GetSafeContact().Normal.y >= 0.10000000149011612)
      return;
    this.audioSource.pitch = Random.Range(0.85f, 1.15f);
    this.audioSource.Play();
    this.dustParticle.Play();
    this.state = 1;
    this.timer = 0.0f;
  }
}
