// Decompiled with JetBrains decompiler
// Type: Inventor.PropertiesForDesignTrackingControlEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Design Tracking Control {D861FB30-3136-11d1-9E92-0060B03C1CA6}: Inventor-defined Property Set dealing with maintaining control under multi-user scenarios.</summary>
[Guid("9C88D3A2-C3EB-11D3-B79E-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum PropertiesForDesignTrackingControlEnum
{
  /// <summary>Checked Out By: String (VT_BSTR), Editable, UI on Status Page, Always present (default=empty string), If checked out, the name of the person who has this checked out.</summary>
  kCheckedOutByDesignTrackingControl = 5,
  /// <summary>Checked Out Date: Date (VT_FILETIME), Editable, No UI, Always present (default=0), If checked out, the check out date/time.</summary>
  kCheckedOutDateDesignTrackingControl = 6,
  /// <summary>Last Check In By: String (VT_BSTR), Editable, UI on Status Page, Always present (default=empty string), Name of the person who last checked this file in.</summary>
  kCheckInByDesignTrackingControl = 7,
  /// <summary>Last Check In Date: Date (VT_FILETIME), Editable, No UI, Always present (default=0), Time of the last check in.</summary>
  kCheckInDateDesignTrackingControl = 8,
  /// <summary>Check Out Work Group: String (VT_BSTR), Editable , No UI , Always present (default=0), Work group the file belongs to.</summary>
  kCheckOutWorkGroupDesignTrackingControl = 9,
  /// <summary>Check Out Work Space: String (VT_BSTR), Editable , No UI, Always present (default=0), Work space the file belongs to.</summary>
  kCheckOutWorkSpaceDesignTrackingControl = 11, // 0x0000000B
  /// <summary>Check Out Version: String (VT_I4), Editable , No UI, Always present (default=0), Version of check out.</summary>
  kCheckOutVersionDesignTrackingControls = 12, // 0x0000000C
  /// <summary>Next Version: String (VT_I4), Editable , No UI, Always present (default=0), Next version to create on Save.</summary>
  kNextVersionDesignTrackingControl = 13, // 0x0000000D
  /// <summary>Current Version: String (VT_I4), Editable , No UI, Always present (default=0), Current version of check out.</summary>
  kCurrentVersionDesignTrackingControl = 14, // 0x0000000E
  /// <summary>Previous Version: String (VT_I4), Editable , No UI, Always present (default=0), Version that was edited to create this.</summary>
  kPreviousVersionDesignTrackingControl = 15, // 0x0000000F
  /// <summary>Last Saved By: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Last saved by author.</summary>
  kLastSavedByDesignTrackingControl = 16, // 0x00000010
  /// <summary>Last Saved Date: Date (VT_FILETIME), Editable, No UI, Always present (default=0), Time of the last save.</summary>
  kLastSavedDateDesignTrackingControl = 17, // 0x00000011
  /// <summary>OBSOLETE Defer Updates: Boolean (VT_BOOL), Editable, No UI, Always present (default=FALSE), OBSOLETE_Moved to Design Tracking Properties set.</summary>
  kDrawingDeferUpdateDesignTrackingControl = 19, // 0x00000013
}
