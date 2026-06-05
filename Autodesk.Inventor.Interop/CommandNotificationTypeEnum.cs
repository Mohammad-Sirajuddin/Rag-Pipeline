// Decompiled with JetBrains decompiler
// Type: Inventor.CommandNotificationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum specifying the type of command notifications sent when the ButtonDefinition is executed.</summary>
[Guid("A3C69826-28F7-4489-A5B4-8813F6B90DAB")]
public enum CommandNotificationTypeEnum
{
  /// <summary>Both OnActivateCommand and OnTerminateCommand notifications will be sent.</summary>
  kBothNotifications = 126721, // 0x0001EF01
  /// <summary>No notification will be sent.</summary>
  kNoNotification = 126722, // 0x0001EF02
}
