// Decompiled with JetBrains decompiler
// Type: GrassBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GrassBehaviour : MonoBehaviour
{
  [Header("Animation")]
  public float walkReactAmount = 1f;
  public AnimationCurve walkReactCurve;
  public float walkReactLength;
  [Space]
  public float attackReactAmount = 2f;
  public AnimationCurve attackReactCurve;
  public float attackReactLength;
  [Space]
  public string pushAnim = "Push";
  private Animator animator;
  [Header("Sound")]
  public AudioClip[] pushSounds;
  public AudioClip[] cutPushSounds;
  public AudioClip[] cutSounds;
  private AudioSource source;
  [Header("Extra")]
  public Color infectedColor = Color.white;
  public bool neverInfected;
  private static bool colorSet = false;
  private AnimationCurve curve;
  private float animLength = 2f;
  private float animElapsed;
  private float pushAmount = 1f;
  private float pushDirection;
  private bool returned = true;
  private bool cutFirstFrame;
  private bool isCut;
  private float pushAmountError;
  private Rigidbody2D player;
  private Vector3 oldPlayerPos;
  private SpriteRenderer[] renderers;
  private static Dictionary<string, Material> sharedMaterials = new Dictionary<string, Material>();
  private static int grassCount = 0;
  private Material sharedMaterial;
  private MaterialPropertyBlock propertyBlock;

  public Material SharedMaterial => this.sharedMaterial;

  private void Awake()
  {
    this.source = this.GetComponent<AudioSource>();
    this.animator = this.GetComponentInChildren<Animator>();
    this.propertyBlock = new MaterialPropertyBlock();
  }

  private void Start()
  {
    if ((double) Mathf.Abs(this.transform.position.z - 0.004f) > 1.7999999523162842)
    {
      GrassCut component = this.GetComponent<GrassCut>();
      if ((bool) (Object) component)
        Object.Destroy((Object) component);
      foreach (Object componentsInChild in this.GetComponentsInChildren<Collider2D>())
        Object.Destroy(componentsInChild);
    }
    this.renderers = this.GetComponentsInChildren<SpriteRenderer>(true);
    if (this.renderers.Length != 0)
    {
      string key = this.renderers[0].material.name + (this.neverInfected ? "_neverInfected" : "");
      if (GrassBehaviour.sharedMaterials.ContainsKey(key))
        this.sharedMaterial = GrassBehaviour.sharedMaterials[key];
      if (!(bool) (Object) this.sharedMaterial)
      {
        this.sharedMaterial = new Material(this.renderers[0].material);
        GrassBehaviour.sharedMaterials[key] = this.sharedMaterial;
      }
    }
    if ((bool) (Object) this.sharedMaterial)
    {
      foreach (Renderer renderer in this.renderers)
        renderer.sharedMaterial = this.sharedMaterial;
    }
    if (!GrassBehaviour.colorSet && !this.neverInfected)
      this.StartCoroutine((IEnumerator) this.DelayedInfectedCheck());
    this.pushAmountError = Random.Range(-0.01f, 0.01f);
    foreach (Renderer renderer in this.renderers)
      this.SetPushAmount(renderer, this.pushAmountError);
    this.transform.SetPositionZ(this.transform.position.z + Random.Range(-0.0001f, 0.0001f));
  }

  private void OnEnable() => ++GrassBehaviour.grassCount;

  private void OnDisable()
  {
    --GrassBehaviour.grassCount;
    if (GrassBehaviour.colorSet)
    {
      GrassBehaviour.colorSet = false;
      this.sharedMaterial = (Material) null;
    }
    if (GrassBehaviour.grassCount > 0)
      return;
    GrassBehaviour.sharedMaterials.Clear();
  }

  private IEnumerator DelayedInfectedCheck()
  {
    yield return (object) null;
    if ((bool) (Object) this.sharedMaterial && (bool) (Object) GameObject.FindWithTag("Infected Flag"))
    {
      GrassBehaviour.colorSet = true;
      this.sharedMaterial.color = this.infectedColor;
      foreach (Renderer renderer in this.renderers)
        renderer.sharedMaterial = this.sharedMaterial;
    }
  }

  private void LateUpdate()
  {
    if (this.returned)
      return;
    float num = this.curve.Evaluate(this.animElapsed / this.animLength) * this.pushAmount * this.pushDirection * Mathf.Sign(this.transform.localScale.x) + this.pushAmountError;
    foreach (Renderer renderer in this.renderers)
      this.SetPushAmount(renderer, num);
    if ((double) this.animElapsed >= (double) this.animLength)
    {
      this.returned = true;
      if ((bool) (Object) this.animator && this.animator.HasParameter(this.pushAnim, new AnimatorControllerParameterType?(AnimatorControllerParameterType.Bool)))
        this.animator.SetBool(this.pushAnim, false);
    }
    this.animElapsed += Time.deltaTime;
  }

  private void FixedUpdate()
  {
    if (!(bool) (Object) this.player || !this.returned || (double) Mathf.Abs(this.player.velocity.x) < 0.10000000149011612)
      return;
    this.pushDirection = Mathf.Sign(this.player.velocity.x);
    this.returned = false;
    this.animElapsed = 0.0f;
    this.pushAmount = this.walkReactAmount;
    this.curve = this.walkReactCurve;
    this.animLength = this.walkReactLength;
    this.PlayRandomSound(this.isCut ? this.cutPushSounds : this.pushSounds);
    if (!(bool) (Object) this.animator)
      return;
    if (this.animator.HasParameter(this.pushAnim, new AnimatorControllerParameterType?(AnimatorControllerParameterType.Bool)))
    {
      this.animator.SetBool(this.pushAnim, true);
    }
    else
    {
      if (!this.animator.HasParameter(this.pushAnim, new AnimatorControllerParameterType?(AnimatorControllerParameterType.Trigger)))
        return;
      this.animator.SetTrigger(this.pushAnim);
    }
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.returned)
      return;
    this.pushDirection = Mathf.Sign(this.transform.position.x - collision.transform.position.x);
    this.returned = false;
    this.animElapsed = 0.0f;
    if (GrassCut.ShouldCut(collision))
    {
      this.pushAmount = this.attackReactAmount;
      this.curve = this.attackReactCurve;
      this.animLength = this.attackReactLength;
      this.PlayRandomSound(this.isCut ? this.cutPushSounds : this.pushSounds);
    }
    else
    {
      this.pushAmount = this.walkReactAmount;
      this.curve = this.walkReactCurve;
      this.animLength = this.walkReactLength;
      if (collision.tag == "Player")
        this.player = collision.GetComponent<Rigidbody2D>();
      this.PlayRandomSound(this.isCut ? this.cutPushSounds : this.pushSounds);
    }
    if (!(bool) (Object) this.animator || !this.animator.HasParameter(this.pushAnim))
      return;
    this.animator.SetBool(this.pushAnim, true);
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (!(collision.tag == "Player"))
      return;
    this.player = (Rigidbody2D) null;
  }

  public void CutReact(Collider2D collision)
  {
    if (!this.isCut)
    {
      this.pushDirection = Mathf.Sign(this.transform.position.x - collision.transform.position.x);
      this.returned = false;
      this.animElapsed = 0.0f;
      this.cutFirstFrame = true;
      this.pushAmount = this.attackReactAmount;
      this.curve = this.attackReactCurve;
      this.animLength = this.attackReactLength;
    }
    this.PlayRandomSound(this.cutSounds);
    this.isCut = true;
  }

  public void WindReact(Collider2D collision)
  {
    if (!this.returned)
      return;
    this.pushDirection = Mathf.Sign(this.transform.position.x - collision.transform.position.x);
    this.returned = false;
    this.animElapsed = 0.0f;
    this.pushAmount = this.walkReactAmount;
    this.curve = this.walkReactCurve;
    this.animLength = this.walkReactLength;
    this.PlayRandomSound(this.isCut ? this.cutPushSounds : this.pushSounds);
  }

  private void PlayRandomSound(AudioClip[] clips)
  {
    if (!(bool) (Object) this.source || clips.Length == 0)
      return;
    this.source.PlayOneShot(clips[Random.Range(0, clips.Length)]);
  }

  private void SetPushAmount(Renderer rend, float value)
  {
    rend.GetPropertyBlock(this.propertyBlock);
    this.propertyBlock.SetFloat("_PushAmount", value);
    rend.SetPropertyBlock(this.propertyBlock);
  }
}
