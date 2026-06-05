// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationAddInSite
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ApplicationAddInSite object is an object that is only available through the Activate method of the ApplicationAddInServer interface.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("E3571299-DB40-11D2-B783-0060B0F159EF")]
[ComImport]
public interface ApplicationAddInSite
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent ApplicationAddIn object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ApplicationAddIn Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(50336769)]
  Application Application { [DispId(50336769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50336772)]
  InventorServer InventorServer { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50336772), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50336770)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Command CreateCommand([MarshalAs(UnmanagedType.BStr), In] string CommandName, [In] int CommandID, [MarshalAs(UnmanagedType.Struct), In] object InstallInTools);

  [DispId(50336903)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteCommand([In] int CommandID);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50336771)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  AddInLicenseStatusEnum License([MarshalAs(UnmanagedType.BStr), In] string LicenseCode);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50336773)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string LicenseChallenge();

  [DispId(50336774)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  AddInLicenseStatusEnum LicenseResponse([MarshalAs(UnmanagedType.BStr), In] string Response);

  [DispId(50336900)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ButtonDefinitionHandler CreateButtonDefinitionHandler(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [In] CommandTypesEnum Classification,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DescriptionText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ToolTipText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50336901)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EnvironmentBaseHandler CreateEnvironmentBaseHandler(
    [MarshalAs(UnmanagedType.BStr), In] string EnvironmentID,
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.Interface), In] EnvironmentBase CopyFrom);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50336902)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DocumentSubTypeHandler CreateDocumentSubTypeHandler(
    [In] DocumentTypeEnum DocumentType,
    [MarshalAs(UnmanagedType.BStr), In] string SubTypeID,
    [MarshalAs(UnmanagedType.BStr), In] string ApplicationName,
    [MarshalAs(UnmanagedType.Interface), In] EnvironmentBase EnvironmentBase,
    [In] CommandTypesEnum MissingBehavior,
    [ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface), In] stdole.IPictureDisp LargeIcon,
    [ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface), In] stdole.IPictureDisp SmallIcon);
}
