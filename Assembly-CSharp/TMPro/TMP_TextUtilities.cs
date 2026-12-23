// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_TextUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace TMPro;

public static class TMP_TextUtilities
{
  private static Vector3[] m_rectWorldCorners = new Vector3[4];
  private const string k_lookupStringL = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-";
  private const string k_lookupStringU = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-";

  public static CaretInfo GetCursorInsertionIndex(
    TMP_Text textComponent,
    Vector3 position,
    Camera camera)
  {
    int nearestCharacter = TMP_TextUtilities.FindNearestCharacter(textComponent, position, camera, false);
    RectTransform rectTransform = textComponent.rectTransform;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    TMP_CharacterInfo tmpCharacterInfo = textComponent.textInfo.characterInfo[nearestCharacter];
    Vector3 vector3_1 = rectTransform.TransformPoint(tmpCharacterInfo.bottomLeft);
    Vector3 vector3_2 = rectTransform.TransformPoint(tmpCharacterInfo.topRight);
    return ((double) position.x - (double) vector3_1.x) / ((double) vector3_2.x - (double) vector3_1.x) < 0.5 ? new CaretInfo(nearestCharacter, CaretPosition.Left) : new CaretInfo(nearestCharacter, CaretPosition.Right);
  }

  public static int GetCursorIndexFromPosition(
    TMP_Text textComponent,
    Vector3 position,
    Camera camera)
  {
    int nearestCharacter = TMP_TextUtilities.FindNearestCharacter(textComponent, position, camera, false);
    RectTransform rectTransform = textComponent.rectTransform;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    TMP_CharacterInfo tmpCharacterInfo = textComponent.textInfo.characterInfo[nearestCharacter];
    Vector3 vector3_1 = rectTransform.TransformPoint(tmpCharacterInfo.bottomLeft);
    Vector3 vector3_2 = rectTransform.TransformPoint(tmpCharacterInfo.topRight);
    return ((double) position.x - (double) vector3_1.x) / ((double) vector3_2.x - (double) vector3_1.x) < 0.5 ? nearestCharacter : nearestCharacter + 1;
  }

  public static int GetCursorIndexFromPosition(
    TMP_Text textComponent,
    Vector3 position,
    Camera camera,
    out CaretPosition cursor)
  {
    int nearestCharacter = TMP_TextUtilities.FindNearestCharacter(textComponent, position, camera, false);
    RectTransform rectTransform = textComponent.rectTransform;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    TMP_CharacterInfo tmpCharacterInfo = textComponent.textInfo.characterInfo[nearestCharacter];
    Vector3 vector3_1 = rectTransform.TransformPoint(tmpCharacterInfo.bottomLeft);
    Vector3 vector3_2 = rectTransform.TransformPoint(tmpCharacterInfo.topRight);
    if (((double) position.x - (double) vector3_1.x) / ((double) vector3_2.x - (double) vector3_1.x) < 0.5)
    {
      cursor = CaretPosition.Left;
      return nearestCharacter;
    }
    cursor = CaretPosition.Right;
    return nearestCharacter;
  }

  public static bool IsIntersectingRectTransform(
    RectTransform rectTransform,
    Vector3 position,
    Camera camera)
  {
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    rectTransform.GetWorldCorners(TMP_TextUtilities.m_rectWorldCorners);
    return TMP_TextUtilities.PointIntersectRectangle(position, TMP_TextUtilities.m_rectWorldCorners[0], TMP_TextUtilities.m_rectWorldCorners[1], TMP_TextUtilities.m_rectWorldCorners[2], TMP_TextUtilities.m_rectWorldCorners[3]);
  }

  public static int FindIntersectingCharacter(
    TMP_Text text,
    Vector3 position,
    Camera camera,
    bool visibleOnly)
  {
    RectTransform rectTransform = text.rectTransform;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    for (int intersectingCharacter = 0; intersectingCharacter < text.textInfo.characterCount; ++intersectingCharacter)
    {
      TMP_CharacterInfo tmpCharacterInfo = text.textInfo.characterInfo[intersectingCharacter];
      if ((!visibleOnly || tmpCharacterInfo.isVisible) && (text.OverflowMode != TextOverflowModes.Page || (int) tmpCharacterInfo.pageNumber + 1 == text.pageToDisplay))
      {
        Vector3 a = rectTransform.TransformPoint(tmpCharacterInfo.bottomLeft);
        Vector3 b = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.topRight.y, 0.0f));
        Vector3 c = rectTransform.TransformPoint(tmpCharacterInfo.topRight);
        Vector3 d = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.bottomLeft.y, 0.0f));
        if (TMP_TextUtilities.PointIntersectRectangle(position, a, b, c, d))
          return intersectingCharacter;
      }
    }
    return -1;
  }

  public static int FindNearestCharacter(
    TMP_Text text,
    Vector3 position,
    Camera camera,
    bool visibleOnly)
  {
    RectTransform rectTransform = text.rectTransform;
    float num1 = float.PositiveInfinity;
    int nearestCharacter1 = 0;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    for (int nearestCharacter2 = 0; nearestCharacter2 < text.textInfo.characterCount; ++nearestCharacter2)
    {
      TMP_CharacterInfo tmpCharacterInfo = text.textInfo.characterInfo[nearestCharacter2];
      if ((!visibleOnly || tmpCharacterInfo.isVisible) && (text.OverflowMode != TextOverflowModes.Page || (int) tmpCharacterInfo.pageNumber + 1 == text.pageToDisplay))
      {
        Vector3 vector3_1 = rectTransform.TransformPoint(tmpCharacterInfo.bottomLeft);
        Vector3 vector3_2 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.topRight.y, 0.0f));
        Vector3 vector3_3 = rectTransform.TransformPoint(tmpCharacterInfo.topRight);
        Vector3 vector3_4 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.bottomLeft.y, 0.0f));
        if (TMP_TextUtilities.PointIntersectRectangle(position, vector3_1, vector3_2, vector3_3, vector3_4))
          return nearestCharacter2;
        float line1 = TMP_TextUtilities.DistanceToLine(vector3_1, vector3_2, position);
        float line2 = TMP_TextUtilities.DistanceToLine(vector3_2, vector3_3, position);
        float line3 = TMP_TextUtilities.DistanceToLine(vector3_3, vector3_4, position);
        float line4 = TMP_TextUtilities.DistanceToLine(vector3_4, vector3_1, position);
        float num2 = (double) line1 < (double) line2 ? line1 : line2;
        float num3 = (double) num2 < (double) line3 ? num2 : line3;
        float num4 = (double) num3 < (double) line4 ? num3 : line4;
        if ((double) num1 > (double) num4)
        {
          num1 = num4;
          nearestCharacter1 = nearestCharacter2;
        }
      }
    }
    return nearestCharacter1;
  }

  public static int FindIntersectingWord(TMP_Text text, Vector3 position, Camera camera)
  {
    RectTransform rectTransform = text.rectTransform;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    for (int intersectingWord = 0; intersectingWord < text.textInfo.wordCount; ++intersectingWord)
    {
      TMP_WordInfo tmpWordInfo = text.textInfo.wordInfo[intersectingWord];
      bool flag1 = false;
      Vector3 a = Vector3.zero;
      Vector3 b = Vector3.zero;
      Vector3 d = Vector3.zero;
      Vector3 c = Vector3.zero;
      float num1 = float.NegativeInfinity;
      float num2 = float.PositiveInfinity;
      for (int index1 = 0; index1 < tmpWordInfo.characterCount; ++index1)
      {
        int index2 = tmpWordInfo.firstCharacterIndex + index1;
        TMP_CharacterInfo tmpCharacterInfo = text.textInfo.characterInfo[index2];
        int lineNumber = (int) tmpCharacterInfo.lineNumber;
        bool flag2 = index2 <= text.maxVisibleCharacters && (int) tmpCharacterInfo.lineNumber <= text.maxVisibleLines && (text.OverflowMode != TextOverflowModes.Page || (int) tmpCharacterInfo.pageNumber + 1 == text.pageToDisplay);
        num1 = Mathf.Max(num1, tmpCharacterInfo.ascender);
        num2 = Mathf.Min(num2, tmpCharacterInfo.descender);
        if (!flag1 & flag2)
        {
          flag1 = true;
          a = new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.descender, 0.0f);
          b = new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.ascender, 0.0f);
          if (tmpWordInfo.characterCount == 1)
          {
            flag1 = false;
            d = new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f);
            c = new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f);
            a = rectTransform.TransformPoint(new Vector3(a.x, num2, 0.0f));
            b = rectTransform.TransformPoint(new Vector3(b.x, num1, 0.0f));
            c = rectTransform.TransformPoint(new Vector3(c.x, num1, 0.0f));
            d = rectTransform.TransformPoint(new Vector3(d.x, num2, 0.0f));
            if (TMP_TextUtilities.PointIntersectRectangle(position, a, b, c, d))
              return intersectingWord;
          }
        }
        if (flag1 && index1 == tmpWordInfo.characterCount - 1)
        {
          flag1 = false;
          d = new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f);
          c = new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f);
          a = rectTransform.TransformPoint(new Vector3(a.x, num2, 0.0f));
          b = rectTransform.TransformPoint(new Vector3(b.x, num1, 0.0f));
          c = rectTransform.TransformPoint(new Vector3(c.x, num1, 0.0f));
          d = rectTransform.TransformPoint(new Vector3(d.x, num2, 0.0f));
          if (TMP_TextUtilities.PointIntersectRectangle(position, a, b, c, d))
            return intersectingWord;
        }
        else if (flag1 && lineNumber != (int) text.textInfo.characterInfo[index2 + 1].lineNumber)
        {
          flag1 = false;
          d = new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f);
          c = new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f);
          a = rectTransform.TransformPoint(new Vector3(a.x, num2, 0.0f));
          b = rectTransform.TransformPoint(new Vector3(b.x, num1, 0.0f));
          c = rectTransform.TransformPoint(new Vector3(c.x, num1, 0.0f));
          d = rectTransform.TransformPoint(new Vector3(d.x, num2, 0.0f));
          num1 = float.NegativeInfinity;
          num2 = float.PositiveInfinity;
          if (TMP_TextUtilities.PointIntersectRectangle(position, a, b, c, d))
            return intersectingWord;
        }
      }
    }
    return -1;
  }

  public static int FindNearestWord(TMP_Text text, Vector3 position, Camera camera)
  {
    RectTransform rectTransform = text.rectTransform;
    float num1 = float.PositiveInfinity;
    int nearestWord1 = 0;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    for (int nearestWord2 = 0; nearestWord2 < text.textInfo.wordCount; ++nearestWord2)
    {
      TMP_WordInfo tmpWordInfo = text.textInfo.wordInfo[nearestWord2];
      bool flag1 = false;
      Vector3 vector3_1 = Vector3.zero;
      Vector3 vector3_2 = Vector3.zero;
      Vector3 zero1 = Vector3.zero;
      Vector3 zero2 = Vector3.zero;
      for (int index1 = 0; index1 < tmpWordInfo.characterCount; ++index1)
      {
        int index2 = tmpWordInfo.firstCharacterIndex + index1;
        TMP_CharacterInfo tmpCharacterInfo = text.textInfo.characterInfo[index2];
        int lineNumber = (int) tmpCharacterInfo.lineNumber;
        bool flag2 = index2 <= text.maxVisibleCharacters && (int) tmpCharacterInfo.lineNumber <= text.maxVisibleLines && (text.OverflowMode != TextOverflowModes.Page || (int) tmpCharacterInfo.pageNumber + 1 == text.pageToDisplay);
        if (!flag1 & flag2)
        {
          flag1 = true;
          vector3_1 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.descender, 0.0f));
          vector3_2 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.ascender, 0.0f));
          if (tmpWordInfo.characterCount == 1)
          {
            flag1 = false;
            Vector3 vector3_3 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
            Vector3 vector3_4 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
            if (TMP_TextUtilities.PointIntersectRectangle(position, vector3_1, vector3_2, vector3_4, vector3_3))
              return nearestWord2;
            float line1 = TMP_TextUtilities.DistanceToLine(vector3_1, vector3_2, position);
            float line2 = TMP_TextUtilities.DistanceToLine(vector3_2, vector3_4, position);
            float line3 = TMP_TextUtilities.DistanceToLine(vector3_4, vector3_3, position);
            float line4 = TMP_TextUtilities.DistanceToLine(vector3_3, vector3_1, position);
            float num2 = (double) line1 < (double) line2 ? line1 : line2;
            float num3 = (double) num2 < (double) line3 ? num2 : line3;
            float num4 = (double) num3 < (double) line4 ? num3 : line4;
            if ((double) num1 > (double) num4)
            {
              num1 = num4;
              nearestWord1 = nearestWord2;
            }
          }
        }
        if (flag1 && index1 == tmpWordInfo.characterCount - 1)
        {
          flag1 = false;
          Vector3 vector3_5 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
          Vector3 vector3_6 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
          if (TMP_TextUtilities.PointIntersectRectangle(position, vector3_1, vector3_2, vector3_6, vector3_5))
            return nearestWord2;
          float line5 = TMP_TextUtilities.DistanceToLine(vector3_1, vector3_2, position);
          float line6 = TMP_TextUtilities.DistanceToLine(vector3_2, vector3_6, position);
          float line7 = TMP_TextUtilities.DistanceToLine(vector3_6, vector3_5, position);
          float line8 = TMP_TextUtilities.DistanceToLine(vector3_5, vector3_1, position);
          float num5 = (double) line5 < (double) line6 ? line5 : line6;
          float num6 = (double) num5 < (double) line7 ? num5 : line7;
          float num7 = (double) num6 < (double) line8 ? num6 : line8;
          if ((double) num1 > (double) num7)
          {
            num1 = num7;
            nearestWord1 = nearestWord2;
          }
        }
        else if (flag1 && lineNumber != (int) text.textInfo.characterInfo[index2 + 1].lineNumber)
        {
          flag1 = false;
          Vector3 vector3_7 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
          Vector3 vector3_8 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
          if (TMP_TextUtilities.PointIntersectRectangle(position, vector3_1, vector3_2, vector3_8, vector3_7))
            return nearestWord2;
          float line9 = TMP_TextUtilities.DistanceToLine(vector3_1, vector3_2, position);
          float line10 = TMP_TextUtilities.DistanceToLine(vector3_2, vector3_8, position);
          float line11 = TMP_TextUtilities.DistanceToLine(vector3_8, vector3_7, position);
          float line12 = TMP_TextUtilities.DistanceToLine(vector3_7, vector3_1, position);
          float num8 = (double) line9 < (double) line10 ? line9 : line10;
          float num9 = (double) num8 < (double) line11 ? num8 : line11;
          float num10 = (double) num9 < (double) line12 ? num9 : line12;
          if ((double) num1 > (double) num10)
          {
            num1 = num10;
            nearestWord1 = nearestWord2;
          }
        }
      }
    }
    return nearestWord1;
  }

  public static int FindIntersectingLink(TMP_Text text, Vector3 position, Camera camera)
  {
    Transform transform = text.transform;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle(transform, (Vector2) position, camera, out position);
    for (int intersectingLink = 0; intersectingLink < text.textInfo.linkCount; ++intersectingLink)
    {
      TMP_LinkInfo tmpLinkInfo = text.textInfo.linkInfo[intersectingLink];
      bool flag = false;
      Vector3 a = Vector3.zero;
      Vector3 b = Vector3.zero;
      Vector3 zero1 = Vector3.zero;
      Vector3 zero2 = Vector3.zero;
      for (int index1 = 0; index1 < tmpLinkInfo.linkTextLength; ++index1)
      {
        int index2 = tmpLinkInfo.linkTextfirstCharacterIndex + index1;
        TMP_CharacterInfo tmpCharacterInfo = text.textInfo.characterInfo[index2];
        int lineNumber = (int) tmpCharacterInfo.lineNumber;
        if (text.OverflowMode != TextOverflowModes.Page || (int) tmpCharacterInfo.pageNumber + 1 == text.pageToDisplay)
        {
          if (!flag)
          {
            flag = true;
            a = transform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.descender, 0.0f));
            b = transform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.ascender, 0.0f));
            if (tmpLinkInfo.linkTextLength == 1)
            {
              flag = false;
              Vector3 d = transform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
              Vector3 c = transform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
              if (TMP_TextUtilities.PointIntersectRectangle(position, a, b, c, d))
                return intersectingLink;
            }
          }
          if (flag && index1 == tmpLinkInfo.linkTextLength - 1)
          {
            flag = false;
            Vector3 d = transform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
            Vector3 c = transform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
            if (TMP_TextUtilities.PointIntersectRectangle(position, a, b, c, d))
              return intersectingLink;
          }
          else if (flag && lineNumber != (int) text.textInfo.characterInfo[index2 + 1].lineNumber)
          {
            flag = false;
            Vector3 d = transform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
            Vector3 c = transform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
            if (TMP_TextUtilities.PointIntersectRectangle(position, a, b, c, d))
              return intersectingLink;
          }
        }
      }
    }
    return -1;
  }

  public static int FindNearestLink(TMP_Text text, Vector3 position, Camera camera)
  {
    RectTransform rectTransform = text.rectTransform;
    TMP_TextUtilities.ScreenPointToWorldPointInRectangle((Transform) rectTransform, (Vector2) position, camera, out position);
    float num1 = float.PositiveInfinity;
    int nearestLink1 = 0;
    for (int nearestLink2 = 0; nearestLink2 < text.textInfo.linkCount; ++nearestLink2)
    {
      TMP_LinkInfo tmpLinkInfo = text.textInfo.linkInfo[nearestLink2];
      bool flag = false;
      Vector3 vector3_1 = Vector3.zero;
      Vector3 vector3_2 = Vector3.zero;
      Vector3 zero1 = Vector3.zero;
      Vector3 zero2 = Vector3.zero;
      for (int index1 = 0; index1 < tmpLinkInfo.linkTextLength; ++index1)
      {
        int index2 = tmpLinkInfo.linkTextfirstCharacterIndex + index1;
        TMP_CharacterInfo tmpCharacterInfo = text.textInfo.characterInfo[index2];
        int lineNumber = (int) tmpCharacterInfo.lineNumber;
        if (text.OverflowMode != TextOverflowModes.Page || (int) tmpCharacterInfo.pageNumber + 1 == text.pageToDisplay)
        {
          if (!flag)
          {
            flag = true;
            vector3_1 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.descender, 0.0f));
            vector3_2 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.bottomLeft.x, tmpCharacterInfo.ascender, 0.0f));
            if (tmpLinkInfo.linkTextLength == 1)
            {
              flag = false;
              Vector3 vector3_3 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
              Vector3 vector3_4 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
              if (TMP_TextUtilities.PointIntersectRectangle(position, vector3_1, vector3_2, vector3_4, vector3_3))
                return nearestLink2;
              float line1 = TMP_TextUtilities.DistanceToLine(vector3_1, vector3_2, position);
              float line2 = TMP_TextUtilities.DistanceToLine(vector3_2, vector3_4, position);
              float line3 = TMP_TextUtilities.DistanceToLine(vector3_4, vector3_3, position);
              float line4 = TMP_TextUtilities.DistanceToLine(vector3_3, vector3_1, position);
              float num2 = (double) line1 < (double) line2 ? line1 : line2;
              float num3 = (double) num2 < (double) line3 ? num2 : line3;
              float num4 = (double) num3 < (double) line4 ? num3 : line4;
              if ((double) num1 > (double) num4)
              {
                num1 = num4;
                nearestLink1 = nearestLink2;
              }
            }
          }
          if (flag && index1 == tmpLinkInfo.linkTextLength - 1)
          {
            flag = false;
            Vector3 vector3_5 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
            Vector3 vector3_6 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
            if (TMP_TextUtilities.PointIntersectRectangle(position, vector3_1, vector3_2, vector3_6, vector3_5))
              return nearestLink2;
            float line5 = TMP_TextUtilities.DistanceToLine(vector3_1, vector3_2, position);
            float line6 = TMP_TextUtilities.DistanceToLine(vector3_2, vector3_6, position);
            float line7 = TMP_TextUtilities.DistanceToLine(vector3_6, vector3_5, position);
            float line8 = TMP_TextUtilities.DistanceToLine(vector3_5, vector3_1, position);
            float num5 = (double) line5 < (double) line6 ? line5 : line6;
            float num6 = (double) num5 < (double) line7 ? num5 : line7;
            float num7 = (double) num6 < (double) line8 ? num6 : line8;
            if ((double) num1 > (double) num7)
            {
              num1 = num7;
              nearestLink1 = nearestLink2;
            }
          }
          else if (flag && lineNumber != (int) text.textInfo.characterInfo[index2 + 1].lineNumber)
          {
            flag = false;
            Vector3 vector3_7 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.descender, 0.0f));
            Vector3 vector3_8 = rectTransform.TransformPoint(new Vector3(tmpCharacterInfo.topRight.x, tmpCharacterInfo.ascender, 0.0f));
            if (TMP_TextUtilities.PointIntersectRectangle(position, vector3_1, vector3_2, vector3_8, vector3_7))
              return nearestLink2;
            float line9 = TMP_TextUtilities.DistanceToLine(vector3_1, vector3_2, position);
            float line10 = TMP_TextUtilities.DistanceToLine(vector3_2, vector3_8, position);
            float line11 = TMP_TextUtilities.DistanceToLine(vector3_8, vector3_7, position);
            float line12 = TMP_TextUtilities.DistanceToLine(vector3_7, vector3_1, position);
            float num8 = (double) line9 < (double) line10 ? line9 : line10;
            float num9 = (double) num8 < (double) line11 ? num8 : line11;
            float num10 = (double) num9 < (double) line12 ? num9 : line12;
            if ((double) num1 > (double) num10)
            {
              num1 = num10;
              nearestLink1 = nearestLink2;
            }
          }
        }
      }
    }
    return nearestLink1;
  }

  private static bool PointIntersectRectangle(
    Vector3 m,
    Vector3 a,
    Vector3 b,
    Vector3 c,
    Vector3 d)
  {
    Vector3 vector3_1 = b - a;
    Vector3 rhs1 = m - a;
    Vector3 vector3_2 = c - b;
    Vector3 rhs2 = m - b;
    float num1 = Vector3.Dot(vector3_1, rhs1);
    float num2 = Vector3.Dot(vector3_2, rhs2);
    return 0.0 <= (double) num1 && (double) num1 <= (double) Vector3.Dot(vector3_1, vector3_1) && 0.0 <= (double) num2 && (double) num2 <= (double) Vector3.Dot(vector3_2, vector3_2);
  }

  public static bool ScreenPointToWorldPointInRectangle(
    Transform transform,
    Vector2 screenPoint,
    Camera cam,
    out Vector3 worldPoint)
  {
    worldPoint = (Vector3) Vector2.zero;
    Ray ray = RectTransformUtility.ScreenPointToRay(cam, screenPoint);
    float enter;
    if (!new Plane(transform.rotation * Vector3.back, transform.position).Raycast(ray, out enter))
      return false;
    worldPoint = ray.GetPoint(enter);
    return true;
  }

  private static bool IntersectLinePlane(
    TMP_TextUtilities.LineSegment line,
    Vector3 point,
    Vector3 normal,
    out Vector3 intersectingPoint)
  {
    intersectingPoint = Vector3.zero;
    Vector3 rhs1 = line.Point2 - line.Point1;
    Vector3 rhs2 = line.Point1 - point;
    float f = Vector3.Dot(normal, rhs1);
    float num1 = -Vector3.Dot(normal, rhs2);
    if ((double) Mathf.Abs(f) < (double) Mathf.Epsilon)
      return (double) num1 == 0.0;
    float num2 = num1 / f;
    if ((double) num2 < 0.0 || (double) num2 > 1.0)
      return false;
    intersectingPoint = line.Point1 + num2 * rhs1;
    return true;
  }

  public static float DistanceToLine(Vector3 a, Vector3 b, Vector3 point)
  {
    Vector3 vector3_1 = b - a;
    Vector3 vector3_2 = a - point;
    float num = Vector3.Dot(vector3_1, vector3_2);
    if ((double) num > 0.0)
      return Vector3.Dot(vector3_2, vector3_2);
    Vector3 vector3_3 = point - b;
    if ((double) Vector3.Dot(vector3_1, vector3_3) > 0.0)
      return Vector3.Dot(vector3_3, vector3_3);
    Vector3 vector3_4 = vector3_2 - vector3_1 * (num / Vector3.Dot(vector3_1, vector3_1));
    return Vector3.Dot(vector3_4, vector3_4);
  }

  public static char ToLowerFast(char c)
  {
    return "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-"[(int) c];
  }

  public static char ToUpperFast(char c)
  {
    return "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-"[(int) c];
  }

  public static int GetSimpleHashCode(string s)
  {
    int simpleHashCode = 0;
    for (int index = 0; index < s.Length; ++index)
      simpleHashCode = (simpleHashCode << 5) + simpleHashCode ^ (int) s[index];
    return simpleHashCode;
  }

  public static uint GetSimpleHashCodeLowercase(string s)
  {
    uint hashCodeLowercase = 5381;
    for (int index = 0; index < s.Length; ++index)
      hashCodeLowercase = (hashCodeLowercase << 5) + hashCodeLowercase ^ (uint) TMP_TextUtilities.ToLowerFast(s[index]);
    return hashCodeLowercase;
  }

  public static int HexToInt(char hex)
  {
    switch (hex)
    {
      case '0':
        return 0;
      case '1':
        return 1;
      case '2':
        return 2;
      case '3':
        return 3;
      case '4':
        return 4;
      case '5':
        return 5;
      case '6':
        return 6;
      case '7':
        return 7;
      case '8':
        return 8;
      case '9':
        return 9;
      case 'A':
        return 10;
      case 'B':
        return 11;
      case 'C':
        return 12;
      case 'D':
        return 13;
      case 'E':
        return 14;
      case 'F':
        return 15;
      case 'a':
        return 10;
      case 'b':
        return 11;
      case 'c':
        return 12;
      case 'd':
        return 13;
      case 'e':
        return 14;
      case 'f':
        return 15;
      default:
        return 15;
    }
  }

  public static int StringToInt(string s)
  {
    int num = 0;
    for (int index = 0; index < s.Length; ++index)
      num += TMP_TextUtilities.HexToInt(s[index]) * (int) Mathf.Pow(16f, (float) (s.Length - 1 - index));
    return num;
  }

  private struct LineSegment(Vector3 p1, Vector3 p2)
  {
    public Vector3 Point1 = p1;
    public Vector3 Point2 = p2;
  }
}
