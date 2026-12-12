// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;
using System.Collections.Generic;

public class TheGameEditorTarget : TargetRules
{
	public TheGameEditorTarget( TargetInfo Target) : base(Target)
	{
		Type = TargetType.Editor;
		DefaultBuildSettings = BuildSettingsVersion.V8;  // NOTE: Change this when upgrading UE!
		IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_9;  // NOTE: Change this when upgrading UE!
		ExtraModuleNames.Add("TheGame");
	}
}
