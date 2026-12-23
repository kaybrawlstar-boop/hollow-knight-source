// Decompiled with JetBrains decompiler
// Type: Breakable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class Breakable : MonoBehaviour, IHitResponder
{
  private Collider2D bodyCollider;
  [Tooltip("Renderer which presents the undestroyed object.")]
  [SerializeField]
  private Renderer wholeRenderer;
  [Tooltip("List of child game objects which also represent the whole object.")]
  [SerializeField]
  private GameObject[] wholeParts;
  [Tooltip("List of child game objects which represent remnants that remain static after destruction.")]
  [SerializeField]
  private GameObject[] remnantParts;
  [SerializeField]
  private List<GameObject> debrisParts;
  [SerializeField]
  private float angleOffset = -60f;
  [Tooltip("Breakables behind this threshold are inert.")]
  [SerializeField]
  private float inertBackgroundThreshold;
  [Tooltip("Breakables in front of this threshold are inert.")]
  [SerializeField]
  private float inertForegroundThreshold;
  [Tooltip("Breakable effects are spawned at this offset.")]
  [SerializeField]
  private Vector3 effectOffset;
  [Tooltip("Prefab to spawn for audio.")]
  [SerializeField]
  private AudioSource audioSourcePrefab;
  [Tooltip("Table of audio clips to play upon break.")]
  [SerializeField]
  private AudioEvent breakAudioEvent;
  [Tooltip("Table of audio clips to play upon break.")]
  [SerializeField]
  private RandomAudioClipTable breakAudioClipTable;
  [Tooltip("Prefab to spawn when hit from a non-down angle.")]
  [SerializeField]
  private Transform dustHitRegularPrefab;
  [Tooltip("Prefab to spawn when hit from a down angle.")]
  [SerializeField]
  private Transform dustHitDownPrefab;
  [Tooltip("Prefab to spawn when hit from a down angle.")]
  [SerializeField]
  private float flingSpeedMin;
  [Tooltip("Prefab to spawn when hit from a down angle.")]
  [SerializeField]
  private float flingSpeedMax;
  [Tooltip("Strike effect prefab to spawn.")]
  [SerializeField]
  private Transform strikeEffectPrefab;
  [Tooltip("Nail hit prefab to spawn.")]
  [SerializeField]
  private Transform nailHitEffectPrefab;
  [Tooltip("Spell hit effect prefab to spawn.")]
  [SerializeField]
  private Transform spellHitEffectPrefab;
  [Tooltip("Legacy flag that was set but has always been broken but is no longer used?")]
  [SerializeField]
  private bool preventParticleRotation;
  [Tooltip("Object to send HIT event to.")]
  [SerializeField]
  private GameObject hitEventReciever;
  [Tooltip("Forward break effect to sibling FSMs.")]
  [SerializeField]
  private bool forwardBreakEvent;
  [Space]
  public Probability.ProbabilityGameObject[] containingParticles;
  public Breakable.FlingObject[] flingObjectRegister;
  private bool isBroken;

  protected void Reset()
  {
    this.inertBackgroundThreshold = 1f;
    this.inertForegroundThreshold = -1f;
    this.effectOffset = new Vector3(0.0f, 0.5f, 0.0f);
    this.flingSpeedMin = 10f;
    this.flingSpeedMax = 17f;
  }

  protected void Awake()
  {
    this.bodyCollider = this.GetComponent<Collider2D>();
    PersistentBoolItem component = this.GetComponent<PersistentBoolItem>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.OnGetSaveState += (PersistentBoolItem.BoolRefEvent) ((ref bool val) => val = this.isBroken);
    component.OnSetSaveState += (PersistentBoolItem.BoolEvent) (val =>
    {
      this.isBroken = val;
      if (!this.isBroken)
        return;
      this.SetStaticPartsActivation(true);
    });
  }

  protected void Start()
  {
    this.CreateAdditionalDebrisParts(this.debrisParts);
    float z = this.transform.position.z;
    if ((double) z > (double) this.inertBackgroundThreshold || (double) z < (double) this.inertForegroundThreshold)
    {
      BoxCollider2D component = this.GetComponent<BoxCollider2D>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        component.enabled = false;
      UnityEngine.Object.Destroy((UnityEngine.Object) this);
    }
    else
    {
      for (int index = 0; index < this.remnantParts.Length; ++index)
      {
        GameObject remnantPart = this.remnantParts[index];
        if ((UnityEngine.Object) remnantPart != (UnityEngine.Object) null && remnantPart.activeSelf)
          remnantPart.SetActive(false);
      }
      this.angleOffset *= Mathf.Sign(this.transform.localScale.x);
    }
  }

  protected virtual void CreateAdditionalDebrisParts(List<GameObject> debrisParts)
  {
  }

  public void BreakSelf()
  {
    if (this.isBroken)
      return;
    this.Break(70f, 110f, 1f);
  }

  public void Hit(HitInstance damageInstance)
  {
    if (this.isBroken)
      return;
    float impactAngle = damageInstance.Direction;
    float impactMultiplier = damageInstance.MagnitudeMultiplier;
    if (damageInstance.AttackType == AttackTypes.Spell)
    {
      this.spellHitEffectPrefab.Spawn<Transform>(this.transform.position).SetPositionZ(0.0031f);
    }
    else
    {
      if (damageInstance.AttackType != AttackTypes.Nail && damageInstance.AttackType != AttackTypes.Generic)
      {
        impactAngle = 90f;
        impactMultiplier = 1f;
      }
      this.strikeEffectPrefab.Spawn<Transform>(this.transform.position);
      Breakable.SpawnNailHitEffect(this.nailHitEffectPrefab, (damageInstance.Source.transform.position + this.transform.position) * 0.5f, impactAngle);
    }
    int cardinalDirection = DirectionUtils.GetCardinalDirection(damageInstance.Direction);
    Transform prefab = this.dustHitRegularPrefab;
    float flingAngleMin;
    float flingAngleMax;
    Vector3 euler;
    switch (cardinalDirection)
    {
      case 0:
        flingAngleMin = 30f;
        flingAngleMax = 70f;
        euler = new Vector3(0.0f, 90f, 270f);
        break;
      case 1:
        this.angleOffset = 0.0f;
        flingAngleMin = 70f;
        flingAngleMax = 110f;
        impactMultiplier *= 1.5f;
        euler = new Vector3(270f, 90f, 270f);
        break;
      case 2:
        this.angleOffset *= -1f;
        flingAngleMin = 120f;
        flingAngleMax = 160f;
        euler = new Vector3(180f, 90f, 270f);
        break;
      default:
        this.angleOffset = 0.0f;
        flingAngleMin = 160f;
        flingAngleMax = 380f;
        prefab = this.dustHitDownPrefab;
        euler = new Vector3(-72.5f, -180f, -180f);
        break;
    }
    if ((UnityEngine.Object) prefab != (UnityEngine.Object) null)
      prefab.Spawn<Transform>(this.transform.position + this.effectOffset, Quaternion.Euler(euler));
    this.Break(flingAngleMin, flingAngleMax, impactMultiplier);
  }

  private static Transform SpawnNailHitEffect(
    Transform nailHitEffectPrefab,
    Vector3 position,
    float impactAngle)
  {
    if ((UnityEngine.Object) nailHitEffectPrefab == (UnityEngine.Object) null)
      return (Transform) null;
    int cardinalDirection = DirectionUtils.GetCardinalDirection(impactAngle);
    float num1 = 1.5f;
    float minInclusive;
    float maxInclusive;
    switch (cardinalDirection)
    {
      case 1:
        minInclusive = 70f;
        maxInclusive = 110f;
        break;
      case 3:
        minInclusive = 250f;
        maxInclusive = 290f;
        break;
      default:
        minInclusive = 340f;
        maxInclusive = 380f;
        break;
    }
    float num2 = cardinalDirection == 2 ? -1.5f : 1.5f;
    Transform transform = nailHitEffectPrefab.Spawn<Transform>(position);
    transform.eulerAngles = transform.eulerAngles with
    {
      z = UnityEngine.Random.Range(minInclusive, maxInclusive)
    };
    transform.localScale = transform.localScale with
    {
      x = num2,
      y = num1
    };
    return transform;
  }

  private void SetStaticPartsActivation(bool broken)
  {
    if ((UnityEngine.Object) this.wholeRenderer != (UnityEngine.Object) null)
      this.wholeRenderer.enabled = !broken;
    for (int index = 0; index < this.wholeParts.Length; ++index)
    {
      GameObject wholePart = this.wholeParts[index];
      if ((UnityEngine.Object) wholePart == (UnityEngine.Object) null)
        Debug.LogErrorFormat((UnityEngine.Object) this, "Unassigned whole part in {0}", (object) this);
      else
        wholePart.SetActive(!broken);
    }
    for (int index = 0; index < this.remnantParts.Length; ++index)
    {
      GameObject remnantPart = this.remnantParts[index];
      if ((UnityEngine.Object) remnantPart == (UnityEngine.Object) null)
        Debug.LogErrorFormat((UnityEngine.Object) this, "Unassigned remnant part in {0}", (object) this);
      else
        remnantPart.SetActive(broken);
    }
    if ((UnityEngine.Object) this.hitEventReciever != (UnityEngine.Object) null)
      FSMUtility.SendEventToGameObject(this.hitEventReciever, "HIT");
    if (!(bool) (UnityEngine.Object) this.bodyCollider)
      return;
    this.bodyCollider.enabled = !broken;
  }

  public void Break(float flingAngleMin, float flingAngleMax, float impactMultiplier)
  {
    if (this.isBroken)
      return;
    this.SetStaticPartsActivation(true);
    for (int index = 0; index < this.debrisParts.Count; ++index)
    {
      GameObject debrisPart = this.debrisParts[index];
      if ((UnityEngine.Object) debrisPart == (UnityEngine.Object) null)
      {
        Debug.LogErrorFormat((UnityEngine.Object) this, "Unassigned debris part in {0}", (object) this);
      }
      else
      {
        debrisPart.SetActive(true);
        debrisPart.transform.SetRotationZ(debrisPart.transform.localEulerAngles.z + this.angleOffset);
        Rigidbody2D component = debrisPart.GetComponent<Rigidbody2D>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        {
          float num1 = UnityEngine.Random.Range(flingAngleMin, flingAngleMax);
          Vector2 vector2 = new Vector2(Mathf.Cos(num1 * ((float) Math.PI / 180f)), Mathf.Sin(num1 * ((float) Math.PI / 180f)));
          float num2 = UnityEngine.Random.Range(this.flingSpeedMin, this.flingSpeedMax) * impactMultiplier;
          component.velocity = vector2 * num2;
        }
      }
    }
    if (this.containingParticles.Length != 0)
    {
      GameObject prefab = Probability.GetRandomGameObjectByProbability(this.containingParticles);
      if ((bool) (UnityEngine.Object) prefab)
      {
        if ((UnityEngine.Object) prefab.transform.parent != (UnityEngine.Object) this.transform)
        {
          Breakable.FlingObject flingObject1 = (Breakable.FlingObject) null;
          foreach (Breakable.FlingObject flingObject2 in this.flingObjectRegister)
          {
            if ((UnityEngine.Object) flingObject2.referenceObject == (UnityEngine.Object) prefab)
            {
              flingObject1 = flingObject2;
              break;
            }
          }
          if (flingObject1 != null)
            flingObject1.Fling(this.transform.position);
          else
            prefab = prefab.Spawn(this.transform.position);
        }
        prefab.SetActive(true);
      }
    }
    this.breakAudioEvent.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    this.breakAudioClipTable.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    if ((UnityEngine.Object) this.hitEventReciever != (UnityEngine.Object) null)
      FSMUtility.SendEventToGameObject(this.hitEventReciever, "HIT");
    if (this.forwardBreakEvent)
      FSMUtility.SendEventToGameObject(this.gameObject, "BREAK");
    GameObject gameObjectWithTag = GameObject.FindGameObjectWithTag("CameraParent");
    if ((UnityEngine.Object) gameObjectWithTag != (UnityEngine.Object) null)
    {
      PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(gameObjectWithTag, "CameraShake");
      if ((UnityEngine.Object) fsmOnGameObject != (UnityEngine.Object) null)
        fsmOnGameObject.SendEvent("EnemyKillShake");
    }
    this.bodyCollider.enabled = false;
    this.isBroken = true;
  }

  [Serializable]
  public class FlingObject
  {
    public GameObject referenceObject;
    [Space]
    public int spawnMin;
    public int spawnMax;
    public float speedMin;
    public float speedMax;
    public float angleMin;
    public float angleMax;
    public Vector2 originVariation;

    public FlingObject()
    {
      this.spawnMin = 25;
      this.spawnMax = 30;
      this.speedMin = 9f;
      this.speedMax = 20f;
      this.angleMin = 20f;
      this.angleMax = 160f;
      this.originVariation = new Vector2(0.5f, 0.5f);
    }

    public void Fling(Vector3 origin)
    {
      if (!(bool) (UnityEngine.Object) this.referenceObject)
        return;
      int num1 = UnityEngine.Random.Range(this.spawnMin, this.spawnMax + 1);
      for (int index = 0; index < num1; ++index)
      {
        GameObject gameObject = this.referenceObject.Spawn();
        if ((bool) (UnityEngine.Object) gameObject)
        {
          gameObject.transform.position = origin + new Vector3(UnityEngine.Random.Range(-this.originVariation.x, this.originVariation.x), UnityEngine.Random.Range(-this.originVariation.y, this.originVariation.y), 0.0f);
          double num2 = (double) UnityEngine.Random.Range(this.speedMin, this.speedMax);
          float num3 = UnityEngine.Random.Range(this.angleMin, this.angleMax);
          Vector2 force = new Vector2((float) num2 * Mathf.Cos(num3 * ((float) Math.PI / 180f)), (float) num2 * Mathf.Sin(num3 * ((float) Math.PI / 180f)));
          Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
          if ((bool) (UnityEngine.Object) component)
            component.AddForce(force, ForceMode2D.Impulse);
        }
      }
    }
  }
}
