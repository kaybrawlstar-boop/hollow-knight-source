// Decompiled with JetBrains decompiler
// Type: CharmDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class CharmDisplay : MonoBehaviour
{
  public int id;
  public SpriteRenderer spriteRenderer;
  public SpriteRenderer flashSpriteRenderer;
  [Space]
  public Sprite brokenGlassHP;
  public Sprite brokenGlassGeo;
  public Sprite brokenGlassAttack;
  public Sprite whiteCharm;
  public Sprite blackCharm;
  public GameObject charmPlaceEffect;
  private static PlayMakerFSM charmsMenuFsm;
  private bool doJitter;
  private Vector3 startPos;
  private const float jitterX = 0.075f;
  private const float jitterY = 0.075f;

  private void Reset()
  {
    if (!(bool) (Object) this.spriteRenderer)
      this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    if ((bool) (Object) this.flashSpriteRenderer)
      return;
    Transform transform = this.transform.Find("Flash Sprite");
    if (!(bool) (Object) transform)
      return;
    this.flashSpriteRenderer = transform.GetComponent<SpriteRenderer>();
  }

  private void Start()
  {
    Sprite sprite = this.id != 23 || !GameManager.instance.playerData.GetBool("brokenCharm_23") ? (this.id != 24 || !GameManager.instance.playerData.GetBool("brokenCharm_24") ? (this.id != 25 || !GameManager.instance.playerData.GetBool("brokenCharm_25") ? (this.id != 36 ? CharmIconList.Instance.GetSprite(this.id) : (GameManager.instance.playerData.GetInt("royalCharmState") > 3 ? this.blackCharm : this.whiteCharm)) : this.brokenGlassAttack) : this.brokenGlassGeo) : this.brokenGlassHP;
    if ((bool) (Object) this.spriteRenderer)
      this.spriteRenderer.sprite = sprite;
    if ((bool) (Object) this.flashSpriteRenderer)
      this.flashSpriteRenderer.sprite = sprite;
    this.Check();
  }

  public void Check()
  {
    if ((Object) CharmDisplay.charmsMenuFsm == (Object) null)
    {
      GameObject withTag = GameObject.FindWithTag("Charms Pane");
      if ((bool) (Object) withTag)
        CharmDisplay.charmsMenuFsm = PlayMakerFSM.FindFsmOnGameObject(withTag, "UI Charms");
    }
    if ((bool) (Object) CharmDisplay.charmsMenuFsm)
    {
      FsmString fsmString = CharmDisplay.charmsMenuFsm.FsmVariables.FindFsmString("Newly Equipped Name");
      if (fsmString != null && fsmString.Value == this.gameObject.name)
      {
        fsmString.Value = "none";
        if ((bool) (Object) this.charmPlaceEffect)
        {
          this.charmPlaceEffect.Spawn(this.transform.position + new Vector3(0.0f, 0.0f, -1f));
          if ((bool) (Object) this.flashSpriteRenderer)
            this.flashSpriteRenderer.gameObject.SetActive(true);
        }
      }
    }
    if (!GameManager.instance.playerData.GetBool("overcharmed"))
      return;
    this.startPos = this.transform.localPosition;
    this.doJitter = true;
  }

  private void FixedUpdate()
  {
    if (!this.doJitter)
      return;
    this.transform.localPosition = new Vector3(this.startPos.x + Random.Range(-0.075f, 0.075f), this.startPos.y + Random.Range(-0.075f, 0.075f), this.startPos.z);
  }
}
