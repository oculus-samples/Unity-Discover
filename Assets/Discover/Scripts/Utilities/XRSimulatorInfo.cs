// Copyright (c) Meta Platforms, Inc. and affiliates.

using System;
using System.Diagnostics;
using Meta.XR.Samples;

#if UNITY_EDITOR

namespace Discover.Utilities
{
    [MetaCodeSample("Discover")]
    public static class XRSimulatorInfo
    {
        // Process names of the Meta XR Simulator synthetic environment servers (standalone simulator app).
        private static readonly string[] s_synthEnvServerProcessNames =
        {
            "synth_env_server",
            "synth_env_server_extra_rooms",
        };

        private static string RuntimeJson => Environment.GetEnvironmentVariable("XR_RUNTIME_JSON");

        public static bool IsSimulatorActivated() => RuntimeJson?.Contains("meta_openxr_simulator") is true;

        public static bool IsSynthEnvActivated()
        {
            foreach (var processName in s_synthEnvServerProcessNames)
            {
                var processes = Process.GetProcessesByName(processName);
                var isRunning = processes.Length > 0;
                foreach (var process in processes)
                {
                    process.Dispose();
                }

                if (isRunning)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

#endif
