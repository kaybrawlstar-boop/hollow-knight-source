// Decompiled with JetBrains decompiler
// Type: InvCharmBackboard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InvCharmBackboard : MonoBehaviour
{
  public GameObject charmObject;
  public GameObject newOrb;
  public int charmNum;
  public string charmNumString;
  public string gotCharmString;
  public string newCharmString;
  public Sprite blankSprite;
  public Sprite activeSprite;
  private bool positionedCharm;
  private PlayerData playerData;
  private GameObject orb;
  private SpriteRenderer spriteRenderer;
  private bool blanked;

  private void Awake() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void OnEnable()
  {
    if (!this.positionedCharm)
    {
      this.charmObject.transform.localPosition = new Vector3(this.transform.localPosition.x, this.transform.localPosition.y, this.transform.localPosition.z - 1f / 1000f);
      this.positionedCharm = true;
    }
    if (this.playerData == null)
      this.playerData = PlayerData.instance;
    if (this.playerData.GetBool(this.gotCharmString) && this.playerData.GetBool(this.newCharmString))
      this.newOrb.SetActive(true);
    if (this.playerData.GetBool(this.gotCharmString) && !this.blanked)
    {
      this.spriteRenderer.sprite = this.blankSprite;
      this.blanked = true;
    }
    if (this.playerData.GetBool(this.gotCharmString) || !this.blanked)
      return;
    this.spriteRenderer.sprite = this.activeSprite;
    this.blanked = false;
  }

  public void SelectCharm()
  {
    if (!this.playerData.GetBool(this.newCharmString))
      return;
    this.playerData.SetBool(this.newCharmString, false);
    this.newOrb.GetComponent<SimpleFadeOut>().FadeOut();
  }

  public int GetCharmNum() => this.charmNum;

  public string GetCharmString() => this.gotCharmString;

  public string GetCharmNumString() => this.charmNumString;
}
