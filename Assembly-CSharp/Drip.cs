// Decompiled with JetBrains decompiler
// Type: Drip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class Drip : MonoBehaviour
{
  public float minWaitTime = 1f;
  public float maxWaitTime = 7f;
  public GameObject idleSprite;
  public GameObject dripSprite;
  private Animator dripAnimator;
  public Transform dripSpawnPoint;
  public float dripDelay = 0.6f;
  public GameObject dripPrefab;

  private void Awake() => this.dripAnimator = this.dripSprite.GetComponent<Animator>();

  private void Start() => this.StartCoroutine((IEnumerator) this.DripRoutine());

  private IEnumerator DripRoutine()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(Random.Range(this.minWaitTime, this.maxWaitTime));
      this.idleSprite.SetActive(false);
      this.dripSprite.SetActive(true);
      this.StartCoroutine((IEnumerator) this.DropDrip());
      yield return (object) new WaitForSeconds(this.dripAnimator.GetCurrentAnimatorStateInfo(0).length);
      this.idleSprite.SetActive(true);
      this.dripSprite.SetActive(false);
    }
  }

  private IEnumerator DropDrip()
  {
    yield return (object) new WaitForSeconds(this.dripDelay);
    this.dripPrefab.Spawn(this.dripSpawnPoint.position).transform.SetPositionZ(3f / 1000f);
  }
}
