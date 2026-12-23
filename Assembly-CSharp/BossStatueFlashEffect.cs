// Decompiled with JetBrains decompiler
// Type: BossStatueFlashEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BossStatueFlashEffect : MonoBehaviour
{
  public SpriteRenderer templateSprite;
  public GameObject statueSpritesParent;
  private SpriteRenderer[] statueSprites;
  public GameObject inspect;
  public TriggerEnterEvent triggerEvent;
  private BossStatue parentStatue;
  private Animator animator;
  private Material mat;
  private MaterialPropertyBlock propBlock;

  public event BossStatueFlashEffect.FlashCompleteDelegate OnFlashBegin;

  private void Awake()
  {
    this.parentStatue = this.GetComponentInParent<BossStatue>();
    this.animator = this.GetComponent<Animator>();
  }

  private void Start()
  {
    if ((bool) (Object) this.templateSprite)
    {
      this.templateSprite.transform.localPosition += new Vector3(0.0f, -2000f, 0.0f);
      this.mat = new Material(this.templateSprite.sharedMaterial);
    }
    if (!this.parentStatue.StatueState.hasBeenSeen && !this.parentStatue.isAlwaysUnlocked)
    {
      if ((bool) (Object) this.statueSpritesParent)
      {
        this.statueSprites = this.statueSpritesParent.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer statueSprite in this.statueSprites)
        {
          statueSprite.color = Color.clear;
          statueSprite.sharedMaterial = this.mat;
        }
      }
      if ((bool) (Object) this.triggerEvent)
      {
        TriggerEnterEvent.CollisionEvent temp = (TriggerEnterEvent.CollisionEvent) null;
        temp = (TriggerEnterEvent.CollisionEvent) ((collider, sender) =>
        {
          this.gameObject.SetActive(true);
          this.statueSpritesParent.SetActive(true);
          if ((bool) (Object) this.inspect)
            this.inspect.SetActive(false);
          this.StartCoroutine((IEnumerator) this.FlashRoutine());
          this.triggerEvent.OnTriggerEntered -= temp;
        });
        this.triggerEvent.OnTriggerEntered += temp;
      }
    }
    this.propBlock = new MaterialPropertyBlock();
    this.gameObject.SetActive(false);
  }

  private IEnumerator FlashRoutine()
  {
    if (this.OnFlashBegin != null)
      this.OnFlashBegin();
    this.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    float duration = this.animator.GetCurrentAnimatorStateInfo(0).length;
    for (float elapsed = 0.0f; (double) elapsed <= (double) duration; elapsed += Time.deltaTime)
    {
      foreach (SpriteRenderer statueSprite in this.statueSprites)
        statueSprite.color = this.templateSprite.color;
      this.templateSprite.GetPropertyBlock(this.propBlock);
      this.mat.SetFloat("_FlashAmount", this.propBlock.GetFloat("_FlashAmount"));
      yield return (object) null;
    }
    yield return (object) null;
    this.animator.enabled = false;
    SpriteFadeMaterial component = this.statueSpritesParent.GetComponent<SpriteFadeMaterial>();
    if ((bool) (Object) component)
      component.FadeBack();
  }

  public void FlashApex()
  {
    if ((bool) (Object) this.inspect)
      this.inspect.SetActive(true);
    this.parentStatue.SetPlaquesVisible(true);
  }

  public delegate void FlashCompleteDelegate();
}
