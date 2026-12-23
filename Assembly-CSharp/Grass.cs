// Decompiled with JetBrains decompiler
// Type: Grass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class Grass : MonoBehaviour, IHitResponder
{
  private Animator animator;
  private Collider2D bodyCollider;
  private AudioSource audioSource;
  [SerializeField]
  private bool isInfectable;
  [SerializeField]
  private float inertBackgroundThreshold;
  [SerializeField]
  private float inertForegroundThreshold;
  [SerializeField]
  private Color infectedColor;
  [SerializeField]
  private bool preventPushAnimation;
  [SerializeField]
  private GameObject slashImpactPrefab;
  [SerializeField]
  private float slashImpactRotationMin;
  [SerializeField]
  private float slashImpactRotationMax;
  [SerializeField]
  private float slashImpactScale;
  [SerializeField]
  private GameObject infectedCutPrefab0;
  [SerializeField]
  private GameObject infectedCutPrefab1;
  [SerializeField]
  private GameObject cutPrefab0;
  [SerializeField]
  private GameObject cutPrefab1;
  [SerializeField]
  private ParticleSystem childParticleSystem;
  [SerializeField]
  private float childParticleSystemDuration;
  [SerializeField]
  private RandomAudioClipTable pushAudioClipTable;
  [SerializeField]
  private RandomAudioClipTable cutAudioClipTable;
  private static readonly int IdleStateId = Animator.StringToHash("Idle");
  private static readonly int PushStateId = Animator.StringToHash("Push");
  private static readonly int DeadStateId = Animator.StringToHash("Dead");
  private bool isInfected;
  private bool isCut;
  private float childParticleSystemTimer;
  private static List<Grass> grasses;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init() => Grass.grasses = new List<Grass>();

  protected void Reset()
  {
    this.inertBackgroundThreshold = 1.8f;
    this.inertForegroundThreshold = -1.8f;
    this.infectedColor = (Color) new Color32(byte.MaxValue, (byte) 140, (byte) 54, byte.MaxValue);
    this.slashImpactRotationMin = 340f;
    this.slashImpactRotationMax = 380f;
    this.slashImpactScale = 0.6f;
    this.preventPushAnimation = false;
    this.childParticleSystemDuration = 5f;
  }

  protected void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.bodyCollider = this.GetComponent<Collider2D>();
    this.audioSource = this.GetComponent<AudioSource>();
    Grass.grasses.Add(this);
  }

  protected void OnDestroy() => Grass.grasses.Remove(this);

  protected void Start()
  {
    float z = this.transform.position.z;
    if ((double) z > (double) this.inertBackgroundThreshold || (double) z < (double) this.inertForegroundThreshold)
    {
      this.enabled = false;
    }
    else
    {
      this.isInfected = this.isInfectable && (Object) GameObject.FindGameObjectWithTag("Infected Flag") != (Object) null;
      if (this.isInfected)
        FSMActionReplacements.SetMaterialColor((Component) this, this.infectedColor);
      this.animator.Play(Grass.IdleStateId, 0, Random.Range(0.0f, 1f));
    }
  }

  protected void OnTriggerEnter2D(Collider2D other)
  {
    if (this.preventPushAnimation)
      return;
    this.Push(false);
  }

  public void Push(bool isAllGrass)
  {
    if (this.isCut)
      return;
    if (!isAllGrass)
      this.pushAudioClipTable.PlayOneShot(this.audioSource);
    this.animator.Play(Grass.PushStateId, 0, 0.0f);
  }

  public static void PushAll()
  {
    if (Grass.grasses == null)
      return;
    for (int index = 0; index < Grass.grasses.Count; ++index)
      Grass.grasses[index].Push(true);
  }

  public void Hit(HitInstance damageInstance)
  {
    if (damageInstance.DamageDealt <= 0 || this.isCut)
      return;
    this.isCut = true;
    this.bodyCollider.enabled = false;
    FSMActionReplacements.Directions directions = FSMActionReplacements.CheckDirectionWithBrokenBehaviour(0.0f);
    GameObject gameObject = this.slashImpactPrefab.Spawn(this.transform.position, Quaternion.Euler(0.0f, 0.0f, Random.Range(this.slashImpactRotationMin, this.slashImpactRotationMax)));
    gameObject.transform.localScale = new Vector3(directions == FSMActionReplacements.Directions.Left ? -this.slashImpactScale : this.slashImpactScale, this.slashImpactScale, 1f);
    gameObject.transform.localPosition = gameObject.transform.localPosition with
    {
      z = 0.0f
    };
    Quaternion rotation = Quaternion.Euler(-90f, -90f, -0.01f);
    if (this.isInfected)
    {
      if ((Object) this.infectedCutPrefab0 != (Object) null)
        this.infectedCutPrefab0.Spawn(this.transform.position, rotation);
      if ((Object) this.infectedCutPrefab1 != (Object) null)
        this.infectedCutPrefab1.Spawn(this.transform.position, rotation);
    }
    else
    {
      if ((Object) this.cutPrefab0 != (Object) null)
        this.cutPrefab0.Spawn(this.transform.position, rotation);
      if ((Object) this.cutPrefab1 != (Object) null)
        this.cutPrefab1.Spawn(this.transform.position, rotation);
    }
    this.cutAudioClipTable.PlayOneShot(this.audioSource);
    this.animator.Play(Grass.DeadStateId, 0, 0.0f);
    if (!this.isInfected && (Object) this.childParticleSystem != (Object) null)
    {
      this.childParticleSystem.Play();
      this.childParticleSystemTimer = this.childParticleSystemDuration;
      this.enabled = true;
    }
    else
      this.enabled = false;
  }

  protected void Update()
  {
    this.childParticleSystemTimer -= Time.deltaTime;
    if ((double) this.childParticleSystemTimer > 0.0)
      return;
    if ((Object) this.childParticleSystem != (Object) null)
      this.childParticleSystem.Stop();
    this.enabled = false;
  }

  public enum GrassTypes
  {
    White,
    Green,
    SimpleType,
    Rag,
    ChildType,
  }
}
