// Decompiled with JetBrains decompiler
// Type: EnemySpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (tk2dSprite))]
public class EnemySpawner : MonoBehaviour
{
  public GameObject enemyPrefab;
  private GameObject spawnedEnemy;
  [Range(0.0f, 1f)]
  public float spawnChance = 0.75f;
  public iTween.EaseType easeType = iTween.EaseType.easeOutSine;
  public Vector3 moveBy = new Vector3(0.0f, -8f, -16.98f);
  public float easeTime = 1f;
  private float elapsed;
  private bool isComplete;
  public Color startColor = Color.black;
  public Color endColor = Color.white;
  public EventRegister killEvent;
  private tk2dSprite sprite;

  public event Action<GameObject> OnEnemySpawned;

  private void Awake()
  {
    this.sprite = this.GetComponent<tk2dSprite>();
    this.sprite.color = this.startColor;
    if (!(bool) (UnityEngine.Object) this.enemyPrefab)
      return;
    this.spawnedEnemy = UnityEngine.Object.Instantiate<GameObject>(this.enemyPrefab);
    this.spawnedEnemy.SetActive(false);
  }

  private void Start()
  {
    if ((double) UnityEngine.Random.Range(0.0f, 1f) <= (double) this.spawnChance)
    {
      if ((bool) (UnityEngine.Object) this.killEvent)
        this.killEvent.OnReceivedEvent += (EventRegister.RegisteredEvent) (() => this.gameObject.SetActive(false));
      iTween.MoveBy(this.gameObject, new Hashtable()
      {
        {
          (object) "amount",
          (object) this.moveBy
        },
        {
          (object) "time",
          (object) this.easeTime
        },
        {
          (object) "easetype",
          (object) this.easeType
        },
        {
          (object) "space",
          (object) Space.World
        }
      });
    }
    else
      this.gameObject.SetActive(false);
  }

  private void Update()
  {
    if (this.isComplete)
      return;
    this.elapsed += Time.deltaTime;
    this.sprite.color = Color.Lerp(this.startColor, this.endColor, Mathf.Clamp(this.elapsed / this.easeTime, 0.0f, 1f));
    if ((double) this.elapsed <= (double) this.easeTime)
      return;
    this.isComplete = true;
    this.spawnedEnemy.transform.position = this.transform.position;
    this.spawnedEnemy.transform.localScale = this.transform.localScale;
    this.spawnedEnemy.SetActive(true);
    if (this.OnEnemySpawned != null)
      this.OnEnemySpawned(this.spawnedEnemy);
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(this.spawnedEnemy, "chaser");
    if ((bool) (UnityEngine.Object) fsmOnGameObject)
      fsmOnGameObject.FsmVariables.FindFsmBool("Start Alert").Value = true;
    this.gameObject.SetActive(false);
  }
}
