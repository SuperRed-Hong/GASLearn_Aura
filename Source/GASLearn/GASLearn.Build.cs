// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class GASLearn : ModuleRules
{
	public GASLearn(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"GameplayAbilities",
			"GameplayTags",
			"GameplayTasks",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate",
			"EnhancedInput"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"GASLearn",
			"GASLearn/Variant_Platforming",
			"GASLearn/Variant_Platforming/Animation",
			"GASLearn/Variant_Combat",
			"GASLearn/Variant_Combat/AI",
			"GASLearn/Variant_Combat/Animation",
			"GASLearn/Variant_Combat/Gameplay",
			"GASLearn/Variant_Combat/Interfaces",
			"GASLearn/Variant_Combat/UI",
			"GASLearn/Variant_SideScrolling",
			"GASLearn/Variant_SideScrolling/AI",
			"GASLearn/Variant_SideScrolling/Gameplay",
			"GASLearn/Variant_SideScrolling/Interfaces",
			"GASLearn/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
