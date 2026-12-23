// Decompiled with JetBrains decompiler
// Type: MapMarkerMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
public class MapMarkerMenu : MonoBehaviour
{
  public float xPos_start = 1.9f;
  public float xPos_interval = 1.4333f;
  public float markerY = -12.82f;
  public float markerZ = -1f;
  public float uiPause = 0.2f;
  [Space]
  public FadeGroup fadeGroup;
  [Space]
  public AudioSource audioSource;
  public AudioClip placeClip;
  public AudioClip removeClip;
  public AudioClip cursorClip;
  public AudioClip failureClip;
  public VibrationData placementVibration;
  [Space]
  public GameObject cursor;
  public PlayMakerFSM cursorTweenFSM;
  public GameObject placementCursor;
  public GameObject placementBox;
  public GameObject changeButton;
  public GameObject cancelButton;
  public TextMeshPro actionText;
  [Space]
  public GameObject marker_b;
  public GameObject marker_r;
  public GameObject marker_w;
  public GameObject marker_y;
  public TextMeshPro amount_b;
  public TextMeshPro amount_r;
  public TextMeshPro amount_w;
  public TextMeshPro amount_y;
  [Space]
  public Vector3 placementCursorOrigin;
  public float panSpeed;
  public float placementCursorMinX;
  public float placementCursorMaxX;
  public float placementCursorMinY;
  public float placementCursorMaxY;
  [Space]
  public List<GameObject> collidingMarkers;
  [Space]
  public GameObject placeEffectPrefab;
  public GameObject removeEffectPrefab;
  public Sprite spriteBlue;
  public Sprite spriteRed;
  public Sprite spriteYellow;
  public Sprite spriteWhite;
  private GameManager gm;
  private PlayerData pd;
  private InputHandler inputHandler;
  private GameObject gameMapObject;
  private GameMap gameMap;
  private bool hasMarker_r;
  private bool hasMarker_b;
  private bool hasMarker_y;
  private bool hasMarker_w;
  private int spareMarkers_r;
  private int spareMarkers_b;
  private int spareMarkers_y;
  private int spareMarkers_w;
  private int state;
  private int markerSelected;
  private float timer;
  private float confirmTimer;
  private float placementTimer;
  private Color enabledColour = new Color(1f, 1f, 1f, 1f);
  private Color disabledColour = new Color(0.5f, 0.5f, 0.5f, 1f);
  private bool collidingWithMarker;
  private string placeString;
  private string removeString;

  private void Update()
  {
    if (this.state == 2)
    {
      this.PanMap();
      HeroActions inputActions = InputHandler.Instance.inputActions;
      if (Platform.Current.GetMenuAction(inputActions.menuSubmit.WasPressed, inputActions.menuCancel.WasPressed, inputActions.jump.WasPressed, inputActions.attack.WasPressed, inputActions.cast.WasPressed) == Platform.MenuActions.Submit && (double) this.confirmTimer <= 0.0)
      {
        if (this.collidingWithMarker)
          this.RemoveMarker();
        else
          this.PlaceMarker();
      }
      if (this.inputHandler.inputActions.dreamNail.WasPressed && (double) this.confirmTimer <= 0.0)
        this.MarkerSelectRight();
      if (this.inputHandler.inputActions.paneRight.WasPressed && (double) this.confirmTimer <= 0.0)
        this.MarkerSelectRight();
      if (this.inputHandler.inputActions.paneLeft.WasPressed && (double) this.confirmTimer <= 0.0)
        this.MarkerSelectLeft();
    }
    if ((double) this.timer > 0.0)
      this.timer -= Time.deltaTime;
    if ((double) this.confirmTimer > 0.0)
      this.confirmTimer -= Time.deltaTime;
    if ((double) this.placementTimer <= 0.0)
      return;
    this.placementTimer -= Time.deltaTime;
  }

  public void Open()
  {
    if ((Object) this.gm == (Object) null)
      this.gm = GameManager.instance;
    if (this.pd == null)
      this.pd = PlayerData.instance;
    if ((Object) this.inputHandler == (Object) null)
      this.inputHandler = this.gm.GetComponent<InputHandler>();
    if ((Object) this.gameMapObject == (Object) null)
    {
      this.gameMapObject = this.gm.gameMap;
      this.gameMap = this.gameMapObject.GetComponent<GameMap>();
    }
    this.placementCursor.SetActive(false);
    this.hasMarker_r = this.pd.GetBool("hasMarker_r");
    this.hasMarker_b = this.pd.GetBool("hasMarker_b");
    this.hasMarker_y = this.pd.GetBool("hasMarker_y");
    this.hasMarker_w = this.pd.GetBool("hasMarker_w");
    this.spareMarkers_r = this.pd.GetInt("spareMarkers_r");
    this.spareMarkers_b = this.pd.GetInt("spareMarkers_b");
    this.spareMarkers_y = this.pd.GetInt("spareMarkers_y");
    this.spareMarkers_w = this.pd.GetInt("spareMarkers_w");
    this.markerSelected = 0;
    float xPosStart = this.xPos_start;
    if (this.hasMarker_b)
    {
      this.marker_b.SetActive(true);
      this.marker_b.transform.localPosition = new Vector3(xPosStart, this.markerY, this.markerZ);
      xPosStart += this.xPos_interval;
      if (this.pd.GetInt("spareMarkers_b") > 0)
        this.markerSelected = 1;
    }
    if (this.hasMarker_r)
    {
      this.marker_r.SetActive(true);
      this.marker_r.transform.localPosition = new Vector3(xPosStart, this.markerY, this.markerZ);
      xPosStart += this.xPos_interval;
      if (this.markerSelected == 0 && this.pd.GetInt("spareMarkers_r") > 0)
        this.markerSelected = 2;
    }
    if (this.hasMarker_y)
    {
      this.marker_y.SetActive(true);
      this.marker_y.transform.localPosition = new Vector3(xPosStart, this.markerY, this.markerZ);
      xPosStart += this.xPos_interval;
      if (this.markerSelected == 0 && this.pd.GetInt("spareMarkers_y") > 0)
        this.markerSelected = 3;
    }
    if (this.hasMarker_w)
    {
      this.marker_w.SetActive(true);
      this.marker_w.transform.localPosition = new Vector3(xPosStart, this.markerY, this.markerZ);
      float num = xPosStart + this.xPos_interval;
      if (this.markerSelected == 0 && this.pd.GetInt("spareMarkers_w") > 0)
        this.markerSelected = 4;
    }
    if (this.markerSelected == 0)
    {
      if (this.hasMarker_b)
        this.markerSelected = 1;
      else if (this.hasMarker_r)
        this.markerSelected = 2;
      else if (this.hasMarker_y)
        this.markerSelected = 3;
      else if (this.hasMarker_w)
        this.markerSelected = 4;
    }
    this.UpdateAmounts();
    this.cursor.SetActive(true);
    this.cursor.transform.localPosition = new Vector3(this.xPos_start, this.markerY, -3f);
    this.fadeGroup.FadeUp();
    this.changeButton.SetActive(true);
    this.cancelButton.SetActive(true);
    this.collidingMarkers.Clear();
    this.timer = 0.0f;
    this.confirmTimer = this.uiPause;
    this.state = 2;
    this.StartMarkerPlacement();
    this.MarkerSelect(this.markerSelected);
    this.placeString = Language.Language.Get("CTRL_MARKER_PLACE", "UI");
    this.removeString = Language.Language.Get("CTRL_MARKER_REMOVE", "UI");
    this.IsNotColliding();
  }

  public void Close()
  {
    this.fadeGroup.FadeDown();
    this.changeButton.SetActive(false);
    this.cancelButton.SetActive(false);
    this.state = 0;
    this.placementCursor.SetActive(false);
  }

  private void StartMarkerPlacement()
  {
    this.placementCursor.SetActive(true);
    this.placementCursor.transform.localPosition = this.placementCursorOrigin;
    this.placementBox.transform.parent = this.placementCursor.transform;
    this.placementBox.transform.localPosition = new Vector3(0.0f, 0.0f, 0.0f);
    this.confirmTimer = this.uiPause;
    this.state = 2;
  }

  private void PanMap()
  {
    if (this.inputHandler.inputActions.rs_down.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x, this.placementCursor.transform.localPosition.y - this.panSpeed * 2f * Time.deltaTime, this.placementCursor.transform.localPosition.z);
    else if (this.inputHandler.inputActions.down.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x, this.placementCursor.transform.localPosition.y - this.panSpeed * Time.deltaTime, this.placementCursor.transform.localPosition.z);
    else if (this.inputHandler.inputActions.rs_up.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x, this.placementCursor.transform.localPosition.y + this.panSpeed * 2f * Time.deltaTime, this.placementCursor.transform.localPosition.z);
    else if (this.inputHandler.inputActions.up.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x, this.placementCursor.transform.localPosition.y + this.panSpeed * Time.deltaTime, this.placementCursor.transform.localPosition.z);
    if (this.inputHandler.inputActions.rs_left.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x - this.panSpeed * 2f * Time.deltaTime, this.placementCursor.transform.localPosition.y, this.placementCursor.transform.localPosition.z);
    else if (this.inputHandler.inputActions.left.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x - this.panSpeed * Time.deltaTime, this.placementCursor.transform.localPosition.y, this.placementCursor.transform.localPosition.z);
    else if (this.inputHandler.inputActions.rs_right.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x + this.panSpeed * 2f * Time.deltaTime, this.placementCursor.transform.localPosition.y, this.placementCursor.transform.localPosition.z);
    else if (this.inputHandler.inputActions.right.IsPressed)
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x + this.panSpeed * Time.deltaTime, this.placementCursor.transform.localPosition.y, this.placementCursor.transform.localPosition.z);
    if ((double) this.placementCursor.transform.localPosition.x < (double) this.placementCursorMinX)
    {
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursorMinX, this.placementCursor.transform.localPosition.y, this.placementCursor.transform.localPosition.z);
      if ((double) this.placementTimer <= 0.0)
      {
        this.gameMapObject.transform.position = new Vector3(this.gameMapObject.transform.position.x + this.panSpeed * 2f * Time.deltaTime, this.gameMapObject.transform.position.y, this.gameMapObject.transform.position.z);
        this.gameMap.KeepWithinBounds();
      }
    }
    if ((double) this.placementCursor.transform.localPosition.x > (double) this.placementCursorMaxX)
    {
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursorMaxX, this.placementCursor.transform.localPosition.y, this.placementCursor.transform.localPosition.z);
      if ((double) this.placementTimer <= 0.0)
      {
        this.gameMapObject.transform.position = new Vector3(this.gameMapObject.transform.position.x - this.panSpeed * 2f * Time.deltaTime, this.gameMapObject.transform.position.y, this.gameMapObject.transform.position.z);
        this.gameMap.KeepWithinBounds();
      }
    }
    if ((double) this.placementCursor.transform.localPosition.y < (double) this.placementCursorMinY)
    {
      this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x, this.placementCursorMinY, this.placementCursor.transform.localPosition.z);
      if ((double) this.placementTimer <= 0.0)
      {
        this.gameMapObject.transform.position = new Vector3(this.gameMapObject.transform.position.x, this.gameMapObject.transform.position.y + this.panSpeed * 2f * Time.deltaTime, this.gameMapObject.transform.position.z);
        this.gameMap.KeepWithinBounds();
      }
    }
    if ((double) this.placementCursor.transform.localPosition.y <= (double) this.placementCursorMaxY)
      return;
    this.placementCursor.transform.localPosition = new Vector3(this.placementCursor.transform.localPosition.x, this.placementCursorMaxY, this.placementCursor.transform.localPosition.z);
    if ((double) this.placementTimer > 0.0)
      return;
    this.gameMapObject.transform.position = new Vector3(this.gameMapObject.transform.position.x, this.gameMapObject.transform.position.y - this.panSpeed * 2f * Time.deltaTime, this.gameMapObject.transform.position.z);
    this.gameMap.KeepWithinBounds();
  }

  private void MarkerSelect(int selection)
  {
    this.marker_b.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
    this.marker_r.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
    this.marker_y.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
    this.marker_w.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
    Vector3 vector3 = new Vector3(0.0f, 0.0f, 0.0f);
    switch (selection)
    {
      case 1:
        this.marker_b.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        vector3 = new Vector3(this.marker_b.transform.localPosition.x, this.markerY, -3f);
        break;
      case 2:
        this.marker_r.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        vector3 = new Vector3(this.marker_r.transform.localPosition.x, this.markerY, -3f);
        break;
      case 3:
        this.marker_y.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        vector3 = new Vector3(this.marker_y.transform.localPosition.x, this.markerY, -3f);
        break;
      case 4:
        this.marker_w.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        vector3 = new Vector3(this.marker_w.transform.localPosition.x, this.markerY, -3f);
        break;
    }
    this.cursorTweenFSM.FsmVariables.GetFsmVector3("Tween Pos").Value = vector3;
    this.cursorTweenFSM.SendEvent("TWEEN");
    this.audioSource.PlayOneShot(this.cursorClip);
  }

  private void PlaceMarker()
  {
    bool flag = false;
    if (this.markerSelected == 1 && this.pd.GetInt("spareMarkers_b") > 0)
      flag = true;
    if (this.markerSelected == 2 && this.pd.GetInt("spareMarkers_r") > 0)
      flag = true;
    if (this.markerSelected == 3 && this.pd.GetInt("spareMarkers_y") > 0)
      flag = true;
    if (this.markerSelected == 4 && this.pd.GetInt("spareMarkers_w") > 0)
      flag = true;
    if (flag)
    {
      this.placementBox.transform.parent = this.gameMapObject.transform;
      Vector3 vector3 = new Vector3(this.placementBox.transform.localPosition.x, this.placementBox.transform.localPosition.y, -0.1f);
      this.placementBox.transform.parent = this.placementCursor.transform;
      GameObject gameObject = this.placeEffectPrefab.Spawn(this.placementCursor.transform.position, Quaternion.Euler(0.0f, 0.0f, 0.0f));
      gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -30f);
      if (this.markerSelected == 1)
      {
        this.pd.GetVariable<List<Vector3>>("placedMarkers_b").Add(vector3);
        PlayerData pd = this.pd;
        pd.SetIntSwappedArgs(pd.GetInt("spareMarkers_b") - 1, "spareMarkers_b");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteBlue;
      }
      else if (this.markerSelected == 2)
      {
        this.pd.GetVariable<List<Vector3>>("placedMarkers_r").Add(vector3);
        PlayerData pd = this.pd;
        pd.SetIntSwappedArgs(pd.GetInt("spareMarkers_r") - 1, "spareMarkers_r");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteRed;
      }
      else if (this.markerSelected == 3)
      {
        this.pd.GetVariable<List<Vector3>>("placedMarkers_y").Add(vector3);
        PlayerData pd = this.pd;
        pd.SetIntSwappedArgs(pd.GetInt("spareMarkers_y") - 1, "spareMarkers_y");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteYellow;
      }
      else if (this.markerSelected == 4)
      {
        this.pd.GetVariable<List<Vector3>>("placedMarkers_w").Add(vector3);
        PlayerData pd = this.pd;
        pd.SetIntSwappedArgs(pd.GetInt("spareMarkers_w") - 1, "spareMarkers_w");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteWhite;
      }
      this.UpdateAmounts();
      this.gameMap.SetupMapMarkers();
      this.audioSource.PlayOneShot(this.placeClip);
      VibrationManager.PlayVibrationClipOneShot(this.placementVibration);
      this.placementTimer = 0.3f;
    }
    else
      this.audioSource.PlayOneShot(this.failureClip);
  }

  private void RemoveMarker()
  {
    GameObject collidingMarker = this.collidingMarkers[this.collidingMarkers.Count - 1];
    int colour = collidingMarker.GetComponent<InvMarker>().colour;
    int id = collidingMarker.GetComponent<InvMarker>().id;
    GameObject gameObject = this.removeEffectPrefab.Spawn(this.placementCursor.transform.position, Quaternion.Euler(0.0f, 0.0f, 0.0f));
    gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -30f);
    switch (colour)
    {
      case 0:
        this.pd.GetVariable<List<Vector3>>("placedMarkers_b").RemoveAt(id);
        PlayerData pd1 = this.pd;
        pd1.SetIntSwappedArgs(pd1.GetInt("spareMarkers_b") + 1, "spareMarkers_b");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteBlue;
        break;
      case 1:
        this.pd.GetVariable<List<Vector3>>("placedMarkers_r").RemoveAt(id);
        PlayerData pd2 = this.pd;
        pd2.SetIntSwappedArgs(pd2.GetInt("spareMarkers_r") + 1, "spareMarkers_r");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteRed;
        break;
      case 2:
        this.pd.GetVariable<List<Vector3>>("placedMarkers_y").RemoveAt(id);
        PlayerData pd3 = this.pd;
        pd3.SetIntSwappedArgs(pd3.GetInt("spareMarkers_y") + 1, "spareMarkers_y");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteYellow;
        break;
      case 3:
        this.pd.GetVariable<List<Vector3>>("placedMarkers_w").RemoveAt(id);
        PlayerData pd4 = this.pd;
        pd4.SetIntSwappedArgs(pd4.GetInt("spareMarkers_w") + 1, "spareMarkers_w");
        gameObject.GetComponent<SpriteRenderer>().sprite = this.spriteWhite;
        break;
    }
    this.collidingMarkers.Remove(collidingMarker);
    if (this.collidingMarkers.Count <= 0)
      this.IsNotColliding();
    this.audioSource.PlayOneShot(this.removeClip);
    VibrationManager.PlayVibrationClipOneShot(this.placementVibration);
    this.UpdateAmounts();
    this.gameMap.SetupMapMarkers();
  }

  private void MarkerSelectLeft()
  {
    bool flag = false;
    if (this.markerSelected == 1)
    {
      if (this.hasMarker_w)
      {
        this.markerSelected = 4;
        flag = true;
      }
      else if (this.hasMarker_y)
      {
        this.markerSelected = 3;
        flag = true;
      }
      else if (this.hasMarker_r)
      {
        this.markerSelected = 2;
        flag = true;
      }
    }
    else if (this.markerSelected == 2)
    {
      if (this.hasMarker_b)
      {
        this.markerSelected = 1;
        flag = true;
      }
      else if (this.hasMarker_w)
      {
        this.markerSelected = 4;
        flag = true;
      }
      else if (this.hasMarker_y)
      {
        this.markerSelected = 3;
        flag = true;
      }
    }
    else if (this.markerSelected == 3)
    {
      if (this.hasMarker_r)
      {
        this.markerSelected = 2;
        flag = true;
      }
      else if (this.hasMarker_b)
      {
        this.markerSelected = 1;
        flag = true;
      }
      else if (this.hasMarker_w)
      {
        this.markerSelected = 4;
        flag = true;
      }
    }
    else if (this.markerSelected == 4)
    {
      if (this.hasMarker_y)
      {
        this.markerSelected = 3;
        flag = true;
      }
      else if (this.hasMarker_r)
      {
        this.markerSelected = 2;
        flag = true;
      }
      else if (this.hasMarker_b)
      {
        this.markerSelected = 1;
        flag = true;
      }
    }
    if (!flag)
      return;
    this.timer = this.uiPause;
    this.MarkerSelect(this.markerSelected);
  }

  private void MarkerSelectRight()
  {
    bool flag = false;
    if (this.markerSelected == 1)
    {
      if (this.hasMarker_r)
      {
        this.markerSelected = 2;
        flag = true;
      }
      else if (this.hasMarker_y)
      {
        this.markerSelected = 3;
        flag = true;
      }
      else if (this.hasMarker_w)
      {
        this.markerSelected = 4;
        flag = true;
      }
    }
    else if (this.markerSelected == 2)
    {
      if (this.hasMarker_y)
      {
        this.markerSelected = 3;
        flag = true;
      }
      else if (this.hasMarker_w)
      {
        this.markerSelected = 4;
        flag = true;
      }
      else if (this.hasMarker_b)
      {
        this.markerSelected = 1;
        flag = true;
      }
    }
    else if (this.markerSelected == 3)
    {
      if (this.hasMarker_w)
      {
        this.markerSelected = 4;
        flag = true;
      }
      else if (this.hasMarker_b)
      {
        this.markerSelected = 1;
        flag = true;
      }
      else if (this.hasMarker_r)
      {
        this.markerSelected = 2;
        flag = true;
      }
    }
    else if (this.markerSelected == 4)
    {
      if (this.hasMarker_b)
      {
        this.markerSelected = 1;
        flag = true;
      }
      else if (this.hasMarker_r)
      {
        this.markerSelected = 2;
        flag = true;
      }
      else if (this.hasMarker_y)
      {
        this.markerSelected = 3;
        flag = true;
      }
    }
    if (!flag)
      return;
    this.timer = this.uiPause;
    this.MarkerSelect(this.markerSelected);
  }

  private void UpdateAmounts()
  {
    this.amount_b.text = this.pd.spareMarkers_b.ToString();
    this.amount_r.text = this.pd.spareMarkers_r.ToString();
    this.amount_y.text = this.pd.spareMarkers_y.ToString();
    this.amount_w.text = this.pd.spareMarkers_w.ToString();
    if (this.pd.GetInt("spareMarkers_b") > 0)
    {
      this.marker_b.GetComponent<SpriteRenderer>().color = this.enabledColour;
      this.amount_b.GetComponent<TextMeshPro>().color = this.enabledColour;
    }
    else
    {
      this.marker_b.GetComponent<SpriteRenderer>().color = this.disabledColour;
      this.amount_b.GetComponent<TextMeshPro>().color = this.disabledColour;
    }
    if (this.pd.GetInt("spareMarkers_r") > 0)
    {
      this.marker_r.GetComponent<SpriteRenderer>().color = this.enabledColour;
      this.amount_r.GetComponent<TextMeshPro>().color = this.enabledColour;
    }
    else
    {
      this.marker_r.GetComponent<SpriteRenderer>().color = this.disabledColour;
      this.amount_r.GetComponent<TextMeshPro>().color = this.disabledColour;
    }
    if (this.pd.GetInt("spareMarkers_y") > 0)
    {
      this.marker_y.GetComponent<SpriteRenderer>().color = this.enabledColour;
      this.amount_y.GetComponent<TextMeshPro>().color = this.enabledColour;
    }
    else
    {
      this.marker_y.GetComponent<SpriteRenderer>().color = this.disabledColour;
      this.amount_y.GetComponent<TextMeshPro>().color = this.disabledColour;
    }
    if (this.pd.GetInt("spareMarkers_w") > 0)
    {
      this.marker_w.GetComponent<SpriteRenderer>().color = this.enabledColour;
      this.amount_w.GetComponent<TextMeshPro>().color = this.enabledColour;
    }
    else
    {
      this.marker_w.GetComponent<SpriteRenderer>().color = this.disabledColour;
      this.amount_w.GetComponent<TextMeshPro>().color = this.disabledColour;
    }
  }

  public void AddToCollidingList(GameObject go)
  {
    this.collidingMarkers.Add(go);
    this.IsColliding();
  }

  public void RemoveFromCollidingList(GameObject go)
  {
    this.collidingMarkers.Remove(go);
    if (this.collidingMarkers.Count > 0)
      return;
    this.IsNotColliding();
  }

  private void IsColliding()
  {
    this.collidingWithMarker = true;
    this.actionText.text = this.removeString;
  }

  private void IsNotColliding()
  {
    this.collidingWithMarker = false;
    this.actionText.text = this.placeString;
  }
}
