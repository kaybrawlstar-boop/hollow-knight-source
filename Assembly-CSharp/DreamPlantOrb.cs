// Decompiled with JetBrains decompiler
// Type: DreamPlantOrb
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class DreamPlantOrb : MonoBehaviour
{
  public static DreamPlant plant;
  public BasicSpriteAnimator pickupAnim;
  private Renderer rend;
  private Vector3 initialScale;
  public AudioSource loopSource;
  [Space]
  public AudioSource soundSource;
  public AudioClip collectSound;
  public float basePitch = 0.85f;
  public float increasePitch = 0.025f;
  public float maxPitch = 1.25f;
  public float pitchReturnDelay = 3f;
  private static float currentPitch;
  private static float pitchReturnTime;
  [Space]
  public GameObject whiteFlash;
  [Space]
  public ParticleSystem pickupParticles;
  [Space]
  public ParticleSystem trailParticles;
  public ParticleSystem activateParticles;
  [Space]
  public AnimationCurve spread1Curve;
  public AnimationCurve spread2Curve;
  private bool pickedUp;
  private bool canPickup;
  private bool isActive;
  private bool didEverSetSaveState;
  private Coroutine spreadRoutine;

  private void Awake()
  {
    this.rend = this.GetComponent<Renderer>();
    PersistentBoolItem persist = this.GetComponent<PersistentBoolItem>();
    if (!(bool) (Object) persist)
      return;
    persist.OnGetSaveState += (PersistentBoolItem.BoolRefEvent) ((ref bool value) => value = this.pickedUp);
    persist.OnSetSaveState += (PersistentBoolItem.BoolEvent) (value =>
    {
      if (this.didEverSetSaveState)
        return;
      this.pickedUp = value;
      this.didEverSetSaveState = true;
      persist.enabled = false;
    });
    persist.PreSetup();
  }

  private void Start()
  {
    this.SetActive(false);
    this.initialScale = this.transform.localScale;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.isActive || this.pickedUp || !this.canPickup || !(collision.tag == "Player"))
      return;
    GameManager.instance.IncrementPlayerDataInt("dreamOrbs");
    EventRegister.SendEvent("DREAM ORB COLLECT");
    if ((bool) (Object) this.soundSource && (bool) (Object) this.collectSound)
    {
      if ((double) DreamPlantOrb.currentPitch <= 0.0 || (double) Time.time >= (double) DreamPlantOrb.pitchReturnTime)
        DreamPlantOrb.currentPitch = this.basePitch;
      if ((double) DreamPlantOrb.currentPitch > (double) this.maxPitch)
        DreamPlantOrb.currentPitch = this.maxPitch;
      this.soundSource.pitch = DreamPlantOrb.currentPitch;
      this.soundSource.PlayOneShot(this.collectSound);
      DreamPlantOrb.currentPitch += this.increasePitch;
      DreamPlantOrb.pitchReturnTime = Time.time + this.pitchReturnDelay;
    }
    if ((bool) (Object) this.pickupParticles)
      this.pickupParticles.gameObject.SetActive(true);
    if ((bool) (Object) this.whiteFlash)
      this.whiteFlash.gameObject.SetActive(true);
    if ((bool) (Object) this.pickupAnim)
    {
      this.pickupAnim.gameObject.SetActive(true);
      this.StartCoroutine((IEnumerator) this.DisableAfterTime(this.pickupAnim.gameObject, this.pickupAnim.Length));
    }
    PersistentBoolItem component = this.GetComponent<PersistentBoolItem>();
    if ((bool) (Object) component)
      component.enabled = true;
    this.pickedUp = true;
    this.Disable();
  }

  public void Show()
  {
    if (this.pickedUp)
      return;
    this.SetActive(true);
    DreamPlantOrb.plant.AddOrbCount();
    this.spreadRoutine = this.StartCoroutine((IEnumerator) this.Spread());
  }

  private void SetActive(bool value)
  {
    this.isActive = value;
    if ((bool) (Object) this.rend)
      this.rend.enabled = value;
    if (!(bool) (Object) this.loopSource)
      return;
    this.loopSource.enabled = value;
  }

  private IEnumerator Spread()
  {
    if ((bool) (Object) this.rend)
      this.rend.enabled = false;
    yield return (object) null;
    this.transform.localScale = this.initialScale.MultiplyElements(new Vector3(0.5f, 0.5f, 1f));
    Vector3 position = DreamPlantOrb.plant.transform.position with
    {
      z = Random.Range(3f / 1000f, 0.004f)
    };
    position.x += (float) Random.Range(-1, 1);
    position.y += (float) Random.Range(-3, -2);
    Vector3 initialPos = this.transform.position with
    {
      z = 3f / 1000f
    };
    this.transform.position = position;
    if ((bool) (Object) this.rend)
      this.rend.enabled = true;
    if ((bool) (Object) this.trailParticles)
      this.trailParticles.gameObject.SetActive(true);
    Vector3 vector3 = (initialPos - this.transform.position) with
    {
      z = 0.0f
    };
    vector3.Normalize();
    vector3 *= Random.Range(2f, 10f);
    yield return (object) this.StartCoroutine((IEnumerator) this.TweenPosition(this.transform.position + vector3, 1f, this.spread1Curve));
    yield return (object) new WaitForSeconds(Random.Range(1f, 1.5f));
    yield return (object) this.StartCoroutine((IEnumerator) this.TweenPosition(initialPos, 1f, this.spread2Curve));
    this.transform.localScale = this.initialScale.MultiplyElements(new Vector3(1f, 1f, 1f));
    if ((bool) (Object) this.whiteFlash)
      this.whiteFlash.gameObject.SetActive(true);
    if ((bool) (Object) this.activateParticles)
      this.activateParticles.gameObject.SetActive(true);
    if ((bool) (Object) this.trailParticles)
      this.trailParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    this.canPickup = true;
  }

  private void Disable()
  {
    this.pickedUp = true;
    if ((Object) DreamPlantOrb.plant != (Object) null)
      DreamPlantOrb.plant.RemoveOrbCount();
    this.SetActive(false);
    if (this.spreadRoutine == null)
      return;
    this.StopCoroutine(this.spreadRoutine);
  }

  private IEnumerator DisableAfterTime(GameObject obj, float time)
  {
    yield return (object) new WaitForSeconds(time);
    obj.SetActive(false);
  }

  private IEnumerator TweenPosition(Vector3 position, float time, AnimationCurve curve)
  {
    Vector3 startPos = this.transform.position;
    for (float elapsed = 0.0f; (double) elapsed <= (double) time; elapsed += Time.deltaTime)
    {
      this.transform.position = Vector3.Lerp(startPos, position, curve.Evaluate(elapsed / time));
      yield return (object) null;
    }
    this.transform.position = position;
  }
}
