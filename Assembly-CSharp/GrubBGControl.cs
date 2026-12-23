// Decompiled with JetBrains decompiler
// Type: GrubBGControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class GrubBGControl : MonoBehaviour
{
  public int grubNumber;
  [Space]
  public TriggerEnterEvent waveRegion;
  [Space]
  public AudioSource audioSourcePrefab;
  public AudioEventRandom idleSounds;
  public AudioEventRandom waveSounds;
  private Coroutine idleRoutine;
  private Coroutine waveRoutine;
  private tk2dSpriteAnimator anim;

  private void Awake() => this.anim = this.GetComponent<tk2dSpriteAnimator>();

  private void Start()
  {
    if (this.grubNumber > GameManager.instance.GetPlayerDataInt("grubsCollected"))
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      this.idleRoutine = this.StartCoroutine((IEnumerator) this.Idle());
      if (!(bool) (Object) this.waveRegion)
        return;
      this.waveRegion.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((col, sender) =>
      {
        if (this.waveRoutine != null)
          return;
        this.waveRoutine = this.StartCoroutine((IEnumerator) this.Wave());
      });
    }
  }

  private IEnumerator Idle()
  {
    this.anim.Play("Home Bounce");
    while (true)
    {
      yield return (object) new WaitForSeconds(Random.Range(3f, 10f));
      this.idleSounds.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    }
  }

  private IEnumerator Wave()
  {
    if (this.idleRoutine != null)
      this.StopCoroutine(this.idleRoutine);
    this.waveSounds.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position with
    {
      z = 0.0f
    });
    yield return (object) this.StartCoroutine((IEnumerator) this.anim.PlayAnimWait("Home Wave"));
    this.waveRoutine = (Coroutine) null;
    this.idleRoutine = this.StartCoroutine((IEnumerator) this.Idle());
  }
}
