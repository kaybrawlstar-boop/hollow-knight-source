// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.AfterTakeDamageHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>Called at the end of the take damage function</summary>
/// <param name="hazardType"></param>
/// <param name="damageAmount"></param>
public delegate int AfterTakeDamageHandler(int hazardType, int damageAmount);
