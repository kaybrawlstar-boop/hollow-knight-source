// Decompiled with JetBrains decompiler
// Type: BreakablePole
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class BreakablePole : MonoBehaviour, IHitResponder
{
  [SerializeField]
  private SpriteRenderer spriteRenderer;
  [SerializeField]
  private Sprite brokenSprite;
  [SerializeField]
  private float inertBackgroundThreshold;
  [SerializeField]
  private float inertForegroundThreshold;
  [SerializeField]
  private AudioSource audioSourcePrefab;
  [SerializeField]
  private RandomAudioClipTable hitClip;
  [SerializeField]
  private GameObject slashImpactPrefab;
  [SerializeField]
  private Rigidbody2D top;

  protected void Reset()
  {
    this.inertBackgroundThreshold = -1f;
    this.inertForegroundThreshold = 1f;
  }

  protected void Start()
  {
    float z = this.transform.position.z;
    if ((double) z >= (double) this.inertBackgroundThreshold && (double) z <= (double) this.inertForegroundThreshold)
      return;
    this.enabled = false;
  }

  public void Hit(HitInstance damageInstance)
  {
    int cardinalDirection = DirectionUtils.GetCardinalDirection(damageInstance.Direction);
    switch (cardinalDirection)
    {
      case 0:
      case 2:
        this.spriteRenderer.sprite = this.brokenSprite;
        Transform transform = this.slashImpactPrefab.Spawn().transform;
        transform.eulerAngles = new Vector3(0.0f, 0.0f, UnityEngine.Random.Range(340f, 380f));
        Vector3 localScale = transform.localScale with
        {
          x = cardinalDirection == 2 ? -1f : 1f,
          y = 1f
        };
        this.hitClip.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
        this.top.gameObject.SetActive(true);
        float num = cardinalDirection == 2 ? (float) UnityEngine.Random.Range(120, 140) : (float) UnityEngine.Random.Range(40, 60);
        this.top.velocity = new Vector2(Mathf.Cos(num * ((float) Math.PI / 180f)), Mathf.Sin(num * ((float) Math.PI / 180f))) * 17f;
        this.enabled = false;
        break;
    }
  }
}
