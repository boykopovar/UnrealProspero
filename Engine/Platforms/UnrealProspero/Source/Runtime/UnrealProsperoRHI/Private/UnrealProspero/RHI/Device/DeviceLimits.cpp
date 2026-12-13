#include "UnrealProspero/RHI/Device/DeviceLimits.h"
#include "RHIDefinitions.h"
#include "RHIGlobals.h"
#include <stdexcept>

namespace UnrealProspero::RHI
{
    void ConfigureDeviceLimits()
    {
        const int32 dispatchLimit = GMaxComputeDispatchDimension;
        if (dispatchLimit <= 0) throw std::runtime_error("RHI compute dispatch limit must be positive");
#if UNREALPROSPERO_TARGET_PS5
        GRHIGlobals.SupportsNative16BitOps = true;
        GRHISupportsRHIThread = true;
#endif
        GRHIVendorId = static_cast<uint32>(EGpuVendorId::Amd);
        GRHIHDRDisplayOutputFormat = PF_A2B10G10R10;
        GRHISupportsAsyncTextureCreation = true;
        GSupportsVolumeTextureRendering = true;
        GMaxTextureDimensions = DeviceLimits::Texture2D;
        GMaxShadowDepthBufferSizeX = DeviceLimits::Texture2D;
        GMaxShadowDepthBufferSizeY = DeviceLimits::Texture2D;
        GMaxVolumeTextureDimensions = DeviceLimits::Texture3D;
        GRHIMaxDispatchThreadGroupsPerDimension = FIntVector(dispatchLimit, dispatchLimit, dispatchLimit);
    }
}
