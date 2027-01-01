void RegisterAllStrippedInternalCalls()
{
	//Start Registrations for type : Unity.Burst.LowLevel.BurstCompilerService

		//System.Void Unity.Burst.LowLevel.BurstCompilerService::Log(System.Void*,Unity.Burst.LowLevel.BurstCompilerService/BurstLogType,System.Byte*,System.Byte*,System.Int32)
		void Register_Unity_Burst_LowLevel_BurstCompilerService_Log();
		Register_Unity_Burst_LowLevel_BurstCompilerService_Log();

		//System.Void Unity.Burst.LowLevel.BurstCompilerService::ReloadAssemblySearchPathsForBurstInternal()
		void Register_Unity_Burst_LowLevel_BurstCompilerService_ReloadAssemblySearchPathsForBurstInternal();
		Register_Unity_Burst_LowLevel_BurstCompilerService_ReloadAssemblySearchPathsForBurstInternal();

		//System.Void Unity.Burst.LowLevel.BurstCompilerService::RuntimeLog(System.Void*,Unity.Burst.LowLevel.BurstCompilerService/BurstLogType,System.Byte*,System.Byte*,System.Int32)
		void Register_Unity_Burst_LowLevel_BurstCompilerService_RuntimeLog();
		Register_Unity_Burst_LowLevel_BurstCompilerService_RuntimeLog();

		//System.Void* Unity.Burst.LowLevel.BurstCompilerService::GetOrCreateSharedMemory(System.Int64,System.Int64,System.UInt32,System.UInt32)
		void Register_Unity_Burst_LowLevel_BurstCompilerService_GetOrCreateSharedMemory();
		Register_Unity_Burst_LowLevel_BurstCompilerService_GetOrCreateSharedMemory();

	//End Registrations for type : Unity.Burst.LowLevel.BurstCompilerService

	//Start Registrations for type : Unity.Collections.LowLevel.Unsafe.UnsafeUtility

		//System.Void Unity.Collections.LowLevel.Unsafe.UnsafeUtility::FreeTracked(System.Void*,Unity.Collections.Allocator)
		void Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_FreeTracked();
		Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_FreeTracked();

		//System.Void Unity.Collections.LowLevel.Unsafe.UnsafeUtility::MemCpy(System.Void*,System.Void*,System.Int64)
		void Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_MemCpy();
		Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_MemCpy();

		//System.Void Unity.Collections.LowLevel.Unsafe.UnsafeUtility::MemSet(System.Void*,System.Byte,System.Int64)
		void Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_MemSet();
		Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_MemSet();

		//System.Void* Unity.Collections.LowLevel.Unsafe.UnsafeUtility::MallocTracked(System.Int64,System.Int32,Unity.Collections.Allocator,System.Int32,System.IntPtr)
		void Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_MallocTracked();
		Register_Unity_Collections_LowLevel_Unsafe_UnsafeUtility_MallocTracked();

	//End Registrations for type : Unity.Collections.LowLevel.Unsafe.UnsafeUtility

	//Start Registrations for type : Unity.Jobs.JobHandle

		//System.Void Unity.Jobs.JobHandle::ScheduleBatchedJobs()
		void Register_Unity_Jobs_JobHandle_ScheduleBatchedJobs();
		Register_Unity_Jobs_JobHandle_ScheduleBatchedJobs();

	//End Registrations for type : Unity.Jobs.JobHandle

	//Start Registrations for type : Unity.Jobs.LowLevel.Unsafe.JobsUtility

		//System.IntPtr Unity.Jobs.LowLevel.Unsafe.JobsUtility::CreateJobReflectionData(System.Type,System.Type,System.Object,System.Object,System.Object)
		void Register_Unity_Jobs_LowLevel_Unsafe_JobsUtility_CreateJobReflectionData();
		Register_Unity_Jobs_LowLevel_Unsafe_JobsUtility_CreateJobReflectionData();

	//End Registrations for type : Unity.Jobs.LowLevel.Unsafe.JobsUtility

	//Start Registrations for type : Unity.Loading.LowLevel.LoadingResponseQueue

		//System.Int32 Unity.Loading.LowLevel.LoadingResponseQueue::ResponseQueue_ConsumeResults_Injected(Unity.Loading.LowLevel.LoadingResponseQueue&,Unity.Loading.LowLevel.AsyncResult*,System.Int32)
		void Register_Unity_Loading_LowLevel_LoadingResponseQueue_ResponseQueue_ConsumeResults_Injected();
		Register_Unity_Loading_LowLevel_LoadingResponseQueue_ResponseQueue_ConsumeResults_Injected();

		//System.Void Unity.Loading.LowLevel.LoadingResponseQueue::ResponseQueue_Create_Injected(Unity.Loading.LowLevel.LoadingResponseQueue&)
		void Register_Unity_Loading_LowLevel_LoadingResponseQueue_ResponseQueue_Create_Injected();
		Register_Unity_Loading_LowLevel_LoadingResponseQueue_ResponseQueue_Create_Injected();

		//System.Void Unity.Loading.LowLevel.LoadingResponseQueue::ResponseQueue_Release_Injected(Unity.Loading.LowLevel.LoadingResponseQueue&)
		void Register_Unity_Loading_LowLevel_LoadingResponseQueue_ResponseQueue_Release_Injected();
		Register_Unity_Loading_LowLevel_LoadingResponseQueue_ResponseQueue_Release_Injected();

	//End Registrations for type : Unity.Loading.LowLevel.LoadingResponseQueue

	//Start Registrations for type : Unity.Loading.LowLevel.NativeLoadingSystem

		//System.Void Unity.Loading.LowLevel.NativeLoadingSystem::ReleaseAsync_Injected(Unity.Loading.LowLevel.ResourceHandle*,System.Int32,Unity.Loading.LowLevel.LoadingResponseQueue&)
		void Register_Unity_Loading_LowLevel_NativeLoadingSystem_ReleaseAsync_Injected();
		Register_Unity_Loading_LowLevel_NativeLoadingSystem_ReleaseAsync_Injected();

		//System.Void Unity.Loading.LowLevel.NativeLoadingSystem::WaitForReleaseCompletion(Unity.Loading.LowLevel.ResourceHandle*,System.Int32)
		void Register_Unity_Loading_LowLevel_NativeLoadingSystem_WaitForReleaseCompletion();
		Register_Unity_Loading_LowLevel_NativeLoadingSystem_WaitForReleaseCompletion();

	//End Registrations for type : Unity.Loading.LowLevel.NativeLoadingSystem

	//Start Registrations for type : Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility

		//System.IntPtr Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateMarker_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,System.UInt16,Unity.Profiling.LowLevel.MarkerFlags,System.Int32)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateMarker_Injected();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateMarker_Injected();

		//System.IntPtr Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateMarker__Unmanaged(System.Byte*,System.Int32,System.UInt16,Unity.Profiling.LowLevel.MarkerFlags,System.Int32)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateMarker__Unmanaged();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateMarker__Unmanaged();

		//System.IntPtr Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::GetOrCreateMemLabel__Unmanaged(System.Byte*,System.Int32,System.Byte*,System.Int32)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_GetOrCreateMemLabel__Unmanaged();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_GetOrCreateMemLabel__Unmanaged();

		//System.UInt16 Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCategory__Unmanaged(System.Byte*,System.Int32,Unity.Profiling.ProfilerCategoryColor)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateCategory__Unmanaged();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateCategory__Unmanaged();

		//System.Void Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::BeginSample(System.IntPtr)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_BeginSample();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_BeginSample();

		//System.Void Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::EndSample(System.IntPtr)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_EndSample();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_EndSample();

		//System.Void Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::SetMarkerMetadata__Unmanaged(System.IntPtr,System.Int32,System.Byte*,System.Int32,System.Byte,System.Byte)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_SetMarkerMetadata__Unmanaged();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_SetMarkerMetadata__Unmanaged();

		//System.Void* Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCounterValue__Unmanaged(System.IntPtr&,System.Byte*,System.Int32,System.UInt16,Unity.Profiling.LowLevel.MarkerFlags,System.Byte,System.Byte,System.Int32,Unity.Profiling.ProfilerCounterOptions)
		void Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateCounterValue__Unmanaged();
		Register_Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility_CreateCounterValue__Unmanaged();

	//End Registrations for type : Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility

	//Start Registrations for type : UnityEngine.AnimationCurve

		//System.Boolean UnityEngine.AnimationCurve::Internal_Equals_Injected(System.IntPtr,System.IntPtr)
		void Register_UnityEngine_AnimationCurve_Internal_Equals_Injected();
		Register_UnityEngine_AnimationCurve_Internal_Equals_Injected();

		//System.Int32 UnityEngine.AnimationCurve::GetHashCode_Injected(System.IntPtr)
		void Register_UnityEngine_AnimationCurve_GetHashCode_Injected();
		Register_UnityEngine_AnimationCurve_GetHashCode_Injected();

		//System.IntPtr UnityEngine.AnimationCurve::Internal_Create_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_AnimationCurve_Internal_Create_Injected();
		Register_UnityEngine_AnimationCurve_Internal_Create_Injected();

		//System.Void UnityEngine.AnimationCurve::Internal_Destroy(System.IntPtr)
		void Register_UnityEngine_AnimationCurve_Internal_Destroy();
		Register_UnityEngine_AnimationCurve_Internal_Destroy();

	//End Registrations for type : UnityEngine.AnimationCurve

	//Start Registrations for type : UnityEngine.Application

		//System.Void UnityEngine.Application::get_persistentDataPath_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Application_get_persistentDataPath_Injected();
		Register_UnityEngine_Application_get_persistentDataPath_Injected();

		//System.Void UnityEngine.Application::set_targetFrameRate(System.Int32)
		void Register_UnityEngine_Application_set_targetFrameRate();
		Register_UnityEngine_Application_set_targetFrameRate();

		//UnityEngine.RuntimePlatform UnityEngine.Application::get_platform()
		void Register_UnityEngine_Application_get_platform();
		Register_UnityEngine_Application_get_platform();

	//End Registrations for type : UnityEngine.Application

	//Start Registrations for type : UnityEngine.Awaitable

		//System.Int32 UnityEngine.Awaitable::IsNativeAwaitableCompleted(System.IntPtr)
		void Register_UnityEngine_Awaitable_IsNativeAwaitableCompleted();
		Register_UnityEngine_Awaitable_IsNativeAwaitableCompleted();

		//System.Void UnityEngine.Awaitable::ReleaseNativeAwaitable(System.IntPtr)
		void Register_UnityEngine_Awaitable_ReleaseNativeAwaitable();
		Register_UnityEngine_Awaitable_ReleaseNativeAwaitable();

	//End Registrations for type : UnityEngine.Awaitable

	//Start Registrations for type : UnityEngine.Bindings.BindingsAllocator

		//System.Void UnityEngine.Bindings.BindingsAllocator::Free(System.Void*)
		void Register_UnityEngine_Bindings_BindingsAllocator_Free();
		Register_UnityEngine_Bindings_BindingsAllocator_Free();

		//System.Void UnityEngine.Bindings.BindingsAllocator::FreeNativeOwnedMemory(System.Void*)
		void Register_UnityEngine_Bindings_BindingsAllocator_FreeNativeOwnedMemory();
		Register_UnityEngine_Bindings_BindingsAllocator_FreeNativeOwnedMemory();

	//End Registrations for type : UnityEngine.Bindings.BindingsAllocator

	//Start Registrations for type : UnityEngine.Camera

		//System.Int32 UnityEngine.Camera::GetAllCamerasCount()
		void Register_UnityEngine_Camera_GetAllCamerasCount();
		Register_UnityEngine_Camera_GetAllCamerasCount();

		//System.Int32 UnityEngine.Camera::GetAllCamerasImpl_Injected(UnityEngine.Camera[])
		void Register_UnityEngine_Camera_GetAllCamerasImpl_Injected();
		Register_UnityEngine_Camera_GetAllCamerasImpl_Injected();

		//System.Int32 UnityEngine.Camera::get_cullingMask_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_cullingMask_Injected();
		Register_UnityEngine_Camera_get_cullingMask_Injected();

		//System.Int32 UnityEngine.Camera::get_eventMask_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_eventMask_Injected();
		Register_UnityEngine_Camera_get_eventMask_Injected();

		//System.Int32 UnityEngine.Camera::get_targetDisplay_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_targetDisplay_Injected();
		Register_UnityEngine_Camera_get_targetDisplay_Injected();

		//System.IntPtr UnityEngine.Camera::get_targetTexture_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_targetTexture_Injected();
		Register_UnityEngine_Camera_get_targetTexture_Injected();

		//System.Single UnityEngine.Camera::get_aspect_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_aspect_Injected();
		Register_UnityEngine_Camera_get_aspect_Injected();

		//System.Single UnityEngine.Camera::get_farClipPlane_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_farClipPlane_Injected();
		Register_UnityEngine_Camera_get_farClipPlane_Injected();

		//System.Single UnityEngine.Camera::get_nearClipPlane_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_nearClipPlane_Injected();
		Register_UnityEngine_Camera_get_nearClipPlane_Injected();

		//System.Single UnityEngine.Camera::get_orthographicSize_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_orthographicSize_Injected();
		Register_UnityEngine_Camera_get_orthographicSize_Injected();

		//System.Void UnityEngine.Camera::ScreenPointToRay_Injected(System.IntPtr,UnityEngine.Vector2&,UnityEngine.Camera/MonoOrStereoscopicEye,UnityEngine.Ray&)
		void Register_UnityEngine_Camera_ScreenPointToRay_Injected();
		Register_UnityEngine_Camera_ScreenPointToRay_Injected();

		//System.Void UnityEngine.Camera::get_pixelRect_Injected(System.IntPtr,UnityEngine.Rect&)
		void Register_UnityEngine_Camera_get_pixelRect_Injected();
		Register_UnityEngine_Camera_get_pixelRect_Injected();

		//System.Void UnityEngine.Camera::set_allowHDR_Injected(System.IntPtr,System.Boolean)
		void Register_UnityEngine_Camera_set_allowHDR_Injected();
		Register_UnityEngine_Camera_set_allowHDR_Injected();

		//System.Void UnityEngine.Camera::set_aspect_Injected(System.IntPtr,System.Single)
		void Register_UnityEngine_Camera_set_aspect_Injected();
		Register_UnityEngine_Camera_set_aspect_Injected();

		//System.Void UnityEngine.Camera::set_backgroundColor_Injected(System.IntPtr,UnityEngine.Color&)
		void Register_UnityEngine_Camera_set_backgroundColor_Injected();
		Register_UnityEngine_Camera_set_backgroundColor_Injected();

		//System.Void UnityEngine.Camera::set_clearFlags_Injected(System.IntPtr,UnityEngine.CameraClearFlags)
		void Register_UnityEngine_Camera_set_clearFlags_Injected();
		Register_UnityEngine_Camera_set_clearFlags_Injected();

		//System.Void UnityEngine.Camera::set_cullingMask_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_Camera_set_cullingMask_Injected();
		Register_UnityEngine_Camera_set_cullingMask_Injected();

		//System.Void UnityEngine.Camera::set_depth_Injected(System.IntPtr,System.Single)
		void Register_UnityEngine_Camera_set_depth_Injected();
		Register_UnityEngine_Camera_set_depth_Injected();

		//System.Void UnityEngine.Camera::set_farClipPlane_Injected(System.IntPtr,System.Single)
		void Register_UnityEngine_Camera_set_farClipPlane_Injected();
		Register_UnityEngine_Camera_set_farClipPlane_Injected();

		//System.Void UnityEngine.Camera::set_nearClipPlane_Injected(System.IntPtr,System.Single)
		void Register_UnityEngine_Camera_set_nearClipPlane_Injected();
		Register_UnityEngine_Camera_set_nearClipPlane_Injected();

		//System.Void UnityEngine.Camera::set_orthographicSize_Injected(System.IntPtr,System.Single)
		void Register_UnityEngine_Camera_set_orthographicSize_Injected();
		Register_UnityEngine_Camera_set_orthographicSize_Injected();

		//System.Void UnityEngine.Camera::set_orthographic_Injected(System.IntPtr,System.Boolean)
		void Register_UnityEngine_Camera_set_orthographic_Injected();
		Register_UnityEngine_Camera_set_orthographic_Injected();

		//System.Void UnityEngine.Camera::set_targetTexture_Injected(System.IntPtr,System.IntPtr)
		void Register_UnityEngine_Camera_set_targetTexture_Injected();
		Register_UnityEngine_Camera_set_targetTexture_Injected();

		//System.Void UnityEngine.Camera::set_useOcclusionCulling_Injected(System.IntPtr,System.Boolean)
		void Register_UnityEngine_Camera_set_useOcclusionCulling_Injected();
		Register_UnityEngine_Camera_set_useOcclusionCulling_Injected();

		//UnityEngine.CameraClearFlags UnityEngine.Camera::get_clearFlags_Injected(System.IntPtr)
		void Register_UnityEngine_Camera_get_clearFlags_Injected();
		Register_UnityEngine_Camera_get_clearFlags_Injected();

	//End Registrations for type : UnityEngine.Camera

	//Start Registrations for type : UnityEngine.CameraRaycastHelper

		//System.IntPtr UnityEngine.CameraRaycastHelper::RaycastTry2D_Injected(System.IntPtr,UnityEngine.Ray&,System.Single,System.Int32)
		void Register_UnityEngine_CameraRaycastHelper_RaycastTry2D_Injected();
		Register_UnityEngine_CameraRaycastHelper_RaycastTry2D_Injected();

		//System.IntPtr UnityEngine.CameraRaycastHelper::RaycastTry_Injected(System.IntPtr,UnityEngine.Ray&,System.Single,System.Int32)
		void Register_UnityEngine_CameraRaycastHelper_RaycastTry_Injected();
		Register_UnityEngine_CameraRaycastHelper_RaycastTry_Injected();

	//End Registrations for type : UnityEngine.CameraRaycastHelper

	//Start Registrations for type : UnityEngine.Component

		//System.IntPtr UnityEngine.Component::get_transform_Injected(System.IntPtr)
		void Register_UnityEngine_Component_get_transform_Injected();
		Register_UnityEngine_Component_get_transform_Injected();

	//End Registrations for type : UnityEngine.Component

	//Start Registrations for type : UnityEngine.ComputeShader

		//System.Int32 UnityEngine.ComputeShader::FindKernel_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_ComputeShader_FindKernel_Injected();
		Register_UnityEngine_ComputeShader_FindKernel_Injected();

	//End Registrations for type : UnityEngine.ComputeShader

	//Start Registrations for type : UnityEngine.Coroutine

		//System.Void UnityEngine.Coroutine::ReleaseCoroutine(System.IntPtr)
		void Register_UnityEngine_Coroutine_ReleaseCoroutine();
		Register_UnityEngine_Coroutine_ReleaseCoroutine();

	//End Registrations for type : UnityEngine.Coroutine

	//Start Registrations for type : UnityEngine.Cubemap

		//System.Boolean UnityEngine.Cubemap::Internal_CreateImpl(UnityEngine.Cubemap,System.Int32,System.Int32,UnityEngine.Experimental.Rendering.GraphicsFormat,UnityEngine.TextureColorSpace,UnityEngine.Experimental.Rendering.TextureCreationFlags,System.IntPtr)
		void Register_UnityEngine_Cubemap_Internal_CreateImpl();
		Register_UnityEngine_Cubemap_Internal_CreateImpl();

	//End Registrations for type : UnityEngine.Cubemap

	//Start Registrations for type : UnityEngine.CubemapArray

		//System.Boolean UnityEngine.CubemapArray::Internal_CreateImpl(UnityEngine.CubemapArray,System.Int32,System.Int32,System.Int32,UnityEngine.Experimental.Rendering.GraphicsFormat,UnityEngine.TextureColorSpace,UnityEngine.Experimental.Rendering.TextureCreationFlags)
		void Register_UnityEngine_CubemapArray_Internal_CreateImpl();
		Register_UnityEngine_CubemapArray_Internal_CreateImpl();

	//End Registrations for type : UnityEngine.CubemapArray

	//Start Registrations for type : UnityEngine.Debug

		//System.Int32 UnityEngine.Debug::ExtractStackTraceNoAlloc_Injected(System.Byte*,System.Int32,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Debug_ExtractStackTraceNoAlloc_Injected();
		Register_UnityEngine_Debug_ExtractStackTraceNoAlloc_Injected();

	//End Registrations for type : UnityEngine.Debug

	//Start Registrations for type : UnityEngine.DebugLogHandler

		//System.Void UnityEngine.DebugLogHandler::Internal_LogException_Injected(System.Exception,System.IntPtr)
		void Register_UnityEngine_DebugLogHandler_Internal_LogException_Injected();
		Register_UnityEngine_DebugLogHandler_Internal_LogException_Injected();

		//System.Void UnityEngine.DebugLogHandler::Internal_Log_Injected(UnityEngine.LogType,UnityEngine.LogOption,UnityEngine.Bindings.ManagedSpanWrapper&,System.IntPtr)
		void Register_UnityEngine_DebugLogHandler_Internal_Log_Injected();
		Register_UnityEngine_DebugLogHandler_Internal_Log_Injected();

	//End Registrations for type : UnityEngine.DebugLogHandler

	//Start Registrations for type : UnityEngine.DictionarySerialization

		//System.Void UnityEngine.DictionarySerialization::Internal_FormatDictionaryFieldUniqueIdentifierForActiveContext_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_DictionarySerialization_Internal_FormatDictionaryFieldUniqueIdentifierForActiveContext_Injected();
		Register_UnityEngine_DictionarySerialization_Internal_FormatDictionaryFieldUniqueIdentifierForActiveContext_Injected();

	//End Registrations for type : UnityEngine.DictionarySerialization

	//Start Registrations for type : UnityEngine.Display

		//System.Int32 UnityEngine.Display::RelativeMouseAtImpl(System.Int32,System.Int32,System.Int32&,System.Int32&)
		void Register_UnityEngine_Display_RelativeMouseAtImpl();
		Register_UnityEngine_Display_RelativeMouseAtImpl();

		//System.Void UnityEngine.Display::GetSystemExtImpl(System.IntPtr,System.Int32&,System.Int32&)
		void Register_UnityEngine_Display_GetSystemExtImpl();
		Register_UnityEngine_Display_GetSystemExtImpl();

	//End Registrations for type : UnityEngine.Display

	//Start Registrations for type : UnityEngine.Experimental.Rendering.BuiltinRuntimeReflectionSystem

		//System.Boolean UnityEngine.Experimental.Rendering.BuiltinRuntimeReflectionSystem::BuiltinUpdate()
		void Register_UnityEngine_Experimental_Rendering_BuiltinRuntimeReflectionSystem_BuiltinUpdate();
		Register_UnityEngine_Experimental_Rendering_BuiltinRuntimeReflectionSystem_BuiltinUpdate();

	//End Registrations for type : UnityEngine.Experimental.Rendering.BuiltinRuntimeReflectionSystem

	//Start Registrations for type : UnityEngine.Experimental.Rendering.GraphicsFormatUtility

		//System.Boolean UnityEngine.Experimental.Rendering.GraphicsFormatUtility::CanDecompressFormat(UnityEngine.Experimental.Rendering.GraphicsFormat,System.Boolean)
		void Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_CanDecompressFormat();
		Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_CanDecompressFormat();

		//System.Boolean UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsCompressedFormat_Native_TextureFormat(UnityEngine.TextureFormat)
		void Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_IsCompressedFormat_Native_TextureFormat();
		Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_IsCompressedFormat_Native_TextureFormat();

		//System.Boolean UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsPVRTCFormat(UnityEngine.Experimental.Rendering.GraphicsFormat)
		void Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_IsPVRTCFormat();
		Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_IsPVRTCFormat();

		//System.Boolean UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsSRGBFormat(UnityEngine.Experimental.Rendering.GraphicsFormat)
		void Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_IsSRGBFormat();
		Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_IsSRGBFormat();

		//UnityEngine.Experimental.Rendering.GraphicsFormat UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetDepthStencilFormatFromBitsLegacy_Native(System.Int32)
		void Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_GetDepthStencilFormatFromBitsLegacy_Native();
		Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_GetDepthStencilFormatFromBitsLegacy_Native();

		//UnityEngine.Experimental.Rendering.GraphicsFormat UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetGraphicsFormat_Native_RenderTextureFormat(UnityEngine.RenderTextureFormat,System.Boolean)
		void Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_GetGraphicsFormat_Native_RenderTextureFormat();
		Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_GetGraphicsFormat_Native_RenderTextureFormat();

		//UnityEngine.Experimental.Rendering.GraphicsFormat UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetGraphicsFormat_Native_TextureFormat(UnityEngine.TextureFormat,System.Boolean)
		void Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_GetGraphicsFormat_Native_TextureFormat();
		Register_UnityEngine_Experimental_Rendering_GraphicsFormatUtility_GetGraphicsFormat_Native_TextureFormat();

	//End Registrations for type : UnityEngine.Experimental.Rendering.GraphicsFormatUtility

	//Start Registrations for type : UnityEngine.Experimental.Rendering.ScriptableRuntimeReflectionSystemSettings

		//System.Void UnityEngine.Experimental.Rendering.ScriptableRuntimeReflectionSystemSettings::ScriptingDirtyReflectionSystemInstance()
		void Register_UnityEngine_Experimental_Rendering_ScriptableRuntimeReflectionSystemSettings_ScriptingDirtyReflectionSystemInstance();
		Register_UnityEngine_Experimental_Rendering_ScriptableRuntimeReflectionSystemSettings_ScriptingDirtyReflectionSystemInstance();

	//End Registrations for type : UnityEngine.Experimental.Rendering.ScriptableRuntimeReflectionSystemSettings

	//Start Registrations for type : UnityEngine.Font

		//System.Boolean UnityEngine.Font::GetCharacterInfo_Injected(System.IntPtr,System.Char,UnityEngine.CharacterInfo&,System.Int32,UnityEngine.FontStyle)
		void Register_UnityEngine_Font_GetCharacterInfo_Injected();
		Register_UnityEngine_Font_GetCharacterInfo_Injected();

		//System.IntPtr UnityEngine.Font::get_material_Injected(System.IntPtr)
		void Register_UnityEngine_Font_get_material_Injected();
		Register_UnityEngine_Font_get_material_Injected();

		//System.Void UnityEngine.Font::Internal_CreateDynamicFont(UnityEngine.Font,System.String[],System.Int32)
		void Register_UnityEngine_Font_Internal_CreateDynamicFont();
		Register_UnityEngine_Font_Internal_CreateDynamicFont();

		//System.Void UnityEngine.Font::Internal_CreateFont_Injected(UnityEngine.Font,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Font_Internal_CreateFont_Injected();
		Register_UnityEngine_Font_Internal_CreateFont_Injected();

		//System.Void UnityEngine.Font::RequestCharactersInTexture_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&,System.Int32,UnityEngine.FontStyle)
		void Register_UnityEngine_Font_RequestCharactersInTexture_Injected();
		Register_UnityEngine_Font_RequestCharactersInTexture_Injected();

	//End Registrations for type : UnityEngine.Font

	//Start Registrations for type : UnityEngine.GameObject

		//System.IntPtr UnityEngine.GameObject::Internal_AddComponentWithType_Injected(System.IntPtr,System.Type)
		void Register_UnityEngine_GameObject_Internal_AddComponentWithType_Injected();
		Register_UnityEngine_GameObject_Internal_AddComponentWithType_Injected();

		//System.IntPtr UnityEngine.GameObject::get_transform_Injected(System.IntPtr)
		void Register_UnityEngine_GameObject_get_transform_Injected();
		Register_UnityEngine_GameObject_get_transform_Injected();

		//System.Void UnityEngine.GameObject::Internal_CreateGameObject_Injected(UnityEngine.GameObject,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_GameObject_Internal_CreateGameObject_Injected();
		Register_UnityEngine_GameObject_Internal_CreateGameObject_Injected();

		//System.Void UnityEngine.GameObject::SendMessage_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&,System.Object,UnityEngine.SendMessageOptions)
		void Register_UnityEngine_GameObject_SendMessage_Injected();
		Register_UnityEngine_GameObject_SendMessage_Injected();

		//System.Void UnityEngine.GameObject::set_layer_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_GameObject_set_layer_Injected();
		Register_UnityEngine_GameObject_set_layer_Injected();

	//End Registrations for type : UnityEngine.GameObject

	//Start Registrations for type : UnityEngine.Gradient

		//System.Boolean UnityEngine.Gradient::Internal_Equals_Injected(System.IntPtr,System.IntPtr)
		void Register_UnityEngine_Gradient_Internal_Equals_Injected();
		Register_UnityEngine_Gradient_Internal_Equals_Injected();

		//System.IntPtr UnityEngine.Gradient::Init()
		void Register_UnityEngine_Gradient_Init();
		Register_UnityEngine_Gradient_Init();

		//System.Void UnityEngine.Gradient::Cleanup_Injected(System.IntPtr)
		void Register_UnityEngine_Gradient_Cleanup_Injected();
		Register_UnityEngine_Gradient_Cleanup_Injected();

	//End Registrations for type : UnityEngine.Gradient

	//Start Registrations for type : UnityEngine.Graphics

		//System.Int32 UnityEngine.Graphics::Internal_GetMaxDrawMeshInstanceCount()
		void Register_UnityEngine_Graphics_Internal_GetMaxDrawMeshInstanceCount();
		Register_UnityEngine_Graphics_Internal_GetMaxDrawMeshInstanceCount();

		//System.Void UnityEngine.Graphics::Blit2_Injected(System.IntPtr,System.IntPtr)
		void Register_UnityEngine_Graphics_Blit2_Injected();
		Register_UnityEngine_Graphics_Blit2_Injected();

	//End Registrations for type : UnityEngine.Graphics

	//Start Registrations for type : UnityEngine.GUID

		//System.Void UnityEngine.GUID::GUIDToHexInternal_Injected(UnityEngine.GUID&,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_GUID_GUIDToHexInternal_Injected();
		Register_UnityEngine_GUID_GUIDToHexInternal_Injected();

	//End Registrations for type : UnityEngine.GUID

	//Start Registrations for type : UnityEngine.Handheld

		//System.Void UnityEngine.Handheld::Vibrate()
		void Register_UnityEngine_Handheld_Vibrate();
		Register_UnityEngine_Handheld_Vibrate();

	//End Registrations for type : UnityEngine.Handheld

	//Start Registrations for type : UnityEngine.Hash128

		//System.Void UnityEngine.Hash128::Hash128ToStringImpl_Injected(UnityEngine.Hash128&,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Hash128_Hash128ToStringImpl_Injected();
		Register_UnityEngine_Hash128_Hash128ToStringImpl_Injected();

	//End Registrations for type : UnityEngine.Hash128

	//Start Registrations for type : UnityEngine.Input

		//System.Boolean UnityEngine.Input::GetKeyDownInt(UnityEngine.KeyCode)
		void Register_UnityEngine_Input_GetKeyDownInt();
		Register_UnityEngine_Input_GetKeyDownInt();

		//System.Boolean UnityEngine.Input::GetKeyUpInt(UnityEngine.KeyCode)
		void Register_UnityEngine_Input_GetKeyUpInt();
		Register_UnityEngine_Input_GetKeyUpInt();

		//System.Boolean UnityEngine.Input::GetMouseButtonDown(System.Int32)
		void Register_UnityEngine_Input_GetMouseButtonDown();
		Register_UnityEngine_Input_GetMouseButtonDown();

		//System.Boolean UnityEngine.Input::GetMouseButtonUp(System.Int32)
		void Register_UnityEngine_Input_GetMouseButtonUp();
		Register_UnityEngine_Input_GetMouseButtonUp();

		//System.Boolean UnityEngine.Input::GetMousePresentInternal()
		void Register_UnityEngine_Input_GetMousePresentInternal();
		Register_UnityEngine_Input_GetMousePresentInternal();

		//System.Boolean UnityEngine.Input::GetTouchSupportedInternal()
		void Register_UnityEngine_Input_GetTouchSupportedInternal();
		Register_UnityEngine_Input_GetTouchSupportedInternal();

		//System.Int32 UnityEngine.Input::get_touchCount()
		void Register_UnityEngine_Input_get_touchCount();
		Register_UnityEngine_Input_get_touchCount();

		//System.Void UnityEngine.Input::GetTouch_Injected(System.Int32,UnityEngine.Touch&)
		void Register_UnityEngine_Input_GetTouch_Injected();
		Register_UnityEngine_Input_GetTouch_Injected();

		//System.Void UnityEngine.Input::get_mousePosition_Injected(UnityEngine.Vector3&)
		void Register_UnityEngine_Input_get_mousePosition_Injected();
		Register_UnityEngine_Input_get_mousePosition_Injected();

		//System.Void UnityEngine.Input::get_mouseScrollDelta_Injected(UnityEngine.Vector2&)
		void Register_UnityEngine_Input_get_mouseScrollDelta_Injected();
		Register_UnityEngine_Input_get_mouseScrollDelta_Injected();

		//System.Void UnityEngine.Input::set_multiTouchEnabled(System.Boolean)
		void Register_UnityEngine_Input_set_multiTouchEnabled();
		Register_UnityEngine_Input_set_multiTouchEnabled();

		//System.Void UnityEngine.Input::set_simulateMouseWithTouches(System.Boolean)
		void Register_UnityEngine_Input_set_simulateMouseWithTouches();
		Register_UnityEngine_Input_set_simulateMouseWithTouches();

	//End Registrations for type : UnityEngine.Input

	//Start Registrations for type : UnityEngine.Light

		//System.Boolean UnityEngine.Light::get_useColorTemperature_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_useColorTemperature_Injected();
		Register_UnityEngine_Light_get_useColorTemperature_Injected();

		//System.IntPtr UnityEngine.Light::get_cookie_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_cookie_Injected();
		Register_UnityEngine_Light_get_cookie_Injected();

		//System.Single UnityEngine.Light::get_bounceIntensity_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_bounceIntensity_Injected();
		Register_UnityEngine_Light_get_bounceIntensity_Injected();

		//System.Single UnityEngine.Light::get_colorTemperature_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_colorTemperature_Injected();
		Register_UnityEngine_Light_get_colorTemperature_Injected();

		//System.Single UnityEngine.Light::get_dilatedRange_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_dilatedRange_Injected();
		Register_UnityEngine_Light_get_dilatedRange_Injected();

		//System.Single UnityEngine.Light::get_intensity_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_intensity_Injected();
		Register_UnityEngine_Light_get_intensity_Injected();

		//System.Single UnityEngine.Light::get_range_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_range_Injected();
		Register_UnityEngine_Light_get_range_Injected();

		//System.Single UnityEngine.Light::get_spotAngle_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_spotAngle_Injected();
		Register_UnityEngine_Light_get_spotAngle_Injected();

		//System.Void UnityEngine.Light::get_bakingOutput_Injected(System.IntPtr,UnityEngine.LightBakingOutput&)
		void Register_UnityEngine_Light_get_bakingOutput_Injected();
		Register_UnityEngine_Light_get_bakingOutput_Injected();

		//System.Void UnityEngine.Light::get_color_Injected(System.IntPtr,UnityEngine.Color&)
		void Register_UnityEngine_Light_get_color_Injected();
		Register_UnityEngine_Light_get_color_Injected();

		//System.Void UnityEngine.Light::get_cookieSize2D_Injected(System.IntPtr,UnityEngine.Vector2&)
		void Register_UnityEngine_Light_get_cookieSize2D_Injected();
		Register_UnityEngine_Light_get_cookieSize2D_Injected();

		//UnityEngine.LightShadows UnityEngine.Light::get_shadows_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_shadows_Injected();
		Register_UnityEngine_Light_get_shadows_Injected();

		//UnityEngine.LightType UnityEngine.Light::get_type_Injected(System.IntPtr)
		void Register_UnityEngine_Light_get_type_Injected();
		Register_UnityEngine_Light_get_type_Injected();

	//End Registrations for type : UnityEngine.Light

	//Start Registrations for type : UnityEngine.ManagedVFSNative

		//System.Void UnityEngine.ManagedVFSNative::CompleteReadAsync_Injected(UnityEngine.ManagedReadAsyncCommand&,System.Int64,System.Boolean)
		void Register_UnityEngine_ManagedVFSNative_CompleteReadAsync_Injected();
		Register_UnityEngine_ManagedVFSNative_CompleteReadAsync_Injected();

	//End Registrations for type : UnityEngine.ManagedVFSNative

	//Start Registrations for type : UnityEngine.Material

		//System.Boolean UnityEngine.Material::HasProperty_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_Material_HasProperty_Injected();
		Register_UnityEngine_Material_HasProperty_Injected();

		//System.Int32 UnityEngine.Material::GetFirstPropertyNameIdByAttribute_Injected(System.IntPtr,UnityEngine.Rendering.ShaderPropertyFlags)
		void Register_UnityEngine_Material_GetFirstPropertyNameIdByAttribute_Injected();
		Register_UnityEngine_Material_GetFirstPropertyNameIdByAttribute_Injected();

		//System.IntPtr UnityEngine.Material::GetTextureImpl_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_Material_GetTextureImpl_Injected();
		Register_UnityEngine_Material_GetTextureImpl_Injected();

		//System.Void UnityEngine.Material::CreateWithMaterial_Injected(UnityEngine.Material,System.IntPtr)
		void Register_UnityEngine_Material_CreateWithMaterial_Injected();
		Register_UnityEngine_Material_CreateWithMaterial_Injected();

		//System.Void UnityEngine.Material::CreateWithShader_Injected(UnityEngine.Material,System.IntPtr)
		void Register_UnityEngine_Material_CreateWithShader_Injected();
		Register_UnityEngine_Material_CreateWithShader_Injected();

		//System.Void UnityEngine.Material::SetTextureImpl_Injected(System.IntPtr,System.Int32,System.IntPtr)
		void Register_UnityEngine_Material_SetTextureImpl_Injected();
		Register_UnityEngine_Material_SetTextureImpl_Injected();

	//End Registrations for type : UnityEngine.Material

	//Start Registrations for type : UnityEngine.Mathf

		//System.Single UnityEngine.Mathf::GammaToLinearSpace(System.Single)
		void Register_UnityEngine_Mathf_GammaToLinearSpace();
		Register_UnityEngine_Mathf_GammaToLinearSpace();

		//System.Void UnityEngine.Mathf::CorrelatedColorTemperatureToRGB_Injected(System.Single,UnityEngine.Color&)
		void Register_UnityEngine_Mathf_CorrelatedColorTemperatureToRGB_Injected();
		Register_UnityEngine_Mathf_CorrelatedColorTemperatureToRGB_Injected();

	//End Registrations for type : UnityEngine.Mathf

	//Start Registrations for type : UnityEngine.Mesh

		//System.Boolean UnityEngine.Mesh::get_canAccess_Injected(System.IntPtr)
		void Register_UnityEngine_Mesh_get_canAccess_Injected();
		Register_UnityEngine_Mesh_get_canAccess_Injected();

		//System.Int32 UnityEngine.Mesh::get_subMeshCount_Injected(System.IntPtr)
		void Register_UnityEngine_Mesh_get_subMeshCount_Injected();
		Register_UnityEngine_Mesh_get_subMeshCount_Injected();

		//System.Void UnityEngine.Mesh::ClearImpl_Injected(System.IntPtr,System.Boolean)
		void Register_UnityEngine_Mesh_ClearImpl_Injected();
		Register_UnityEngine_Mesh_ClearImpl_Injected();

		//System.Void UnityEngine.Mesh::Internal_Create(UnityEngine.Mesh)
		void Register_UnityEngine_Mesh_Internal_Create();
		Register_UnityEngine_Mesh_Internal_Create();

		//System.Void UnityEngine.Mesh::MarkDynamicImpl_Injected(System.IntPtr)
		void Register_UnityEngine_Mesh_MarkDynamicImpl_Injected();
		Register_UnityEngine_Mesh_MarkDynamicImpl_Injected();

		//System.Void UnityEngine.Mesh::PrintErrorCantAccessChannel_Injected(System.IntPtr,UnityEngine.Rendering.VertexAttribute)
		void Register_UnityEngine_Mesh_PrintErrorCantAccessChannel_Injected();
		Register_UnityEngine_Mesh_PrintErrorCantAccessChannel_Injected();

		//System.Void UnityEngine.Mesh::SetArrayForChannelImpl_Injected(System.IntPtr,UnityEngine.Rendering.VertexAttribute,UnityEngine.Rendering.VertexAttributeFormat,System.Int32,UnityEngine.Bindings.ManagedSpanWrapper&,System.Int32,System.Int32,System.Int32,UnityEngine.Rendering.MeshUpdateFlags)
		void Register_UnityEngine_Mesh_SetArrayForChannelImpl_Injected();
		Register_UnityEngine_Mesh_SetArrayForChannelImpl_Injected();

		//System.Void UnityEngine.Mesh::SetIndicesImpl_Injected(System.IntPtr,System.Int32,UnityEngine.MeshTopology,UnityEngine.Rendering.IndexFormat,UnityEngine.Bindings.ManagedSpanWrapper&,System.Int32,System.Int32,System.Boolean,System.Int32,System.Int32)
		void Register_UnityEngine_Mesh_SetIndicesImpl_Injected();
		Register_UnityEngine_Mesh_SetIndicesImpl_Injected();

		//System.Void UnityEngine.Mesh::set_bounds_Injected(System.IntPtr,UnityEngine.Bounds&)
		void Register_UnityEngine_Mesh_set_bounds_Injected();
		Register_UnityEngine_Mesh_set_bounds_Injected();

		//System.Void UnityEngine.Mesh::set_indexFormat_Injected(System.IntPtr,UnityEngine.Rendering.IndexFormat)
		void Register_UnityEngine_Mesh_set_indexFormat_Injected();
		Register_UnityEngine_Mesh_set_indexFormat_Injected();

		//System.Void UnityEngine.Mesh::set_subMeshCount_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_Mesh_set_subMeshCount_Injected();
		Register_UnityEngine_Mesh_set_subMeshCount_Injected();

	//End Registrations for type : UnityEngine.Mesh

	//Start Registrations for type : UnityEngine.MeshFilter

		//System.Void UnityEngine.MeshFilter::set_sharedMesh_Injected(System.IntPtr,System.IntPtr)
		void Register_UnityEngine_MeshFilter_set_sharedMesh_Injected();
		Register_UnityEngine_MeshFilter_set_sharedMesh_Injected();

	//End Registrations for type : UnityEngine.MeshFilter

	//Start Registrations for type : UnityEngine.MonoBehaviour

		//System.Boolean UnityEngine.MonoBehaviour::Internal_IsInvokingAll_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_Internal_IsInvokingAll_Injected();
		Register_UnityEngine_MonoBehaviour_Internal_IsInvokingAll_Injected();

		//System.Boolean UnityEngine.MonoBehaviour::IsInvoking_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_MonoBehaviour_IsInvoking_Injected();
		Register_UnityEngine_MonoBehaviour_IsInvoking_Injected();

		//System.Boolean UnityEngine.MonoBehaviour::IsObjectMonoBehaviour_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_IsObjectMonoBehaviour_Injected();
		Register_UnityEngine_MonoBehaviour_IsObjectMonoBehaviour_Injected();

		//System.Boolean UnityEngine.MonoBehaviour::get_didAwake_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_get_didAwake_Injected();
		Register_UnityEngine_MonoBehaviour_get_didAwake_Injected();

		//System.Boolean UnityEngine.MonoBehaviour::get_didStart_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_get_didStart_Injected();
		Register_UnityEngine_MonoBehaviour_get_didStart_Injected();

		//System.Boolean UnityEngine.MonoBehaviour::get_useGUILayout_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_get_useGUILayout_Injected();
		Register_UnityEngine_MonoBehaviour_get_useGUILayout_Injected();

		//System.Void UnityEngine.MonoBehaviour::CancelInvoke_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_MonoBehaviour_CancelInvoke_Injected();
		Register_UnityEngine_MonoBehaviour_CancelInvoke_Injected();

		//System.Void UnityEngine.MonoBehaviour::GetScriptClassName_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_MonoBehaviour_GetScriptClassName_Injected();
		Register_UnityEngine_MonoBehaviour_GetScriptClassName_Injected();

		//System.Void UnityEngine.MonoBehaviour::Internal_CancelInvokeAll_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_Internal_CancelInvokeAll_Injected();
		Register_UnityEngine_MonoBehaviour_Internal_CancelInvokeAll_Injected();

		//System.Void UnityEngine.MonoBehaviour::InvokeDelayed_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&,System.Single,System.Single)
		void Register_UnityEngine_MonoBehaviour_InvokeDelayed_Injected();
		Register_UnityEngine_MonoBehaviour_InvokeDelayed_Injected();

		//System.Void UnityEngine.MonoBehaviour::OnCancellationTokenCreated_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_OnCancellationTokenCreated_Injected();
		Register_UnityEngine_MonoBehaviour_OnCancellationTokenCreated_Injected();

		//System.Void UnityEngine.MonoBehaviour::StopAllCoroutines_Injected(System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_StopAllCoroutines_Injected();
		Register_UnityEngine_MonoBehaviour_StopAllCoroutines_Injected();

		//System.Void UnityEngine.MonoBehaviour::StopCoroutineFromEnumeratorManaged_Injected(System.IntPtr,System.Collections.IEnumerator)
		void Register_UnityEngine_MonoBehaviour_StopCoroutineFromEnumeratorManaged_Injected();
		Register_UnityEngine_MonoBehaviour_StopCoroutineFromEnumeratorManaged_Injected();

		//System.Void UnityEngine.MonoBehaviour::StopCoroutineManaged_Injected(System.IntPtr,System.IntPtr)
		void Register_UnityEngine_MonoBehaviour_StopCoroutineManaged_Injected();
		Register_UnityEngine_MonoBehaviour_StopCoroutineManaged_Injected();

		//System.Void UnityEngine.MonoBehaviour::StopCoroutine_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_MonoBehaviour_StopCoroutine_Injected();
		Register_UnityEngine_MonoBehaviour_StopCoroutine_Injected();

		//System.Void UnityEngine.MonoBehaviour::set_useGUILayout_Injected(System.IntPtr,System.Boolean)
		void Register_UnityEngine_MonoBehaviour_set_useGUILayout_Injected();
		Register_UnityEngine_MonoBehaviour_set_useGUILayout_Injected();

		//UnityEngine.Coroutine UnityEngine.MonoBehaviour::StartCoroutineManaged2_Injected(System.IntPtr,System.Collections.IEnumerator)
		void Register_UnityEngine_MonoBehaviour_StartCoroutineManaged2_Injected();
		Register_UnityEngine_MonoBehaviour_StartCoroutineManaged2_Injected();

		//UnityEngine.Coroutine UnityEngine.MonoBehaviour::StartCoroutineManaged_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&,System.Object)
		void Register_UnityEngine_MonoBehaviour_StartCoroutineManaged_Injected();
		Register_UnityEngine_MonoBehaviour_StartCoroutineManaged_Injected();

	//End Registrations for type : UnityEngine.MonoBehaviour

	//Start Registrations for type : UnityEngine.Object

		//System.Int32 UnityEngine.Object::GetOffsetOfInstanceIDInCPlusPlusObject()
		void Register_UnityEngine_Object_GetOffsetOfInstanceIDInCPlusPlusObject();
		Register_UnityEngine_Object_GetOffsetOfInstanceIDInCPlusPlusObject();

		//System.Void UnityEngine.Object::Destroy_Injected(System.IntPtr,System.Single)
		void Register_UnityEngine_Object_Destroy_Injected();
		Register_UnityEngine_Object_Destroy_Injected();

		//System.Void UnityEngine.Object::GetName_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Object_GetName_Injected();
		Register_UnityEngine_Object_GetName_Injected();

		//System.Void UnityEngine.Object::SetName_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Object_SetName_Injected();
		Register_UnityEngine_Object_SetName_Injected();

		//System.Void UnityEngine.Object::ToString_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Object_ToString_Injected();
		Register_UnityEngine_Object_ToString_Injected();

		//System.Void UnityEngine.Object::set_hideFlags_Injected(System.IntPtr,UnityEngine.HideFlags)
		void Register_UnityEngine_Object_set_hideFlags_Injected();
		Register_UnityEngine_Object_set_hideFlags_Injected();

	//End Registrations for type : UnityEngine.Object

	//Start Registrations for type : UnityEngine.Physics

		//System.Boolean UnityEngine.Physics::get_invokeCollisionCallbacks()
		void Register_UnityEngine_Physics_get_invokeCollisionCallbacks();
		Register_UnityEngine_Physics_get_invokeCollisionCallbacks();

		//System.Boolean UnityEngine.Physics::get_reuseCollisionCallbacks()
		void Register_UnityEngine_Physics_get_reuseCollisionCallbacks();
		Register_UnityEngine_Physics_get_reuseCollisionCallbacks();

		//System.IntPtr UnityEngine.Physics::GetBodyByInstanceID_Injected(UnityEngine.EntityId&)
		void Register_UnityEngine_Physics_GetBodyByInstanceID_Injected();
		Register_UnityEngine_Physics_GetBodyByInstanceID_Injected();

		//System.IntPtr UnityEngine.Physics::GetColliderByInstanceID_Injected(UnityEngine.EntityId&)
		void Register_UnityEngine_Physics_GetColliderByInstanceID_Injected();
		Register_UnityEngine_Physics_GetColliderByInstanceID_Injected();

		//System.Void UnityEngine.Physics::Internal_RaycastAll_Injected(UnityEngine.PhysicsScene&,UnityEngine.Ray&,System.Single,System.Int32,UnityEngine.QueryTriggerInteraction,UnityEngine.Bindings.BlittableArrayWrapper&)
		void Register_UnityEngine_Physics_Internal_RaycastAll_Injected();
		Register_UnityEngine_Physics_Internal_RaycastAll_Injected();

		//System.Void UnityEngine.Physics::SendOnCollisionEnter_Injected(System.IntPtr,UnityEngine.Collision)
		void Register_UnityEngine_Physics_SendOnCollisionEnter_Injected();
		Register_UnityEngine_Physics_SendOnCollisionEnter_Injected();

		//System.Void UnityEngine.Physics::SendOnCollisionExit_Injected(System.IntPtr,UnityEngine.Collision)
		void Register_UnityEngine_Physics_SendOnCollisionExit_Injected();
		Register_UnityEngine_Physics_SendOnCollisionExit_Injected();

		//System.Void UnityEngine.Physics::SendOnCollisionStay_Injected(System.IntPtr,UnityEngine.Collision)
		void Register_UnityEngine_Physics_SendOnCollisionStay_Injected();
		Register_UnityEngine_Physics_SendOnCollisionStay_Injected();

	//End Registrations for type : UnityEngine.Physics

	//Start Registrations for type : UnityEngine.PhysicsScene

		//System.Boolean UnityEngine.PhysicsScene::Internal_Raycast_Injected(UnityEngine.PhysicsScene&,UnityEngine.Ray&,System.Single,UnityEngine.RaycastHit&,System.Int32,UnityEngine.QueryTriggerInteraction)
		void Register_UnityEngine_PhysicsScene_Internal_Raycast_Injected();
		Register_UnityEngine_PhysicsScene_Internal_Raycast_Injected();

		//System.Int32 UnityEngine.PhysicsScene::Internal_RaycastNonAlloc_Injected(UnityEngine.PhysicsScene&,UnityEngine.Ray&,UnityEngine.Bindings.ManagedSpanWrapper&,System.Single,System.Int32,UnityEngine.QueryTriggerInteraction)
		void Register_UnityEngine_PhysicsScene_Internal_RaycastNonAlloc_Injected();
		Register_UnityEngine_PhysicsScene_Internal_RaycastNonAlloc_Injected();

	//End Registrations for type : UnityEngine.PhysicsScene

	//Start Registrations for type : UnityEngine.PlayerConnectionInternal

		//System.Boolean UnityEngine.PlayerConnectionInternal::IsConnected()
		void Register_UnityEngine_PlayerConnectionInternal_IsConnected();
		Register_UnityEngine_PlayerConnectionInternal_IsConnected();

		//System.Boolean UnityEngine.PlayerConnectionInternal::TrySendMessage_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,UnityEngine.Bindings.ManagedSpanWrapper&,System.Int32)
		void Register_UnityEngine_PlayerConnectionInternal_TrySendMessage_Injected();
		Register_UnityEngine_PlayerConnectionInternal_TrySendMessage_Injected();

		//System.Void UnityEngine.PlayerConnectionInternal::DisconnectAll()
		void Register_UnityEngine_PlayerConnectionInternal_DisconnectAll();
		Register_UnityEngine_PlayerConnectionInternal_DisconnectAll();

		//System.Void UnityEngine.PlayerConnectionInternal::Initialize()
		void Register_UnityEngine_PlayerConnectionInternal_Initialize();
		Register_UnityEngine_PlayerConnectionInternal_Initialize();

		//System.Void UnityEngine.PlayerConnectionInternal::PollInternal()
		void Register_UnityEngine_PlayerConnectionInternal_PollInternal();
		Register_UnityEngine_PlayerConnectionInternal_PollInternal();

		//System.Void UnityEngine.PlayerConnectionInternal::RegisterInternal_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_PlayerConnectionInternal_RegisterInternal_Injected();
		Register_UnityEngine_PlayerConnectionInternal_RegisterInternal_Injected();

		//System.Void UnityEngine.PlayerConnectionInternal::SendMessage_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,UnityEngine.Bindings.ManagedSpanWrapper&,System.Int32)
		void Register_UnityEngine_PlayerConnectionInternal_SendMessage_Injected();
		Register_UnityEngine_PlayerConnectionInternal_SendMessage_Injected();

		//System.Void UnityEngine.PlayerConnectionInternal::UnregisterInternal_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_PlayerConnectionInternal_UnregisterInternal_Injected();
		Register_UnityEngine_PlayerConnectionInternal_UnregisterInternal_Injected();

	//End Registrations for type : UnityEngine.PlayerConnectionInternal

	//Start Registrations for type : UnityEngine.PlayerPrefs

		//System.Boolean UnityEngine.PlayerPrefs::TrySetSetString_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_PlayerPrefs_TrySetSetString_Injected();
		Register_UnityEngine_PlayerPrefs_TrySetSetString_Injected();

		//System.Void UnityEngine.PlayerPrefs::GetString_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,UnityEngine.Bindings.ManagedSpanWrapper&,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_PlayerPrefs_GetString_Injected();
		Register_UnityEngine_PlayerPrefs_GetString_Injected();

	//End Registrations for type : UnityEngine.PlayerPrefs

	//Start Registrations for type : UnityEngine.QualitySettings

		//System.Int32 UnityEngine.QualitySettings::get_count()
		void Register_UnityEngine_QualitySettings_get_count();
		Register_UnityEngine_QualitySettings_get_count();

		//System.Void UnityEngine.QualitySettings::set_vSyncCount(System.Int32)
		void Register_UnityEngine_QualitySettings_set_vSyncCount();
		Register_UnityEngine_QualitySettings_set_vSyncCount();

		//UnityEngine.ColorSpace UnityEngine.QualitySettings::get_activeColorSpace()
		void Register_UnityEngine_QualitySettings_get_activeColorSpace();
		Register_UnityEngine_QualitySettings_get_activeColorSpace();

	//End Registrations for type : UnityEngine.QualitySettings

	//Start Registrations for type : UnityEngine.Renderer

		//System.Void UnityEngine.Renderer::SetMaterialArray_Injected(System.IntPtr,UnityEngine.Material[],System.Int32)
		void Register_UnityEngine_Renderer_SetMaterialArray_Injected();
		Register_UnityEngine_Renderer_SetMaterialArray_Injected();

		//System.Void UnityEngine.Renderer::set_lightProbeUsage_Injected(System.IntPtr,UnityEngine.Rendering.LightProbeUsage)
		void Register_UnityEngine_Renderer_set_lightProbeUsage_Injected();
		Register_UnityEngine_Renderer_set_lightProbeUsage_Injected();

		//System.Void UnityEngine.Renderer::set_receiveShadows_Injected(System.IntPtr,System.Boolean)
		void Register_UnityEngine_Renderer_set_receiveShadows_Injected();
		Register_UnityEngine_Renderer_set_receiveShadows_Injected();

		//System.Void UnityEngine.Renderer::set_reflectionProbeUsage_Injected(System.IntPtr,UnityEngine.Rendering.ReflectionProbeUsage)
		void Register_UnityEngine_Renderer_set_reflectionProbeUsage_Injected();
		Register_UnityEngine_Renderer_set_reflectionProbeUsage_Injected();

		//System.Void UnityEngine.Renderer::set_shadowCastingMode_Injected(System.IntPtr,UnityEngine.Rendering.ShadowCastingMode)
		void Register_UnityEngine_Renderer_set_shadowCastingMode_Injected();
		Register_UnityEngine_Renderer_set_shadowCastingMode_Injected();

	//End Registrations for type : UnityEngine.Renderer

	//Start Registrations for type : UnityEngine.Rendering.GraphicsSettings

		//System.Boolean UnityEngine.Rendering.GraphicsSettings::get_lightsUseLinearIntensity()
		void Register_UnityEngine_Rendering_GraphicsSettings_get_lightsUseLinearIntensity();
		Register_UnityEngine_Rendering_GraphicsSettings_get_lightsUseLinearIntensity();

		//System.IntPtr UnityEngine.Rendering.GraphicsSettings::Internal_GetSettingsForRenderPipeline_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Rendering_GraphicsSettings_Internal_GetSettingsForRenderPipeline_Injected();
		Register_UnityEngine_Rendering_GraphicsSettings_Internal_GetSettingsForRenderPipeline_Injected();

		//System.IntPtr UnityEngine.Rendering.GraphicsSettings::get_INTERNAL_currentRenderPipeline_Injected()
		void Register_UnityEngine_Rendering_GraphicsSettings_get_INTERNAL_currentRenderPipeline_Injected();
		Register_UnityEngine_Rendering_GraphicsSettings_get_INTERNAL_currentRenderPipeline_Injected();

	//End Registrations for type : UnityEngine.Rendering.GraphicsSettings

	//Start Registrations for type : UnityEngine.Rendering.ScriptableRenderContext

		//System.Void UnityEngine.Rendering.ScriptableRenderContext::GetCameras_Internal(System.Collections.Generic.List`1<UnityEngine.Camera>)
		void Register_UnityEngine_Rendering_ScriptableRenderContext_GetCameras_Internal();
		Register_UnityEngine_Rendering_ScriptableRenderContext_GetCameras_Internal();

	//End Registrations for type : UnityEngine.Rendering.ScriptableRenderContext

	//Start Registrations for type : UnityEngine.RenderTexture

		//System.Boolean UnityEngine.RenderTexture::Create_Injected(System.IntPtr)
		void Register_UnityEngine_RenderTexture_Create_Injected();
		Register_UnityEngine_RenderTexture_Create_Injected();

		//System.Void UnityEngine.RenderTexture::Internal_Create(UnityEngine.RenderTexture)
		void Register_UnityEngine_RenderTexture_Internal_Create();
		Register_UnityEngine_RenderTexture_Internal_Create();

		//System.Void UnityEngine.RenderTexture::Release_Injected(System.IntPtr)
		void Register_UnityEngine_RenderTexture_Release_Injected();
		Register_UnityEngine_RenderTexture_Release_Injected();

		//System.Void UnityEngine.RenderTexture::SetColorFormat_Injected(System.IntPtr,UnityEngine.Experimental.Rendering.GraphicsFormat)
		void Register_UnityEngine_RenderTexture_SetColorFormat_Injected();
		Register_UnityEngine_RenderTexture_SetColorFormat_Injected();

		//System.Void UnityEngine.RenderTexture::SetMipMapCount_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_RenderTexture_SetMipMapCount_Injected();
		Register_UnityEngine_RenderTexture_SetMipMapCount_Injected();

		//System.Void UnityEngine.RenderTexture::SetSRGBReadWrite_Injected(System.IntPtr,System.Boolean)
		void Register_UnityEngine_RenderTexture_SetSRGBReadWrite_Injected();
		Register_UnityEngine_RenderTexture_SetSRGBReadWrite_Injected();

		//System.Void UnityEngine.RenderTexture::SetShadowSamplingMode_Injected(System.IntPtr,UnityEngine.Rendering.ShadowSamplingMode)
		void Register_UnityEngine_RenderTexture_SetShadowSamplingMode_Injected();
		Register_UnityEngine_RenderTexture_SetShadowSamplingMode_Injected();

		//System.Void UnityEngine.RenderTexture::set_antiAliasing_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_RenderTexture_set_antiAliasing_Injected();
		Register_UnityEngine_RenderTexture_set_antiAliasing_Injected();

		//System.Void UnityEngine.RenderTexture::set_depthStencilFormat_Injected(System.IntPtr,UnityEngine.Experimental.Rendering.GraphicsFormat)
		void Register_UnityEngine_RenderTexture_set_depthStencilFormat_Injected();
		Register_UnityEngine_RenderTexture_set_depthStencilFormat_Injected();

		//System.Void UnityEngine.RenderTexture::set_height_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_RenderTexture_set_height_Injected();
		Register_UnityEngine_RenderTexture_set_height_Injected();

		//System.Void UnityEngine.RenderTexture::set_width_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_RenderTexture_set_width_Injected();
		Register_UnityEngine_RenderTexture_set_width_Injected();

	//End Registrations for type : UnityEngine.RenderTexture

	//Start Registrations for type : UnityEngine.ResourcesAPIInternal

		//System.IntPtr UnityEngine.ResourcesAPIInternal::FindShaderByName_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_ResourcesAPIInternal_FindShaderByName_Injected();
		Register_UnityEngine_ResourcesAPIInternal_FindShaderByName_Injected();

		//System.IntPtr UnityEngine.ResourcesAPIInternal::Load_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,System.Type)
		void Register_UnityEngine_ResourcesAPIInternal_Load_Injected();
		Register_UnityEngine_ResourcesAPIInternal_Load_Injected();

	//End Registrations for type : UnityEngine.ResourcesAPIInternal

	//Start Registrations for type : UnityEngine.Screen

		//System.Int32 UnityEngine.Screen::get_height()
		void Register_UnityEngine_Screen_get_height();
		Register_UnityEngine_Screen_get_height();

		//System.Int32 UnityEngine.Screen::get_width()
		void Register_UnityEngine_Screen_get_width();
		Register_UnityEngine_Screen_get_width();

		//System.Void UnityEngine.Screen::set_sleepTimeout(System.Int32)
		void Register_UnityEngine_Screen_set_sleepTimeout();
		Register_UnityEngine_Screen_set_sleepTimeout();

	//End Registrations for type : UnityEngine.Screen

	//Start Registrations for type : UnityEngine.ScriptableObject

		//System.IntPtr UnityEngine.ScriptableObject::CreateScriptableObjectInstanceFromType_Injected(System.Type,System.Boolean)
		void Register_UnityEngine_ScriptableObject_CreateScriptableObjectInstanceFromType_Injected();
		Register_UnityEngine_ScriptableObject_CreateScriptableObjectInstanceFromType_Injected();

		//System.Void UnityEngine.ScriptableObject::CreateScriptableObject(UnityEngine.ScriptableObject)
		void Register_UnityEngine_ScriptableObject_CreateScriptableObject();
		Register_UnityEngine_ScriptableObject_CreateScriptableObject();

	//End Registrations for type : UnityEngine.ScriptableObject

	//Start Registrations for type : UnityEngine.Serialization.SerializationBackendManagedCommands

		//System.Boolean UnityEngine.Serialization.SerializationBackendManagedCommands::PushDictionaryFUIDFrame(System.IntPtr)
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_PushDictionaryFUIDFrame();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_PushDictionaryFUIDFrame();

		//System.IntPtr UnityEngine.Serialization.SerializationBackendManagedCommands::GetReadEntityIdFromBufferFunctionPointer()
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_GetReadEntityIdFromBufferFunctionPointer();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_GetReadEntityIdFromBufferFunctionPointer();

		//System.IntPtr UnityEngine.Serialization.SerializationBackendManagedCommands::GetWriteEntityIdToBufferFunctionPointer()
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_GetWriteEntityIdToBufferFunctionPointer();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_GetWriteEntityIdToBufferFunctionPointer();

		//System.Object UnityEngine.Serialization.SerializationBackendManagedCommands::GetDictionaryEntriesForGather(System.IntPtr,System.IntPtr,System.IntPtr,System.IntPtr,System.Int32)
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_GetDictionaryEntriesForGather();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_GetDictionaryEntriesForGather();

		//System.Object UnityEngine.Serialization.SerializationBackendManagedCommands::ReadUnityObjectFromBuffer(System.IntPtr,System.IntPtr,System.IntPtr,System.Int32,System.IntPtr,System.IntPtr)
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_ReadUnityObjectFromBuffer();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_ReadUnityObjectFromBuffer();

		//System.Void UnityEngine.Serialization.SerializationBackendManagedCommands::FormatDictionaryFieldUniqueIdentifier_Injected(System.IntPtr,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_FormatDictionaryFieldUniqueIdentifier_Injected();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_FormatDictionaryFieldUniqueIdentifier_Injected();

		//System.Void UnityEngine.Serialization.SerializationBackendManagedCommands::PopDictionaryFUIDFrame()
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_PopDictionaryFUIDFrame();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_PopDictionaryFUIDFrame();

		//System.Void UnityEngine.Serialization.SerializationBackendManagedCommands::ReadManagedReferenceFromBuffer(System.IntPtr,System.IntPtr,System.Int32,System.IntPtr)
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_ReadManagedReferenceFromBuffer();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_ReadManagedReferenceFromBuffer();

		//System.Void UnityEngine.Serialization.SerializationBackendManagedCommands::WriteManagedReferenceToBuffer(System.IntPtr,System.IntPtr)
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_WriteManagedReferenceToBuffer();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_WriteManagedReferenceToBuffer();

		//System.Void UnityEngine.Serialization.SerializationBackendManagedCommands::WriteUnityObjectToBuffer(System.IntPtr,System.IntPtr,System.IntPtr,System.Int32)
		void Register_UnityEngine_Serialization_SerializationBackendManagedCommands_WriteUnityObjectToBuffer();
		Register_UnityEngine_Serialization_SerializationBackendManagedCommands_WriteUnityObjectToBuffer();

	//End Registrations for type : UnityEngine.Serialization.SerializationBackendManagedCommands

	//Start Registrations for type : UnityEngine.Shader

		//System.Int32 UnityEngine.Shader::PropertyToID_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Shader_PropertyToID_Injected();
		Register_UnityEngine_Shader_PropertyToID_Injected();

		//System.Int32 UnityEngine.Shader::TagToID_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Shader_TagToID_Injected();
		Register_UnityEngine_Shader_TagToID_Injected();

		//System.Void UnityEngine.Shader::get_globalRenderPipeline_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Shader_get_globalRenderPipeline_Injected();
		Register_UnityEngine_Shader_get_globalRenderPipeline_Injected();

		//System.Void UnityEngine.Shader::set_globalRenderPipeline_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Shader_set_globalRenderPipeline_Injected();
		Register_UnityEngine_Shader_set_globalRenderPipeline_Injected();

	//End Registrations for type : UnityEngine.Shader

	//Start Registrations for type : UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform

		//System.Boolean UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::GetAuthenticated()
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_GetAuthenticated();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_GetAuthenticated();

		//System.Boolean UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::GetIsUnderage()
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_GetIsUnderage();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_GetIsUnderage();

		//System.IntPtr UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::GetUserImage_Injected()
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_GetUserImage_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_GetUserImage_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Authenticate()
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Authenticate();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Authenticate();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::InternalLoadAchievementDescriptions(System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalLoadAchievementDescriptions();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalLoadAchievementDescriptions();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::InternalLoadAchievements(System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalLoadAchievements();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalLoadAchievements();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::InternalLoadScores_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalLoadScores_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalLoadScores_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::InternalReportProgress_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,System.Double,System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalReportProgress_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalReportProgress_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::InternalReportScore_Injected(System.Int64,UnityEngine.Bindings.ManagedSpanWrapper&,System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalReportScore_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_InternalReportScore_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Internal_LegacyUserID_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_LegacyUserID_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_LegacyUserID_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Internal_LoadUsers(System.String[],System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_LoadUsers();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_LoadUsers();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Internal_ShowAchievementsUI()
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_ShowAchievementsUI();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_ShowAchievementsUI();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Internal_ShowLeaderboardUI()
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_ShowLeaderboardUI();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_ShowLeaderboardUI();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Internal_UserGameID_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_UserGameID_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_UserGameID_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Internal_UserID_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_UserID_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_UserID_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::Internal_UserName_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_UserName_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_Internal_UserName_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::LoadFriends(System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_LoadFriends();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_LoadFriends();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::ResetAllAchievements()
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_ResetAllAchievements();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_ResetAllAchievements();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::ShowDefaultAchievementBanner(System.Boolean)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_ShowDefaultAchievementBanner();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_ShowDefaultAchievementBanner();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform::ShowSpecificLeaderboardUI_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,System.Int32)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_ShowSpecificLeaderboardUI_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GameCenterPlatform_ShowSpecificLeaderboardUI_Injected();

	//End Registrations for type : UnityEngine.SocialPlatforms.GameCenter.GameCenterPlatform

	//Start Registrations for type : UnityEngine.SocialPlatforms.GameCenter.GcLeaderboard

		//System.Boolean UnityEngine.SocialPlatforms.GameCenter.GcLeaderboard::GcLeaderboard_Loading(System.IntPtr)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GcLeaderboard_GcLeaderboard_Loading();
		Register_UnityEngine_SocialPlatforms_GameCenter_GcLeaderboard_GcLeaderboard_Loading();

		//System.IntPtr UnityEngine.SocialPlatforms.GameCenter.GcLeaderboard::GcLeaderboard_LoadScores_Injected(System.Object,UnityEngine.Bindings.ManagedSpanWrapper&,System.Int32,System.Int32,System.String[],System.Int32,System.Int32,System.Object)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GcLeaderboard_GcLeaderboard_LoadScores_Injected();
		Register_UnityEngine_SocialPlatforms_GameCenter_GcLeaderboard_GcLeaderboard_LoadScores_Injected();

		//System.Void UnityEngine.SocialPlatforms.GameCenter.GcLeaderboard::GcLeaderboard_Dispose(System.IntPtr)
		void Register_UnityEngine_SocialPlatforms_GameCenter_GcLeaderboard_GcLeaderboard_Dispose();
		Register_UnityEngine_SocialPlatforms_GameCenter_GcLeaderboard_GcLeaderboard_Dispose();

	//End Registrations for type : UnityEngine.SocialPlatforms.GameCenter.GcLeaderboard

	//Start Registrations for type : UnityEngine.SystemInfo

		//System.Boolean UnityEngine.SystemInfo::IsFormatSupported(UnityEngine.Experimental.Rendering.GraphicsFormat,UnityEngine.Experimental.Rendering.GraphicsFormatUsage)
		void Register_UnityEngine_SystemInfo_IsFormatSupported();
		Register_UnityEngine_SystemInfo_IsFormatSupported();

		//System.Boolean UnityEngine.SystemInfo::SupportsTextureFormatNative(UnityEngine.TextureFormat)
		void Register_UnityEngine_SystemInfo_SupportsTextureFormatNative();
		Register_UnityEngine_SystemInfo_SupportsTextureFormatNative();

		//UnityEngine.DeviceType UnityEngine.SystemInfo::GetDeviceType()
		void Register_UnityEngine_SystemInfo_GetDeviceType();
		Register_UnityEngine_SystemInfo_GetDeviceType();

		//UnityEngine.Experimental.Rendering.GraphicsFormat UnityEngine.SystemInfo::GetCompatibleFormat(UnityEngine.Experimental.Rendering.GraphicsFormat,UnityEngine.Experimental.Rendering.GraphicsFormatUsage)
		void Register_UnityEngine_SystemInfo_GetCompatibleFormat();
		Register_UnityEngine_SystemInfo_GetCompatibleFormat();

	//End Registrations for type : UnityEngine.SystemInfo

	//Start Registrations for type : UnityEngine.TextAsset

		//System.Byte[] UnityEngine.TextAsset::get_bytes_Injected(System.IntPtr)
		void Register_UnityEngine_TextAsset_get_bytes_Injected();
		Register_UnityEngine_TextAsset_get_bytes_Injected();

	//End Registrations for type : UnityEngine.TextAsset

	//Start Registrations for type : UnityEngine.Texture

		//System.Void UnityEngine.Texture::set_filterMode_Injected(System.IntPtr,UnityEngine.FilterMode)
		void Register_UnityEngine_Texture_set_filterMode_Injected();
		Register_UnityEngine_Texture_set_filterMode_Injected();

		//System.Void UnityEngine.Texture::set_wrapMode_Injected(System.IntPtr,UnityEngine.TextureWrapMode)
		void Register_UnityEngine_Texture_set_wrapMode_Injected();
		Register_UnityEngine_Texture_set_wrapMode_Injected();

	//End Registrations for type : UnityEngine.Texture

	//Start Registrations for type : UnityEngine.Texture2D

		//System.Boolean UnityEngine.Texture2D::Internal_CreateEmptyImpl(UnityEngine.Texture2D)
		void Register_UnityEngine_Texture2D_Internal_CreateEmptyImpl();
		Register_UnityEngine_Texture2D_Internal_CreateEmptyImpl();

		//System.Boolean UnityEngine.Texture2D::Internal_CreateImpl_Injected(UnityEngine.Texture2D,System.Int32,System.Int32,System.Int32,UnityEngine.Experimental.Rendering.GraphicsFormat,UnityEngine.TextureColorSpace,UnityEngine.Experimental.Rendering.TextureCreationFlags,System.IntPtr,System.Boolean,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Texture2D_Internal_CreateImpl_Injected();
		Register_UnityEngine_Texture2D_Internal_CreateImpl_Injected();

	//End Registrations for type : UnityEngine.Texture2D

	//Start Registrations for type : UnityEngine.Texture2DArray

		//System.Boolean UnityEngine.Texture2DArray::Internal_CreateImpl_Injected(UnityEngine.Texture2DArray,System.Int32,System.Int32,System.Int32,System.Int32,UnityEngine.Experimental.Rendering.GraphicsFormat,UnityEngine.TextureColorSpace,UnityEngine.Experimental.Rendering.TextureCreationFlags,System.Boolean,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_Texture2DArray_Internal_CreateImpl_Injected();
		Register_UnityEngine_Texture2DArray_Internal_CreateImpl_Injected();

	//End Registrations for type : UnityEngine.Texture2DArray

	//Start Registrations for type : UnityEngine.Texture3D

		//System.Boolean UnityEngine.Texture3D::Internal_CreateImpl(UnityEngine.Texture3D,System.Int32,System.Int32,System.Int32,System.Int32,UnityEngine.Experimental.Rendering.GraphicsFormat,UnityEngine.TextureColorSpace,UnityEngine.Experimental.Rendering.TextureCreationFlags,System.IntPtr)
		void Register_UnityEngine_Texture3D_Internal_CreateImpl();
		Register_UnityEngine_Texture3D_Internal_CreateImpl();

	//End Registrations for type : UnityEngine.Texture3D

	//Start Registrations for type : UnityEngine.Time

		//System.Int32 UnityEngine.Time::get_frameCount()
		void Register_UnityEngine_Time_get_frameCount();
		Register_UnityEngine_Time_get_frameCount();

		//System.Single UnityEngine.Time::get_unscaledDeltaTime()
		void Register_UnityEngine_Time_get_unscaledDeltaTime();
		Register_UnityEngine_Time_get_unscaledDeltaTime();

	//End Registrations for type : UnityEngine.Time

	//Start Registrations for type : UnityEngine.Transform

		//System.Int32 UnityEngine.Transform::get_childCount_Injected(System.IntPtr)
		void Register_UnityEngine_Transform_get_childCount_Injected();
		Register_UnityEngine_Transform_get_childCount_Injected();

		//System.IntPtr UnityEngine.Transform::GetChild_Injected(System.IntPtr,System.Int32)
		void Register_UnityEngine_Transform_GetChild_Injected();
		Register_UnityEngine_Transform_GetChild_Injected();

		//System.Void UnityEngine.Transform::SetParent_Injected(System.IntPtr,System.IntPtr,System.Boolean)
		void Register_UnityEngine_Transform_SetParent_Injected();
		Register_UnityEngine_Transform_SetParent_Injected();

		//System.Void UnityEngine.Transform::get_position_Injected(System.IntPtr,UnityEngine.Vector3&)
		void Register_UnityEngine_Transform_get_position_Injected();
		Register_UnityEngine_Transform_get_position_Injected();

		//System.Void UnityEngine.Transform::get_rotation_Injected(System.IntPtr,UnityEngine.Quaternion&)
		void Register_UnityEngine_Transform_get_rotation_Injected();
		Register_UnityEngine_Transform_get_rotation_Injected();

		//System.Void UnityEngine.Transform::set_position_Injected(System.IntPtr,UnityEngine.Vector3&)
		void Register_UnityEngine_Transform_set_position_Injected();
		Register_UnityEngine_Transform_set_position_Injected();

		//System.Void UnityEngine.Transform::set_rotation_Injected(System.IntPtr,UnityEngine.Quaternion&)
		void Register_UnityEngine_Transform_set_rotation_Injected();
		Register_UnityEngine_Transform_set_rotation_Injected();

	//End Registrations for type : UnityEngine.Transform

	//Start Registrations for type : UnityEngine.U2D.SpriteAtlasManager

		//System.Void UnityEngine.U2D.SpriteAtlasManager::Register_Injected(System.IntPtr)
		void Register_UnityEngine_U2D_SpriteAtlasManager_Register_Injected();
		Register_UnityEngine_U2D_SpriteAtlasManager_Register_Injected();

	//End Registrations for type : UnityEngine.U2D.SpriteAtlasManager

	//Start Registrations for type : UnityEngine.UnhandledExceptionHandler

		//System.Void UnityEngine.UnhandledExceptionHandler::iOSNativeUnhandledExceptionHandler_Injected(UnityEngine.Bindings.ManagedSpanWrapper&,UnityEngine.Bindings.ManagedSpanWrapper&,UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_UnhandledExceptionHandler_iOSNativeUnhandledExceptionHandler_Injected();
		Register_UnityEngine_UnhandledExceptionHandler_iOSNativeUnhandledExceptionHandler_Injected();

	//End Registrations for type : UnityEngine.UnhandledExceptionHandler

	//Start Registrations for type : UnityEngine.UnityLogWriter

		//System.Void UnityEngine.UnityLogWriter::WriteStringToUnityLogImpl_Injected(UnityEngine.Bindings.ManagedSpanWrapper&)
		void Register_UnityEngine_UnityLogWriter_WriteStringToUnityLogImpl_Injected();
		Register_UnityEngine_UnityLogWriter_WriteStringToUnityLogImpl_Injected();

	//End Registrations for type : UnityEngine.UnityLogWriter

}
