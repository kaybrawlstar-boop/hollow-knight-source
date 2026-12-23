// Decompiled with JetBrains decompiler
// Type: GeoCounter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class GeoCounter : MonoBehaviour
{
  private const float ROLLER_START_PAUSE = 1.5f;
  private const float DIGIT_CHANGE_TIME = 0.025f;
  [HideInInspector]
  public PlayerData playerData;
  public GameObject geoSprite;
  public TextMesh geoTextMesh;
  public TextMesh subTextMesh;
  public TextMesh addTextMesh;
  private PlayMakerFSM geoSpriteFsm;
  private PlayMakerFSM subTextFsm;
  private PlayMakerFSM addTextFsm;
  private int counterCurrent;
  private int geoChange;
  private int addCounter;
  private int takeCounter;
  private int addRollerState;
  private int takeRollerState;
  private int changePerTick;
  private float addRollerStartTimer;
  private float takeRollerStartTimer;
  private float digitChangeTimer;
  private bool toZero;

  private void Awake()
  {
    this.geoSpriteFsm = FSMUtility.GetFSM(this.geoSprite);
    this.subTextFsm = FSMUtility.GetFSM(this.subTextMesh.gameObject);
    this.addTextFsm = FSMUtility.GetFSM(this.addTextMesh.gameObject);
  }

  private void Start()
  {
    this.playerData = PlayerData.instance;
    this.counterCurrent = this.playerData.GetInt("geo");
    this.geoTextMesh.text = this.counterCurrent.ToString();
  }

  public void UpdateGeo()
  {
  }

  public void NewSceneRefresh()
  {
    this.counterCurrent = this.playerData.GetInt("geo");
    this.geoTextMesh.text = this.counterCurrent.ToString();
    this.toZero = false;
    this.takeRollerState = 0;
    this.addRollerState = 0;
  }

  public void AddGeo(int geo)
  {
    this.geoSpriteFsm.SendEvent("CHECK FIRST");
    if (this.takeRollerState > 0)
    {
      this.geoChange = geo;
      this.addCounter = this.geoChange;
      this.takeRollerState = 0;
      this.geoSpriteFsm.SendEvent("IDLE");
      this.subTextFsm.SendEvent("DOWN");
      this.counterCurrent = this.playerData.GetInt(nameof (geo)) + -this.addCounter;
      this.geoTextMesh.text = this.counterCurrent.ToString();
    }
    if (this.addRollerState == 0)
    {
      this.geoChange = geo;
      this.addCounter = this.geoChange;
      this.addTextFsm.SendEvent("UP");
      this.addTextMesh.text = "+ " + this.addCounter.ToString();
      this.addRollerStartTimer = 1.5f;
      this.addRollerState = 1;
    }
    else if (this.addRollerState == 1)
    {
      this.geoChange = geo;
      this.addCounter += this.geoChange;
      this.addTextMesh.text = "+ " + this.addCounter.ToString();
      this.addRollerStartTimer = 1.5f;
    }
    else if (this.addRollerState == 2)
    {
      this.geoChange = geo;
      this.addCounter = this.geoChange;
      this.geoSpriteFsm.SendEvent("IDLE");
      this.counterCurrent = this.playerData.GetInt(nameof (geo));
      this.geoTextMesh.text = this.counterCurrent.ToString();
      this.addTextMesh.text = "+ " + this.addCounter.ToString();
      this.addRollerState = 1;
      this.addRollerStartTimer = 1.5f;
    }
    this.changePerTick = (int) ((double) this.addCounter * 0.02500000037252903 * 1.75);
    if (this.changePerTick >= 1)
      return;
    this.changePerTick = 1;
  }

  public void TakeGeo(int geo)
  {
    if (this.addRollerState > 0)
    {
      this.geoChange = -geo;
      this.takeCounter = this.geoChange;
      this.addRollerState = 0;
      this.geoSpriteFsm.SendEvent("IDLE");
      this.addTextFsm.SendEvent("DOWN");
      this.counterCurrent = this.playerData.GetInt(nameof (geo)) + -this.takeCounter;
      this.geoTextMesh.text = this.counterCurrent.ToString();
    }
    if (this.takeRollerState == 0)
    {
      this.geoChange = -geo;
      this.takeCounter = this.geoChange;
      this.subTextFsm.SendEvent("UP");
      this.subTextMesh.text = "- " + (-this.takeCounter).ToString();
      this.takeRollerStartTimer = 1.5f;
      this.takeRollerState = 1;
    }
    else if (this.takeRollerState == 1)
    {
      this.geoChange = -geo;
      this.takeCounter += this.geoChange;
      this.subTextMesh.text = "- " + (-this.takeCounter).ToString();
      this.takeRollerStartTimer = 1.5f;
    }
    else if (this.takeRollerState == 2)
    {
      this.geoChange = -geo;
      this.takeCounter = this.geoChange;
      this.geoSpriteFsm.SendEvent("IDLE");
      this.counterCurrent = this.playerData.GetInt(nameof (geo));
      this.geoTextMesh.text = this.counterCurrent.ToString();
      this.subTextMesh.text = "- " + (-this.takeCounter).ToString();
      this.takeRollerState = 1;
      this.takeRollerStartTimer = 1.5f;
    }
    this.changePerTick = (int) ((double) this.takeCounter * 0.02500000037252903 * 1.75);
    if (this.changePerTick <= -1)
      return;
    this.changePerTick = -1;
  }

  public void ToZero()
  {
    if (this.counterCurrent == 0)
    {
      this.geoSpriteFsm.SendEvent("SHATTER");
    }
    else
    {
      this.changePerTick = -(int) ((double) this.counterCurrent * 0.02500000037252903 * 1.75);
      if (this.changePerTick > -1)
        this.changePerTick = -1;
      this.geoSpriteFsm.SendEvent("TO ZERO");
      this.toZero = true;
    }
  }

  private void Update()
  {
    if (this.toZero)
    {
      if ((double) this.digitChangeTimer < 0.0)
      {
        if (this.counterCurrent <= 0)
          return;
        this.counterCurrent += this.changePerTick;
        if (this.counterCurrent <= 0)
        {
          this.counterCurrent = 0;
          this.geoSpriteFsm.SendEvent("SHATTER");
          this.toZero = false;
        }
        this.geoTextMesh.text = this.counterCurrent.ToString();
        this.digitChangeTimer += 0.025f;
      }
      else
        this.digitChangeTimer -= Time.deltaTime;
    }
    else
    {
      if (this.addRollerState == 1)
      {
        if ((double) this.addRollerStartTimer > 0.0)
          this.addRollerStartTimer -= Time.deltaTime;
        else
          this.addRollerState = 2;
      }
      if (this.addRollerState == 2 && this.addCounter > 0)
      {
        this.geoSpriteFsm.SendEvent("GET");
        if ((double) this.digitChangeTimer < 0.0)
        {
          this.addCounter -= this.changePerTick;
          this.counterCurrent += this.changePerTick;
          this.geoTextMesh.text = this.counterCurrent.ToString();
          if ((Object) this.addTextMesh != (Object) null)
            this.addTextMesh.text = "+ " + this.addCounter.ToString();
          if (this.addCounter <= 0)
          {
            this.geoSpriteFsm.SendEvent("IDLE");
            this.addCounter = 0;
            this.addTextMesh.text = "+ 0";
            this.addRollerState = 0;
            this.counterCurrent = this.playerData.GetInt("geo");
            this.geoTextMesh.text = this.counterCurrent.ToString();
            this.addTextFsm.SendEvent("DOWN");
          }
          this.digitChangeTimer += 0.025f;
        }
        else
          this.digitChangeTimer -= Time.deltaTime;
      }
      if (this.takeRollerState == 1)
      {
        if ((double) this.takeRollerStartTimer > 0.0)
          this.takeRollerStartTimer -= Time.deltaTime;
        else
          this.takeRollerState = 2;
      }
      if (this.takeRollerState != 2 || this.takeCounter >= 0)
        return;
      this.geoSpriteFsm.SendEvent("TAKE");
      if ((double) this.digitChangeTimer < 0.0)
      {
        this.takeCounter -= this.changePerTick;
        this.counterCurrent += this.changePerTick;
        this.geoTextMesh.text = this.counterCurrent.ToString();
        if ((Object) this.subTextMesh != (Object) null)
          this.subTextMesh.text = "- " + (-this.takeCounter).ToString();
        if (this.takeCounter >= 0)
        {
          this.geoSpriteFsm.SendEvent("IDLE");
          this.takeCounter = 0;
          this.subTextMesh.text = "- 0";
          this.takeRollerState = 0;
          this.counterCurrent = this.playerData.GetInt("geo");
          this.geoTextMesh.text = this.counterCurrent.ToString();
          this.subTextFsm.SendEvent("DOWN");
        }
        this.digitChangeTimer += 0.025f;
      }
      else
        this.digitChangeTimer -= Time.deltaTime;
    }
  }
}
