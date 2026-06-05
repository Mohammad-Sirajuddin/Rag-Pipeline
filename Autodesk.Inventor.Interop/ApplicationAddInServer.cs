// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationAddInServer
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object required to be supported by Server to qualify as an Autodesk Inventor AddIn.</summary>
[Guid("E3571293-DB40-11D2-B783-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ApplicationAddInServer
{
  /// <summary>Invoked by Autodesk Inventor after creating the AddIn. AddIn should initialize within this call.</summary>
  /// <param name="AddInSiteObject">
  ///     <summary>Input argument that specifies the object, which provides access to the Autodesk Inventor Application object.</summary>
  /// </param>
  /// <param name="FirstTime">
  ///     <summary>The FirstTime flag, if True, indicates to the Addin that this is the first time it is being loaded and to take some specific action. It does not take these actions when this flag is False. Typically, when the flag is True, the AddIn proceeds to create all of the objects under the UserInterfaceManager that it needs - Environments, Ribbons and Controls. These objects are persistent, but if this is the first time the Addin is loaded, they need to be created from scratch. When the FirstTime flag is False, meaning the Addin has already been loaded, it only needs to create the objects under the CommandManager - CommandCategories and ControlDefinitions.</summary>
  /// </param>
  /// <returns />
  [DispId(50336257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate([MarshalAs(UnmanagedType.Interface), In] ApplicationAddInSite AddInSiteObject, [In] bool FirstTime);

  /// <summary>Invoked by Autodesk Inventor to shut down the AddIn. AddIn should complete shutdown within this call.</summary>
  /// <returns />
  [DispId(50336258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Deactivate();

  /// <summary>Invoked by Autodesk Inventor in response to user requesting the execution of an AddIn-supplied command. AddIn must perform the command within this call.</summary>
  /// <param name="CommandID">
  ///     <summary>Input Long that specifies the command to execute.</summary>
  /// </param>
  /// <returns />
  [DispId(50336259)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExecuteCommand(int CommandID);

  /// <summary>Gets the IUnknown of the object implemented inside the AddIn that supports AddIn-specific API.</summary>
  [DispId(50336260)]
  object Automation { [DispId(50336260), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
