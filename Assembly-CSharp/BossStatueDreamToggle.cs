// Decompiled with JetBrains decompiler
// Type: BossStatueDreamToggle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BossStatueDreamToggle : MonoBehaviour, IBossStatueToggle
{
  public GameObject litPieces;
  public ParticleSystem[] particles;
  public GameObject dreamImpactPrefab;
  public Vector3 dreamImpactScale = new Vector3(4f, 4f, 1f);
  public Transform dreamImpactPoint;
  private bool canToggle = true;
  private ColorFader[] colorFaders;
  private int waitingForFade;
  public GameObject dreamBurstEffectPrefab;
  public GameObject dreamBurstEffectOffPrefab;
  public Transform dreamBurstSpawnPoint;
  private GameObject dreamBurstEffect;
  private GameObject dreamBurstEffectOff;
  private BossStatue bossStatue;

  private void OnEnable()
  {
    if (!(bool) (Object) this.bossStatue || this.bossStatue.UsingDreamVersion)
      return;
    foreach (ParticleSystem particle in this.particles)
      particle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
  }

  private void Start()
  {
    if ((bool) (Object) this.litPieces)
    {
      this.litPieces.SetActive(true);
      if (!(bool) (Object) this.bossStatue || !this.bossStatue.UsingDreamVersion)
        this.litPieces.SetActive(false);
      this.colorFaders = this.litPieces.GetComponentsInChildren<ColorFader>(true);
      foreach (ColorFader colorFader in this.colorFaders)
        colorFader.OnFadeEnd += (ColorFader.FadeEndEvent) (up =>
        {
          if (up)
            return;
          --this.waitingForFade;
        });
    }
    if ((bool) (Object) this.dreamBurstEffectPrefab)
    {
      this.dreamBurstEffect = Object.Instantiate<GameObject>(this.dreamBurstEffectPrefab, this.dreamBurstSpawnPoint);
      this.dreamBurstEffect.transform.localPosition = Vector3.zero;
      this.dreamBurstEffect.SetActive(false);
    }
    if (!(bool) (Object) this.dreamBurstEffectOffPrefab)
      return;
    this.dreamBurstEffectOff = Object.Instantiate<GameObject>(this.dreamBurstEffectOffPrefab, this.dreamBurstSpawnPoint);
    this.dreamBurstEffectOff.transform.localPosition = Vector3.zero;
    this.dreamBurstEffectOff.SetActive(false);
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.gameObject.activeInHierarchy || !this.canToggle || !(bool) (Object) this.bossStatue || !(collision.tag == "Dream Attack"))
      return;
    bool flag = !this.bossStatue.UsingDreamVersion;
    this.bossStatue.SetDreamVersion(flag);
    if ((bool) (Object) this.dreamImpactPoint && (bool) (Object) this.dreamImpactPrefab)
      this.dreamImpactPrefab.Spawn(this.dreamImpactPoint.position).transform.localScale = this.dreamImpactScale;
    if ((bool) (Object) this.dreamBurstEffect)
      this.dreamBurstEffect.SetActive(flag);
    if ((bool) (Object) this.dreamBurstEffectOff)
      this.dreamBurstEffectOff.SetActive(!flag);
    this.StartCoroutine((IEnumerator) this.Fade(this.bossStatue.UsingDreamVersion));
  }

  private IEnumerator Fade(bool usingDreamVersion)
  {
    if (usingDreamVersion)
    {
      foreach (ParticleSystem particle in this.particles)
        particle.Play();
    }
    else
    {
      foreach (ParticleSystem particle in this.particles)
        particle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
    if ((bool) (Object) this.litPieces)
      this.litPieces.SetActive(true);
    foreach (ColorFader colorFader in this.colorFaders)
    {
      if (!usingDreamVersion)
        ++this.waitingForFade;
      int num = usingDreamVersion ? 1 : 0;
      colorFader.Fade(num != 0);
    }
    if (!usingDreamVersion)
    {
      while (this.waitingForFade > 0)
        yield return (object) null;
      if ((bool) (Object) this.litPieces)
        this.litPieces.SetActive(false);
    }
  }

  public void SetOwner(BossStatue statue)
  {
    this.bossStatue = statue;
    if (!this.bossStatue.UsingDreamVersion)
    {
      foreach (ParticleSystem particle in this.particles)
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
    else
    {
      if ((bool) (Object) this.litPieces)
        this.litPieces.SetActive(true);
      foreach (ColorFader colorFader in this.colorFaders)
        colorFader.Fade(true);
    }
  }

  public void SetState(bool value)
  {
    this.canToggle = value;
    if (value)
      return;
    this.gameObject.SetActive(this.canToggle);
  }
}
