// Decompiled with JetBrains decompiler
// Type: VinePlatformCut
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class VinePlatformCut : MonoBehaviour
{
  public Rigidbody2D body;
  [Space]
  public GameObject sprites;
  [Space]
  public GameObject cutParticles;
  public GameObject cutPointParticles;
  public GameObject cutEffectPrefab;
  [Space]
  public AudioClip cutSound;
  private bool activated;
  private VinePlatform platform;
  private AudioSource audioSource;
  private Collider2D col;

  private void Awake()
  {
    this.platform = this.GetComponentInParent<VinePlatform>();
    this.audioSource = this.GetComponentInParent<AudioSource>();
    this.col = this.GetComponent<Collider2D>();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated || !(collision.tag == "Nail Attack"))
      return;
    double y1 = (double) collision.transform.position.y;
    Bounds bounds = this.col.bounds;
    double y2 = (double) bounds.min.y;
    if (y1 < y2)
      return;
    double y3 = (double) collision.transform.position.y;
    bounds = this.col.bounds;
    double y4 = (double) bounds.max.y;
    if (y3 > y4)
      return;
    float num = PlayMakerFSM.FindFsmOnGameObject(collision.gameObject, "damages_enemy").FsmVariables.FindFsmFloat("direction").Value;
    if ((double) num >= 45.0 && ((double) num < 135.0 || (double) num >= 225.0 && (double) num < 360.0))
      return;
    Vector3 position = this.cutPointParticles.transform.position with
    {
      y = collision.transform.position.y
    };
    if ((bool) (Object) this.cutEffectPrefab)
      this.cutEffectPrefab.Spawn(position);
    if ((bool) (Object) this.cutPointParticles)
    {
      this.cutPointParticles.transform.position = position;
      this.cutPointParticles.SetActive(true);
    }
    this.Cut();
  }

  public void Cut()
  {
    this.activated = true;
    if ((bool) (Object) this.body)
      this.body.isKinematic = false;
    if ((bool) (Object) this.cutParticles)
      this.cutParticles.SetActive(true);
    if ((bool) (Object) this.platform.enemyDetector)
      this.platform.enemyDetector.gameObject.SetActive(true);
    this.platform.respondOnLand = false;
    if (this.platform.landRoutine != null)
      this.StopCoroutine(this.platform.landRoutine);
    if ((bool) (Object) this.audioSource && (bool) (Object) this.cutSound)
      this.audioSource.PlayOneShot(this.cutSound);
    this.Disable();
  }

  public void Disable(bool disableAll = false)
  {
    if (disableAll)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      if (!(bool) (Object) this.sprites)
        return;
      this.sprites.SetActive(false);
    }
  }
}
