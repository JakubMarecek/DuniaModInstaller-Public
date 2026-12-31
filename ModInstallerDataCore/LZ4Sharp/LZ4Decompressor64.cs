namespace LZ4Sharp
{
    /// <summary>
    /// Class for decompressing an LZ4 compressed byte array.
    /// </summary>
    public unsafe class LZ4Decompressor64
    {
        const int STEPSIZE = 8;
        //**************************************
        // Macros
        //**************************************
        static readonly sbyte[] m_DecArray = new sbyte[8] { 0, 3, 2, 3, 0, 0, 0, 0 };
        static readonly sbyte[] m_Dec2table = new sbyte[8] { 0, 0, 0, -1, 0, 1, 2, 3 };
        // Note : The decoding functions LZ4_uncompress() and LZ4_uncompress_unknownOutputSize()
        //              are safe against "buffer overflow" attack type
        //              since they will *never* write outside of the provided output buffer :
        //              they both check this condition *before* writing anything.
        //              A corrupted packet however can make them *read* within the first 64K before the output buffer.

        public static unsafe int Decompress(byte[] compressedBuffer, byte[] decompressedBuffer)
        {
            fixed (byte* src = compressedBuffer)
            fixed (byte* dst = decompressedBuffer)
            {
                fixed (sbyte* ptr8 = m_DecArray)
                {
                    fixed (sbyte* ptr7 = m_Dec2table)
                    {
                        byte* ptr = src;
                        byte* ptr2 = ptr + compressedBuffer.Length;
                        byte* ptr3 = dst;
                        byte* ptr4 = ptr3 + decompressedBuffer.Length;

                        int prf = 0;
                        do
                        {
                            prf = *ptr++;
                        }
                        while (prf > 127);

                        while (true)
                        {
                            if (ptr < ptr2)
                            {
                                byte b = *(ptr++);
                                int num;
                                if ((long)(num = b >> 4) == 15)
                                {
                                    int num2 = 255;
                                    while (ptr < ptr2 && num2 == 255)
                                    {
                                        num2 = *(ptr++);
                                        num += num2;
                                    }
                                }
                                byte* ptr5 = ptr3 + num;
                                if (ptr5 > ptr4 - 8 || ptr + num > ptr2 - 8)
                                {
                                    if (ptr5 > ptr4 || ptr + num > ptr2)
                                    {
                                        break;
                                    }
                                    LZ4Util.CopyMemory(ptr3, ptr, num);
                                    ptr3 += num;
                                    ptr += num;
                                    if (ptr < ptr2)
                                    {
                                        break;
                                    }
                                }
                                else
                                {
                                    do
                                    {
                                        *(long*)ptr3 = *(long*)ptr;
                                        ptr3 += 8;
                                        ptr += 8;
                                    }
                                    while (ptr3 < ptr5);
                                    ptr -= ptr3 - ptr5;
                                    ptr3 = ptr5;
                                    int num3 = *(ushort*)ptr;
                                    ptr += 2;
                                    if (num3 >= 57344)
                                    {
                                        num3 += *(ptr++) << 13;
                                    }
                                    byte* ptr6 = ptr5 - num3;
                                    if (ptr6 < dst)
                                    {
                                        break;
                                    }
                                    if ((long)(num = b & 0xF) == 15)
                                    {
                                        while (ptr < ptr2)
                                        {
                                            int num4 = *(ptr++);
                                            num += num4;
                                            if (num4 != 255)
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    if (ptr3 - ptr6 < 8)
                                    {
                                        sbyte b2 = ptr7[ptr3 - ptr6];
                                        *(ptr3++) = *(ptr6++);
                                        *(ptr3++) = *(ptr6++);
                                        *(ptr3++) = *(ptr6++);
                                        *(ptr3++) = *(ptr6++);
                                        ptr6 -= ptr8[ptr3 - ptr6];
                                        *(int*)ptr3 = *(int*)ptr6;
                                        ptr3 += 4;
                                        ptr6 -= b2;
                                    }
                                    else
                                    {
                                        *(long*)ptr3 = *(long*)ptr6;
                                        ptr3 += 8;
                                        ptr6 += 8;
                                    }
                                    ptr5 = ptr3 + num - 4;
                                    if (ptr5 > ptr4 - 8)
                                    {
                                        if (ptr5 > ptr4)
                                        {
                                            break;
                                        }
                                        if (ptr3 < ptr4 - 8)
                                        {
                                            do
                                            {
                                                *(long*)ptr3 = *(long*)ptr6;
                                                ptr3 += 8;
                                                ptr6 += 8;
                                            }
                                            while (ptr3 < ptr4 - 8);
                                        }
                                        while (ptr3 < ptr5)
                                        {
                                            *(ptr3++) = *(ptr6++);
                                        }
                                        ptr3 = ptr5;
                                        if (ptr3 == ptr4)
                                        {
                                            break;
                                        }
                                        continue;
                                    }
                                    if (ptr3 < ptr5)
                                    {
                                        do
                                        {
                                            *(long*)ptr3 = *(long*)ptr6;
                                            ptr3 += 8;
                                            ptr6 += 8;
                                        }
                                        while (ptr3 < ptr5);
                                    }
                                    ptr3 = ptr5;
                                    if (ptr2 - ptr < ptr4 - ptr3)
                                    {
                                        continue;
                                    }
                                    long num5 = ptr2 - ptr - (ptr4 - ptr3);
                                    LZ4Util.CopyMemory(ptr3, ptr + num5, ptr4 - ptr3);
                                }
                            }
                            return (int)(ptr3 - dst);
                        }
                        return (int)(-(ptr - src));
                    }
                }
            }
        }
    }
}
