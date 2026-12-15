#include "UnrealProspero/Cook/SettingsModule.h"
#include "Modules/ModuleManager.h"

using AdkPS5SettingsModule = UnrealProspero::Cook::SettingsModule<EUnrealProsperoTarget::Ps5>;
IMPLEMENT_MODULE(AdkPS5SettingsModule, AdkPS5TargetPlatformSettings)
