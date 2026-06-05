// Decompiled with JetBrains decompiler
// Type: Inventor.PropertiesForDesignTrackingPropertiesEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Design Tracking Properties, InternalName: {32853F0F-3444-11d1-9E93-0060B03C1CA6}, Name: Design Tracking Properties - This Enum contains values that correspond with the ID's of the Property objects within the Design Tracking Properties PropertySet object.</summary>
[Guid("ABE45863-B4EE-11D3-B79D-0060B0F159EF")]
public enum PropertiesForDesignTrackingPropertiesEnum
{
  /// <summary>Creation Time: Date (VT_FILETIME), Read Only, UI on Project Page, Always present (default=data creation time), Time the data in this file was first created. Will remain the same after Save As or Copy operations.</summary>
  kCreationDateDesignTrackingProperties = 4,
  /// <summary>Part Number: String (VT_BSTR), Editable, UI on Project Page, Always present (default=Filename), Tracking number assigned to the Part.</summary>
  kPartNumberDesignTrackingProperties = 5,
  /// <summary>Project: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), Project for which this Part was generated.</summary>
  kProjectDesignTrackingProperties = 7,
  /// <summary>Cost Center: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), Cost Center responsible for the Project.</summary>
  kCostCenterDesignTrackingProperties = 9,
  /// <summary>Checked By: String (VT_BSTR), Editable, UI on Status Page, Always present (default=empty string), Name of the person checking the Part.</summary>
  kCheckedByDesignTrackingProperties = 10, // 0x0000000A
  /// <summary>Date Checked: Date (VT_FILETIME), Editable, UI on Status Page, Always present (default=0), Time on which the check was performed.</summary>
  kDateCheckedDesignTrackingProperties = 11, // 0x0000000B
  /// <summary>Engr Approved By: String (VT_BSTR), Editable, UI on Status Page, Always present (default=empty string), Name of the person approving the Part's engineering aspect.</summary>
  kEngrApprovedByDesignTrackingProperties = 12, // 0x0000000C
  /// <summary>Engr Date Approved: Date (VT_FILETIME), Editable, UI on Status Page, Always present (default=0), Time on which the approval of the Part's engineering was performed.</summary>
  kDateEngrApprovedDesignTrackingProperties = 13, // 0x0000000D
  /// <summary>User Status: String (VT_BSTR), Editable, UI on Status Page, Always present (default=empty string), Status of the Part.</summary>
  kUserStatusDesignTrackingProperties = 17, // 0x00000011
  /// <summary>Material: String (VT_BSTR), Read Only, UI in Material command, Always present (default=empty string), Name of the material used to build the Part.</summary>
  kMaterialDesignTrackingProperties = 20, // 0x00000014
  /// <summary>Part Property Revision Id: GUID (VT_CLSID), Editable, No UI, Always present (default=initial GUID), GUID representing revision of Part properties (SummaryInformation, DocumentSummaryInformation, UserDefinedProperties and DesignTrackingProperties).</summary>
  kPartPropRevIdDesignTrackingProperties = 21, // 0x00000015
  /// <summary>Catalog Web Link: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), If this is a Part from a Catalog, the Web address of the Catalog provider.</summary>
  kCatalogWebLinkDesignTrackingProperties = 23, // 0x00000017
  /// <summary>Part Icon: Clipdata (VT_CLIPDATA), Read Only, No UI, Need not be present, Special icon to be used wherever appropriate (eg: Windows Explorer).</summary>
  kPartIconDesignTrackingProperties = 28, // 0x0000001C
  /// <summary>Description: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), A user-defined description of the contents of this file.</summary>
  kDescriptionDesignTrackingProperties = 29, // 0x0000001D
  /// <summary>Vendor: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), Name of the vendor from which this Part is purchased.</summary>
  kVendorDesignTrackingProperties = 30, // 0x0000001E
  /// <summary>Document SubType: GUID (VT_CLSID), Read Only, No UI, Always present (default=Document's CLSID), Finer classification of this Document's type. Document's type can be retrived by calling ::ReadClassStg on the root-storage.</summary>
  kDocSubTypeDesignTrackingProperties = 31, // 0x0000001F
  /// <summary>Document SubType Name: String (VT_BSTR), Read Only, No UI, Always present (default=Document Type name), Display name of the finer classification of this Document's type.</summary>
  kDocSubTypeNameDesignTrackingProperties = 32, // 0x00000020
  /// <summary>Proxy Refresh Date: Date (VT_FILETIME), Read Only, No UI, Always present (default=0), If this is Proxy file for a Part, the date/time when it was last refreshed with respect to the Part.</summary>
  kProxyRefreshDateDesignTrackingProperties = 33, // 0x00000021
  /// <summary>Mfg Approved By: String (VT_BSTR), Editable, UI on Project Page, Need not be present, Name of the person approving the Part's manufacturing aspect.</summary>
  kMfgApprovedByDesignTrackingProperties = 34, // 0x00000022
  /// <summary>Mfg Date Approved: Date (VT_FILETIME), Editable, UI on Project Page, Always present (default=0), Time on which the approval of the Part's manufacturing was performed.</summary>
  kDateMfgApprovedDesignTrackingProperties = 35, // 0x00000023
  /// <summary>Cost: Currency (VT_CY), Editable, UI on Project Page, Always present (default=0), Cost of the Part.</summary>
  kCostDesignTrackingProperties = 36, // 0x00000024
  /// <summary>Standard: String (VT_BSTR), Editable, No UI, Always present (default=empty string), If non-NULL, this is the specific standard that governs this component family.</summary>
  kStandardDesignTrackingProperties = 37, // 0x00000025
  /// <summary>Design Status: Long (VT_I4), Editable, UI on Status Page, Always present (default=0), 0=Not Set, 1=Work In Progress, 2=Pending, 3=Released.</summary>
  kDesignStatusDesignTrackingProperties = 40, // 0x00000028
  /// <summary>Designer: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), If non-NULL, this is the name of the designer of this model.</summary>
  kDesignerDesignTrackingProperties = 41, // 0x00000029
  /// <summary>Engineer: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), If non-NULL, this is the name of the engineer responsible for this model.</summary>
  kEngineerDesignTrackingProperties = 42, // 0x0000002A
  /// <summary>Authority: String (VT_BSTR), Editable, UI on Project Page, Always present (default=empty string), If non-NULL, this signifies the authorization of this model.</summary>
  kAuthorityDesignTrackingProperties = 43, // 0x0000002B
  /// <summary>Parameterized Template: Bool (VT_BOOL), Read Only, No UI, Always present (default=FALSE), Whether this model is a parameterized template to produce other models.</summary>
  kParameterizedTemplateDesignTrackingProperties = 44, // 0x0000002C
  /// <summary>Template Row: GUID (VT_CLSID), Read Only, No UI, Need not be present, The row of parameters in the template from which this model was derived.</summary>
  kTemplateRowDesignTrackingProperties = 45, // 0x0000002D
  /// <summary>External Property Revision Id: GUID (VT_CLSID), Editable, No UI, Always present (default=initial GUID), GUID representing revision of external property sets (created by Third Parties).</summary>
  kExternalPropRevIdDesignTrackingProperties = 46, // 0x0000002E
  /// <summary>Standard Revision: String (VT_BSTR), Editable, No UI, Always present (default=empty string), Applicable when Standard is non-NULL. Indicates the particular version of the international standard being applied to the component.</summary>
  kStandardRevisionDesignTrackingProperties = 47, // 0x0000002F
  /// <summary>Manufacturer: String (VT_BSTR), Editable, No UI, Always present (default=Standard), This is the name of the manufacturer or supplier of this component.</summary>
  kManufacturerDesignTrackingProperties = 48, // 0x00000030
  /// <summary>Standards Organization: String (VT_BSTR), Editable, No UI, Always present (default=Custom), This is the name of the organization that developed the specific standard to which this family might belong.</summary>
  kStandardsOrganizationDesignTrackingProperties = 49, // 0x00000031
  /// <summary>Language: String (VT_BSTR), Read Only, No UI, Always present (default=empty string), If non-NULL, this is the language (specified in ISO 639-2 alpha-3) being used for displaying the user-friendly names of various pieces of data.</summary>
  kLanguageDesignTrackingProperties = 50, // 0x00000032
  /// <summary>Defer Updates: Boolean (VT_BOOL), Editable, No UI, Always present?? (default=FALSE), Whether to suspend drawing updates that reflect changes in its referenced files.</summary>
  kDrawingDeferUpdateDesignTrackingProperties = 51, // 0x00000033
  /// <summary>Stock Number: String (VT_BSTR), Editable, UI on Project Page, Always present (default=Filename), Stock number assigned to the Part.</summary>
  kStockNumberDesignTrackingProperties = 55, // 0x00000037
  /// <summary>Categories: String (VT_BSTR), Read Only, No UI, XML string providing the complete categorization of this model, along with the mappings of the Category Parameters to parameters within this Document.</summary>
  kCategoriesDesignTrackingProperties = 56, // 0x00000038
  /// <summary>Weld Material: String (VT_BSTR), Read Only, No UI, Always present (default=empty string), Name of the material used for Weld Beads.</summary>
  kWeldMaterialDesignTrackingProperties = 57, // 0x00000039
  /// <summary>Mass: Double (VT_R4), Read Only, No UI, Always present (default=-1), Mass.</summary>
  kMassDesignTrackingProperties = 58, // 0x0000003A
  /// <summary>SurfaceArea: Double (VT_R4), Read Only, No UI, Always present (default=-1), SurfaceArea.</summary>
  kSurfaceAreaDesignTrackingProperties = 59, // 0x0000003B
  /// <summary>Volume: Double (VT_R4), Read Only, No UI, Always present (default=-1), Volume.</summary>
  kVolumeDesignTrackingProperties = 60, // 0x0000003C
  /// <summary>Density: Double (VT_R4), Read Only, No UI, Always present (default=-1), Density.</summary>
  kDensityDesignTrackingProperties = 61, // 0x0000003D
  /// <summary>Valid MassProps: Long (VT_I4), Read Only, No UI, Always present (default=0), BitFlags indicating which MassProperties are Valid/Invalid.</summary>
  kValidMassPropsDesignTrackingProperties = 62, // 0x0000003E
  /// <summary>Flat Pattern Extents Width: Double (VT_R4), Read Only, No UI, Need not be present, Flat Pattern Extents Width.</summary>
  kFlatPatternExtentsWidthDesignTrackingProperties = 63, // 0x0000003F
  /// <summary>Flat Pattern Extents Length: Double (VT_R4), Read Only, No UI, Need not be present, Flat Pattern Extents Length.</summary>
  kFlatPatternExtentsLengthDesignTrackingProperties = 64, // 0x00000040
  /// <summary>Flat Pattern Extents Area: Double (VT_R4), Read Only, No UI, Need not be present, Flat Pattern Extents Area.</summary>
  kFlatPatternExtentsAreaDesignTrackingProperties = 65, // 0x00000041
  /// <summary>Sheet Metal Rule : String (VT_BSTR),Read Only, No UI, Always present (default=empty string), Name of the Sheet Metal Rule used for Sheet Metal.</summary>
  kSheetMetalRuleDesignTrackingProperties = 66, // 0x00000042
  /// <summary>Last Updated With: string (VT_BSTR),Read Only, UI on Detail Page, Always present (default=empty string), Last updated with which Inventor version.</summary>
  kLastUpdatedWithDesignTrackingProperties = 67, // 0x00000043
  /// <summary>Material identifier : String (VT_BSTR),Read Only, No UI, Need not be present, Material Identifier.</summary>
  kMaterialIdentifierDesignTrackingProperties = 71, // 0x00000047
  /// <summary>Appearance : String (VT_BSTR),Read Only, No UI, Need not be present, Appearance.</summary>
  kAppearanceDesignTrackingProperties = 72, // 0x00000048
  /// <summary>Flat Pattern Defer Update: Boolean (VT_BOOL), Editable, No UI, Always present?? (default=FALSE), Whether to suspend flat pattern updates.</summary>
  kFlatPatternDeferUpdateDesignTrackingProperties = 73, // 0x00000049
}
