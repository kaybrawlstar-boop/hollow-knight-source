// Decompiled with JetBrains decompiler
// Type: tk2dButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/Deprecated/GUI/tk2dButton")]
public class tk2dButton : MonoBehaviour
{
  public Camera viewCamera;
  public string buttonDownSprite = "button_down";
  public string buttonUpSprite = "button_up";
  public string buttonPressedSprite = "button_up";
  private int buttonDownSpriteId = -1;
  private int buttonUpSpriteId = -1;
  private int buttonPressedSpriteId = -1;
  public AudioClip buttonDownSound;
  public AudioClip buttonUpSound;
  public AudioClip buttonPressedSound;
  public GameObject targetObject;
  public string messageName = "";
  private tk2dBaseSprite sprite;
  private bool buttonDown;
  public float targetScale = 1.1f;
  public float scaleTime = 0.05f;
  public float pressedWaitTime = 0.3f;

  public event tk2dButton.ButtonHandlerDelegate ButtonPressedEvent;

  public event tk2dButton.ButtonHandlerDelegate ButtonAutoFireEvent;

  public event tk2dButton.ButtonHandlerDelegate ButtonDownEvent;

  public event tk2dButton.ButtonHandlerDelegate ButtonUpEvent;

  private void OnEnable() => this.buttonDown = false;

  private void Start()
  {
    if ((Object) this.viewCamera == (Object) null)
    {
      Transform transform = this.transform;
      while ((bool) (Object) transform && (Object) transform.GetComponent<Camera>() == (Object) null)
        transform = transform.parent;
      if ((bool) (Object) transform && (Object) transform.GetComponent<Camera>() != (Object) null)
        this.viewCamera = transform.GetComponent<Camera>();
      if ((Object) this.viewCamera == (Object) null && (bool) (Object) tk2dCamera.Instance)
        this.viewCamera = tk2dCamera.Instance.GetComponent<Camera>();
      if ((Object) this.viewCamera == (Object) null)
        this.viewCamera = Camera.main;
    }
    this.sprite = this.GetComponent<tk2dBaseSprite>();
    if ((bool) (Object) this.sprite)
      this.UpdateSpriteIds();
    if ((Object) this.GetComponent<Collider>() == (Object) null)
    {
      BoxCollider boxCollider = this.gameObject.AddComponent<BoxCollider>();
      boxCollider.size = boxCollider.size with { z = 0.2f };
    }
    if (!((Object) this.buttonDownSound != (Object) null) && !((Object) this.buttonPressedSound != (Object) null) && !((Object) this.buttonUpSound != (Object) null) || !((Object) this.GetComponent<AudioSource>() == (Object) null))
      return;
    this.gameObject.AddComponent<AudioSource>().playOnAwake = false;
  }

  public void UpdateSpriteIds()
  {
    this.buttonDownSpriteId = this.buttonDownSprite.Length > 0 ? this.sprite.GetSpriteIdByName(this.buttonDownSprite) : -1;
    this.buttonUpSpriteId = this.buttonUpSprite.Length > 0 ? this.sprite.GetSpriteIdByName(this.buttonUpSprite) : -1;
    this.buttonPressedSpriteId = this.buttonPressedSprite.Length > 0 ? this.sprite.GetSpriteIdByName(this.buttonPressedSprite) : -1;
  }

  private void PlaySound(AudioClip source)
  {
    if (!(bool) (Object) this.GetComponent<AudioSource>() || !(bool) (Object) source)
      return;
    this.GetComponent<AudioSource>().PlayOneShot(source);
  }

  private IEnumerator coScale(Vector3 defaultScale, float startScale, float endScale)
  {
    float t0 = Time.realtimeSinceStartup;
    for (float num = 0.0f; (double) num < (double) this.scaleTime; num = Time.realtimeSinceStartup - t0)
    {
      this.transform.localScale = defaultScale * Mathf.Lerp(startScale, endScale, Mathf.Clamp01(num / this.scaleTime));
      yield return (object) 0;
    }
    this.transform.localScale = defaultScale * endScale;
  }

  private IEnumerator LocalWaitForSeconds(float seconds)
  {
    float t0 = Time.realtimeSinceStartup;
    for (float num = 0.0f; (double) num < (double) seconds; num = Time.realtimeSinceStartup - t0)
      yield return (object) 0;
  }

  private IEnumerator coHandleButtonPress(int fingerId)
  {
    this.buttonDown = true;
    bool buttonPressed = true;
    Vector3 defaultScale = this.transform.localScale;
    if ((double) this.targetScale != 1.0)
      yield return (object) this.StartCoroutine((IEnumerator) this.coScale(defaultScale, 1f, this.targetScale));
    this.PlaySound(this.buttonDownSound);
    if (this.buttonDownSpriteId != -1)
      this.sprite.spriteId = this.buttonDownSpriteId;
    if (this.ButtonDownEvent != null)
      this.ButtonDownEvent(this);
    while (true)
    {
      Vector3 pos = Vector3.zero;
      bool flag1 = true;
      if (fingerId != -1)
      {
        bool flag2 = false;
        for (int index = 0; index < Input.touchCount; ++index)
        {
          Touch touch = Input.GetTouch(index);
          if (touch.fingerId == fingerId)
          {
            if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
            {
              pos = (Vector3) touch.position;
              flag2 = true;
            }
            else
              break;
          }
        }
        if (!flag2)
          flag1 = false;
      }
      else
      {
        if (!Input.GetMouseButton(0))
          flag1 = false;
        pos = Input.mousePosition;
      }
      if (flag1)
      {
        Ray ray = this.viewCamera.ScreenPointToRay(pos);
        bool flag3 = this.GetComponent<Collider>().Raycast(ray, out RaycastHit _, float.PositiveInfinity);
        if (buttonPressed && !flag3)
        {
          if ((double) this.targetScale != 1.0)
            yield return (object) this.StartCoroutine((IEnumerator) this.coScale(defaultScale, this.targetScale, 1f));
          this.PlaySound(this.buttonUpSound);
          if (this.buttonUpSpriteId != -1)
            this.sprite.spriteId = this.buttonUpSpriteId;
          if (this.ButtonUpEvent != null)
            this.ButtonUpEvent(this);
          buttonPressed = false;
        }
        else if (!buttonPressed & flag3)
        {
          if ((double) this.targetScale != 1.0)
            yield return (object) this.StartCoroutine((IEnumerator) this.coScale(defaultScale, 1f, this.targetScale));
          this.PlaySound(this.buttonDownSound);
          if (this.buttonDownSpriteId != -1)
            this.sprite.spriteId = this.buttonDownSpriteId;
          if (this.ButtonDownEvent != null)
            this.ButtonDownEvent(this);
          buttonPressed = true;
        }
        if (buttonPressed && this.ButtonAutoFireEvent != null)
          this.ButtonAutoFireEvent(this);
        yield return (object) 0;
      }
      else
        break;
    }
    if (buttonPressed)
    {
      if ((double) this.targetScale != 1.0)
        yield return (object) this.StartCoroutine((IEnumerator) this.coScale(defaultScale, this.targetScale, 1f));
      this.PlaySound(this.buttonPressedSound);
      if (this.buttonPressedSpriteId != -1)
        this.sprite.spriteId = this.buttonPressedSpriteId;
      if ((bool) (Object) this.targetObject)
        this.targetObject.SendMessage(this.messageName);
      if (this.ButtonUpEvent != null)
        this.ButtonUpEvent(this);
      if (this.ButtonPressedEvent != null)
        this.ButtonPressedEvent(this);
      if (this.gameObject.activeInHierarchy)
        yield return (object) this.StartCoroutine((IEnumerator) this.LocalWaitForSeconds(this.pressedWaitTime));
      if (this.buttonUpSpriteId != -1)
        this.sprite.spriteId = this.buttonUpSpriteId;
    }
    this.buttonDown = false;
  }

  private void Update()
  {
    if (this.buttonDown)
      return;
    bool flag = false;
    if (Input.multiTouchEnabled)
    {
      for (int index = 0; index < Input.touchCount; ++index)
      {
        Touch touch = Input.GetTouch(index);
        if (touch.phase == TouchPhase.Began)
        {
          Ray ray = this.viewCamera.ScreenPointToRay((Vector3) touch.position);
          RaycastHit hitInfo;
          if (this.GetComponent<Collider>().Raycast(ray, out hitInfo, 1E+08f) && !Physics.Raycast(ray, hitInfo.distance - 0.01f))
          {
            this.StartCoroutine((IEnumerator) this.coHandleButtonPress(touch.fingerId));
            flag = true;
            break;
          }
        }
      }
    }
    if (flag || !Input.GetMouseButtonDown(0))
      return;
    Ray ray1 = this.viewCamera.ScreenPointToRay(Input.mousePosition);
    RaycastHit hitInfo1;
    if (!this.GetComponent<Collider>().Raycast(ray1, out hitInfo1, 1E+08f) || Physics.Raycast(ray1, hitInfo1.distance - 0.01f))
      return;
    this.StartCoroutine((IEnumerator) this.coHandleButtonPress(-1));
  }

  public delegate void ButtonHandlerDelegate(tk2dButton source);
}
