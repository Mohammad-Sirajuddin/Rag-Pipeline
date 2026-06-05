// Decompiled with JetBrains decompiler
// Type: Inventor.DynamicSimulation
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DynamicSimulation object represents a single dynamic simulation.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("7771DA52-AFDF-4E9A-9055-1CAA9B9CFFE5")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DynamicSimulation
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent SimulationManager object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SimulationManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the current time step of the animation. Valid values are 1 to the LastComputedTimeStep.</summary>
  [DispId(100700417)]
  int CurrentTimeStep { [DispId(100700417), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700417), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the DSJoints object which provides access to all of the joints associated with this simulation.</summary>
  [DispId(100700418)]
  DSJoints DSJoints { [DispId(100700418), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the DSLoads object which provides access to all of the loads associated with this simulation.</summary>
  [DispId(100700419)]
  DSLoads DSLoads { [DispId(100700419), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the DSSettings object which provides access to settings associated with this simulation.</summary>
  [DispId(100700420)]
  DSSettings DSSettings { [DispId(100700420), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Toggles the simulation between simulation and construction modes.</summary>
  [DispId(100700421)]
  bool IsInSimulationMode { [DispId(100700421), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700421), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the number of time steps for the entire simulation.</summary>
  [DispId(100700422)]
  int NumberOfTimeSteps { [DispId(100700422), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700422), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the speed when playing a simulation.&amp;nbsp;A value of 1 indicates that every time step should be shown, a value of 5 indicates that every fifth time step should be shown, etc.</summary>
  [DispId(100700423)]
  int PlaybackSpeed { [DispId(100700423), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700423), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Plays the simulation between the specified time steps. The time steps being played must have already been computed.</summary>
  /// <param name="StartStep">
  ///     <summary>Input Long that specifies the starting time step of the playback.  If not specified then the first time step of the simulation is used.  This value must be less than the end time step or an error will occur.</summary>
  /// </param>
  /// <param name="EndStep">
  ///     <summary>Input Long that specifies the ending time step of the playback.  If not specified then the last computed time step of the simulation is used.  The last computed time step can be found using the LastComputedTimeStep property.  If a value is specified that is greater than the last computed time step and error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(100700424)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PlaySimulation([In] int StartStep = 1, [In] int EndStep = -1);

  /// <summary>Computes the simulation starting at the current time step and ending at the specified time step.</summary>
  /// <param name="EndStep">
  ///     <summary>Input Long that specifies the ending time step of the compute.  If not specified then the last time step of the simulation is used.  If a value greater than the number of time steps in the simulation is specified, an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(100700432)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ComputeSimulation([In] int EndStep = -1);

  /// <summary>Gets and sets the simulation length of the simulation in seconds.</summary>
  [DispId(100700425)]
  double SimulationLength { [DispId(100700425), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700425), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the last computed time step of the simulation.</summary>
  [DispId(100700433)]
  int LastComputedTimeStep { [DispId(100700433), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
