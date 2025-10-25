using FirmwareGen.GPT;
using System;

namespace FirmwareGen
{
    public class DeviceProfile
    {
        public virtual string VHDXFilename
        {
            get; set;
        }
        public virtual ulong DiskTotalSize
        {
            get; set;
        }
        public virtual uint DiskSectorSize
        {
            get; set;
        }
        public virtual ulong PartitionArrayLBACount
        {
            get; set;
        }
        public virtual GPTPartition[] PartitionLayout
        {
            get; set;
        }
        public virtual Guid DiskGuid
        {
            get; set;
        }
    }
}