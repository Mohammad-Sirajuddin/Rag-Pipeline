// Decompiled with JetBrains decompiler
// Type: Inventor.HealthStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants signifying the state of the Object.</summary>
[Guid("B9DF2F35-96D9-42D5-9505-14B94CF1D6F6")]
public enum HealthStatusEnum
{
  /// <summary>Object's status is not known.</summary>
  kUnknownHealth = 11777, // 0x00002E01
  /// <summary>Object is up to date.</summary>
  kUpToDateHealth = 11778, // 0x00002E02
  /// <summary>Object needs to be recomputed with respect to its 'driver(s)'.</summary>
  kOutOfDateHealth = 11779, // 0x00002E03
  /// <summary>Object is driven by data from other Object(s), and one or more of them have been disconnected.</summary>
  kDriverLostHealth = 11780, // 0x00002E04
  /// <summary>Object's internal state is in error.</summary>
  kInErrorHealth = 11781, // 0x00002E05
  /// <summary>Object has been destroyed. You may be holding on to an empty 'shell' of the Object.</summary>
  kDeletedHealth = 11782, // 0x00002E06
  /// <summary>Object cannot be evaluated.</summary>
  kCannotComputeHealth = 11783, // 0x00002E07
  /// <summary>Object has been suppressed.</summary>
  kSuppressedHealth = 11784, // 0x00002E08
  /// <summary>Object is beyond stop node in the browser.</summary>
  kBeyondStopNodeHealth = 11785, // 0x00002E09
  /// <summary>Object is inconsistent with another object.</summary>
  kInconsistentHealth = 11786, // 0x00002E0A
  /// <summary>Object's solution is redundant with another object.</summary>
  kRedundantHealth = 11787, // 0x00002E0B
  /// <summary>Object is newly added or unsuppressed and has not been solved yet.</summary>
  kNewlyAddedHealth = 11788, // 0x00002E0C
  /// <summary>Object has bad limits. e.g. max &lt; min.</summary>
  kInvalidLimitsHealth = 11789, // 0x00002E0D
  /// <summary>Object is locked Joint.</summary>
  kJointDOFLockedHealth = 11790, // 0x00002E0E
}
