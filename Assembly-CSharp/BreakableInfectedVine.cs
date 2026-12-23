// Decompiled with JetBrains decompiler
// Type: BreakableInfectedVine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BreakableInfectedVine : MonoBehaviour
{
  public GameObject[] blobs;
  [Space]
  public GameObject[] effects;
  [Space]
  public int spatterAmount = 5;
  public float spatterSpeedMin = 10f;
  public float spatterSpeedMax = 20f;
  public float spatterAngleMin = 40f;
  public float spatterAngleMax = 140f;
  [Space]
  public float audioPitchMin = 0.8f;
  public float audioPitchMax = 1.1f;
  private bool activated;
  private AudioSource source;
  private VibrationPlayer vibration;

  private void Awake()
  {
    this.source = this.GetComponent<AudioSource>();
    this.vibration = this.GetComponent<VibrationPlayer>();
  }

  private void Start()
  {
    if ((double) Mathf.Abs(this.transform.position.z - 0.004f) <= 1.0)
      return;
    if ((bool) (Object) this.source)
      this.source.enabled = false;
    Collider2D component = this.GetComponent<Collider2D>();
    if ((bool) (Object) component)
      component.enabled = false;
    this.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated)
      return;
    bool flag = false;
    if (collision.tag == "Nail Attack")
      flag = true;
    else if (collision.tag == "Hero Spell")
      flag = true;
    else if (collision.tag == "HeroBox" && HeroController.instance.cState.superDashing)
      flag = true;
    if (!flag)
      return;
    foreach (GameObject blob in this.blobs)
    {
      blob.SetActive(false);
      this.SpawnSpatters(blob.transform.position);
    }
    foreach (GameObject effect in this.effects)
      effect.SetActive(true);
    if ((bool) (Object) this.source)
    {
      this.source.pitch = Random.Range(this.audioPitchMin, this.audioPitchMax);
      this.source.Play();
    }
    if ((bool) (Object) this.vibration)
      this.vibration.Play();
    this.activated = true;
  }

  private void SpawnSpatters(Vector3 position)
  {
    GlobalPrefabDefaults.Instance.SpawnBlood(position, (short) this.spatterAmount, (short) this.spatterAmount, this.spatterSpeedMin, this.spatterSpeedMax, this.spatterAngleMin, this.spatterAngleMax);
  }
}
