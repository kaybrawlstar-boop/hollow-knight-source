// Decompiled with JetBrains decompiler
// Type: SpriteFlash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class SpriteFlash : MonoBehaviour
{
  private Renderer rend;
  private Color flashColour;
  private float amount;
  private float timeUp;
  private float stayTime;
  private float timeDown;
  private int flashingState;
  private float flashTimer;
  private float amountCurrent;
  private float t;
  private bool repeatFlash;
  private bool cancelFlash;
  private float geoTimer;
  private bool geoFlash;
  private MaterialPropertyBlock block;
  private bool sendToChildren = true;

  private void Start()
  {
    if ((UnityEngine.Object) this.rend == (UnityEngine.Object) null)
      this.rend = this.GetComponent<Renderer>();
    if (this.block != null)
      return;
    this.block = new MaterialPropertyBlock();
  }

  private void OnDisable()
  {
    if ((UnityEngine.Object) this.rend == (UnityEngine.Object) null)
      this.rend = this.GetComponent<Renderer>();
    if (this.block == null)
      this.block = new MaterialPropertyBlock();
    this.block.SetFloat("_FlashAmount", 0.0f);
    this.rend.SetPropertyBlock(this.block);
    this.flashTimer = 0.0f;
    this.flashingState = 0;
    this.repeatFlash = false;
    this.cancelFlash = false;
    this.geoFlash = false;
  }

  private void Update()
  {
    if (this.cancelFlash)
    {
      this.block.SetFloat("_FlashAmount", 0.0f);
      this.rend.SetPropertyBlock(this.block);
      this.flashingState = 0;
      this.cancelFlash = false;
    }
    if (this.flashingState == 1)
    {
      if ((double) this.flashTimer < (double) this.timeUp)
      {
        this.flashTimer += Time.deltaTime;
        this.t = this.flashTimer / this.timeUp;
        this.amountCurrent = Mathf.Lerp(0.0f, this.amount, this.t);
        this.block.SetFloat("_FlashAmount", this.amountCurrent);
        this.rend.SetPropertyBlock(this.block);
      }
      else
      {
        this.block.SetFloat("_FlashAmount", this.amount);
        this.rend.SetPropertyBlock(this.block);
        this.flashTimer = 0.0f;
        this.flashingState = 2;
      }
    }
    if (this.flashingState == 2)
    {
      if ((double) this.flashTimer < (double) this.stayTime)
      {
        this.flashTimer += Time.deltaTime;
      }
      else
      {
        this.flashTimer = 0.0f;
        this.flashingState = 3;
      }
    }
    if (this.flashingState == 3)
    {
      if ((double) this.flashTimer < (double) this.timeDown)
      {
        this.flashTimer += Time.deltaTime;
        this.t = this.flashTimer / this.timeDown;
        this.amountCurrent = Mathf.Lerp(this.amount, 0.0f, this.t);
        this.block.SetFloat("_FlashAmount", this.amountCurrent);
        this.rend.SetPropertyBlock(this.block);
      }
      else
      {
        this.block.SetFloat("_FlashAmount", 0.0f);
        this.rend.SetPropertyBlock(this.block);
        this.flashTimer = 0.0f;
        this.flashingState = !this.repeatFlash ? 0 : 1;
      }
    }
    if (!this.geoFlash)
      return;
    if ((double) this.geoTimer > 0.0)
    {
      this.geoTimer -= Time.deltaTime;
    }
    else
    {
      this.FlashingSuperDash();
      this.geoFlash = false;
    }
  }

  public void GeoFlash()
  {
    this.geoFlash = true;
    this.geoTimer = 0.25f;
  }

  public void flash(
    Color flashColour_var,
    float amount_var,
    float timeUp_var,
    float stayTime_var,
    float timeDown_var)
  {
    this.flashColour = flashColour_var;
    this.amount = amount_var;
    this.timeUp = timeUp_var;
    this.stayTime = stayTime_var;
    this.timeDown = timeDown_var;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
  }

  public void CancelFlash() => this.cancelFlash = true;

  public void FlashingSuperDash()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.7f;
    this.timeUp = 0.1f;
    this.stayTime = 0.01f;
    this.timeDown = 0.1f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = true;
    this.SendToChildren(new Action(this.FlashingSuperDash));
  }

  public void FlashingGhostWounded()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.7f;
    this.timeUp = 0.5f;
    this.stayTime = 0.01f;
    this.timeDown = 0.5f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = true;
    this.SendToChildren(new Action(this.FlashingGhostWounded));
  }

  public void FlashingWhiteStay()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.6f;
    this.timeUp = 0.01f;
    this.stayTime = 999f;
    this.timeDown = 0.01f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = true;
    this.SendToChildren(new Action(this.FlashingWhiteStay));
  }

  public void FlashingWhiteStayMoth()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.6f;
    this.timeUp = 2f;
    this.stayTime = 9999f;
    this.timeDown = 2f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = true;
    this.SendToChildren(new Action(this.FlashingWhiteStayMoth));
  }

  public void FlashingFury()
  {
    this.Start();
    this.flashColour = new Color(0.71f, 0.18f, 0.18f);
    this.amount = 0.75f;
    this.timeUp = 0.25f;
    this.stayTime = 0.01f;
    this.timeDown = 0.25f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = true;
    this.SendToChildren(new Action(this.FlashingFury));
  }

  public void FlashingOrange()
  {
    this.flashColour = new Color(1f, 0.31f, 0.0f);
    this.amount = 0.7f;
    this.timeUp = 0.1f;
    this.stayTime = 0.01f;
    this.timeDown = 0.1f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = true;
    this.SendToChildren(new Action(this.FlashingOrange));
  }

  public void flashInfected()
  {
    if (this.block == null)
      this.block = new MaterialPropertyBlock();
    this.flashColour = new Color(1f, 0.31f, 0.0f);
    this.amount = 0.9f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.25f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashInfected));
  }

  public void flashDung()
  {
    if (this.block == null)
      this.block = new MaterialPropertyBlock();
    this.flashColour = new Color(0.45f, 0.27f, 0.0f);
    this.amount = 0.9f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.25f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashDung));
  }

  public void flashDungQuick()
  {
    if (this.block == null)
      this.block = new MaterialPropertyBlock();
    this.flashColour = new Color(0.45f, 0.27f, 0.0f);
    this.amount = 0.75f;
    this.timeUp = 1f / 1000f;
    this.stayTime = 0.05f;
    this.timeDown = 0.1f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashDungQuick));
  }

  public void flashSporeQuick()
  {
    if (this.block == null)
      this.block = new MaterialPropertyBlock();
    this.flashColour = new Color(0.95f, 0.9f, 0.15f);
    this.amount = 0.75f;
    this.timeUp = 1f / 1000f;
    this.stayTime = 0.05f;
    this.timeDown = 0.1f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashSporeQuick));
  }

  public void flashWhiteQuick()
  {
    if (this.block == null)
      this.block = new MaterialPropertyBlock();
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 1f;
    this.timeUp = 1f / 1000f;
    this.stayTime = 0.05f;
    this.timeDown = 1f / 1000f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashWhiteQuick));
  }

  public void flashInfectedLong()
  {
    this.flashColour = new Color(1f, 0.31f, 0.0f);
    this.amount = 0.9f;
    this.timeUp = 0.01f;
    this.stayTime = 0.25f;
    this.timeDown = 0.35f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashInfectedLong));
  }

  public void flashArmoured()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.9f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.25f;
    if (this.block != null)
    {
      this.block.Clear();
      this.block.SetColor("_FlashColor", this.flashColour);
    }
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashArmoured));
  }

  public void flashBenchRest()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.7f;
    this.timeUp = 0.01f;
    this.stayTime = 0.1f;
    this.timeDown = 0.75f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashBenchRest));
  }

  public void flashDreamImpact()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.9f;
    this.timeUp = 0.01f;
    this.stayTime = 0.25f;
    this.timeDown = 0.75f;
    if (this.block != null)
    {
      this.block.Clear();
      this.block.SetColor("_FlashColor", this.flashColour);
    }
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashDreamImpact));
  }

  public void flashMothDepart()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.75f;
    this.timeUp = 1.9f;
    this.stayTime = 1f;
    this.timeDown = 0.25f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashMothDepart));
  }

  public void flashSoulGet()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.5f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.25f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashSoulGet));
  }

  public void flashShadeGet()
  {
    this.flashColour = new Color(0.0f, 0.0f, 0.0f);
    this.amount = 0.5f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.25f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashShadeGet));
  }

  public void flashWhiteLong()
  {
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 1f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 2f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashWhiteLong));
  }

  public void flashOvercharmed()
  {
    this.flashColour = new Color(0.72f, 0.376f, 0.72f);
    this.amount = 0.75f;
    this.timeUp = 0.2f;
    this.stayTime = 0.01f;
    this.timeDown = 0.5f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashOvercharmed));
  }

  public void flashFocusHeal()
  {
    this.Start();
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.85f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.35f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashFocusHeal));
  }

  public void flashFocusGet()
  {
    this.Start();
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.5f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.35f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashFocusGet));
  }

  public void flashWhitePulse()
  {
    this.Start();
    this.flashColour = new Color(1f, 1f, 1f);
    this.amount = 0.35f;
    this.timeUp = 0.5f;
    this.stayTime = 0.01f;
    this.timeDown = 0.75f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashWhitePulse));
  }

  public void flashHealBlue()
  {
    this.flashColour = new Color(0.0f, 0.584f, 1f);
    this.amount = 0.75f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.5f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.flashHealBlue));
  }

  public void FlashShadowRecharge()
  {
    this.Start();
    this.flashColour = new Color(0.0f, 0.0f, 0.0f);
    this.amount = 0.75f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.35f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.FlashShadowRecharge));
  }

  public void flashInfectedLoop()
  {
    this.flashColour = new Color(1f, 0.31f, 0.0f);
    this.amount = 0.9f;
    this.timeUp = 0.2f;
    this.stayTime = 0.01f;
    this.timeDown = 0.2f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = true;
    this.SendToChildren(new Action(this.flashInfectedLoop));
  }

  public void FlashGrimmflame()
  {
    this.Start();
    this.flashColour = new Color(1f, 0.25f, 0.25f);
    this.amount = 0.75f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 1f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.FlashGrimmflame));
  }

  public void FlashGrimmHit()
  {
    this.Start();
    this.flashColour = new Color(1f, 0.25f, 0.25f);
    this.amount = 0.75f;
    this.timeUp = 0.01f;
    this.stayTime = 0.01f;
    this.timeDown = 0.25f;
    this.block.Clear();
    this.block.SetColor("_FlashColor", this.flashColour);
    this.flashingState = 1;
    this.flashTimer = 0.0f;
    this.repeatFlash = false;
    this.SendToChildren(new Action(this.FlashGrimmHit));
  }

  private void SendToChildren(Action function)
  {
    if (!this.sendToChildren)
      return;
    foreach (SpriteFlash componentsInChild in this.GetComponentsInChildren<SpriteFlash>())
    {
      if (!((UnityEngine.Object) componentsInChild == (UnityEngine.Object) this))
      {
        componentsInChild.sendToChildren = false;
        ((object) componentsInChild).GetType().GetMethod(function.Method.Name).Invoke((object) componentsInChild, (object[]) null);
      }
    }
  }
}
