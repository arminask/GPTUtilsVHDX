using FirmwareGen.GPT;
using FirmwareGen.VirtualDisks;
using System.IO;

namespace FirmwareGen
{
    internal class CommonLogic
    {
        public static byte[] GetPrimaryGPT(DeviceProfile deviceProfile)
        {
            ulong DiskSize = deviceProfile.DiskTotalSize;
            uint SectorSize = deviceProfile.DiskSectorSize;
            ulong GetPartArrayLBACount = deviceProfile.PartitionArrayLBACount;

            byte[] PrimaryMBR = new byte[SectorSize];
            PrimaryMBR[0x1C0] = 0x01;
            PrimaryMBR[0x1C2] = 0xEE;
            PrimaryMBR[0x1C3] = 0xFF;
            PrimaryMBR[0x1C4] = 0xFF;
            PrimaryMBR[0x1C5] = 0xFF;
            PrimaryMBR[0x1C6] = 0x01;
            PrimaryMBR[0x1CA] = 0xFF;
            PrimaryMBR[0x1CB] = 0xFF;
            PrimaryMBR[0x1CC] = 0xFF;
            PrimaryMBR[0x1CD] = 0xFF;
            PrimaryMBR[0x1FE] = 0x55;
            PrimaryMBR[0x1FF] = 0xAA;

            return [
                .. PrimaryMBR,
                .. GPTUtils.MakeGPT(DiskSize, SectorSize, deviceProfile.PartitionLayout, deviceProfile.DiskGuid, GetPartArrayLBACount, IsBackupGPT: false)
            ];
        }

        public static byte[] GetBackupGPT(DeviceProfile deviceProfile)
        {
            ulong DiskSize = deviceProfile.DiskTotalSize;
            uint SectorSize = deviceProfile.DiskSectorSize;
            ulong GetPartArrayLBACount = deviceProfile.PartitionArrayLBACount;

            return GPTUtils.MakeGPT(DiskSize, SectorSize, deviceProfile.PartitionLayout, deviceProfile.DiskGuid, GetPartArrayLBACount, IsBackupGPT: true);
        }

        public static string GetBlankVHD(DeviceProfile deviceProfile, string outputDir)
        {
            string outputDirectory = Path.GetFullPath(outputDir);
            Directory.CreateDirectory(outputDirectory);

            string tmpVhdPath = Path.Combine(outputDirectory,
                Path.ChangeExtension(deviceProfile.VHDXFilename, ".vhdx"));

            if (File.Exists(tmpVhdPath))
                File.Delete(tmpVhdPath);

            ulong DiskSize = deviceProfile.DiskTotalSize;
            uint SectorSize = deviceProfile.DiskSectorSize;

            Logging.Log("Generating Primary GPT");
            byte[] PrimaryGPT = GetPrimaryGPT(deviceProfile);

            Logging.Log("Generating Backup GPT");
            byte[] BackupGPT = GetBackupGPT(deviceProfile);

            Logging.Log("Generating Main VHD");
            VHDUtils.CreateVHDX(tmpVhdPath, SectorSize, DiskSize);

            BlankVHDUtils.PrepareVHD(tmpVhdPath, PrimaryGPT, BackupGPT);

            return tmpVhdPath;
        }
    }
}