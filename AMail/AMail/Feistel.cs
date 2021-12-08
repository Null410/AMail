using System;
using System.Collections;

namespace AMail
{
    class Feistel
    {
        BitArray key;
        const int blockSize = 128;
        const int streamSize = 32;
        const int bitsInByte = 8;
        const int roundsCount = 8;
        const int streamsCount = blockSize / streamSize;
        BitArray bitsBlock;

        public Feistel(string key)
        {
            this.key = new BitArray(Helper.GetHash(key, HashFunction.SHA256));
        }
        private byte[] AddPadding(byte[] text)
        {
            int byteBlockSize = blockSize / bitsInByte;
            var alignText = new byte[(text.Length / byteBlockSize + 1) * byteBlockSize];
            Array.Copy(text, alignText, text.Length);
            alignText[alignText.Length - 1] = (byte)(alignText.Length - text.Length);
            return alignText;
        }
        private byte[] RemovePadding(byte[] text)
        {
            var result = new byte[text.Length - text[text.Length - 1]];
            Array.Copy(text, result, result.Length);
            return result;
        }
        public byte[] Decrypt(byte[] bytes)
        {
            int byteBlockSize = blockSize / bitsInByte;
            for (int i = 0; i < bytes.Length; i += byteBlockSize)
            {
                var block = new byte[byteBlockSize];
                Array.Copy(bytes, i, block, 0, byteBlockSize);
                DecryptBlock(block);
                block = BitArrayToByteArray(bitsBlock);
                Array.Copy(block, 0, bytes, i, byteBlockSize);
            }
            return RemovePadding(bytes);
        }
        public byte[] Encrypt(byte[] data)
        {
            var bytes = AddPadding(data);
            //Шифрование/расшифрование блоками по 128 бит, т.е. 128 / 8 = 16 байт
            int byteBlockSize = blockSize / bitsInByte;
            for (int i = 0; i < bytes.Length; i += byteBlockSize)
            {
                var block = new byte[byteBlockSize];
                Array.Copy(bytes, i, block, 0, byteBlockSize);
                EncryptBlock(block);
                block = BitArrayToByteArray(bitsBlock);
                Array.Copy(block, 0, bytes, i, byteBlockSize);
            }
            return bytes;
        }
        /// <summary>
        /// Шифрование блока данных (16 байт: 128 / 8)
        /// </summary>
        /// <param name="block">Блок байт составляющий 128 бит</param>
        private void EncryptBlock(byte[] block)
        {
            bitsBlock = new BitArray(block);
            for (int r = 0; r < roundsCount; r++)
            {
                var F = Function(r);
                for (int i = 1; i < 4; i++)
                {
                    XOR(F, i);
                }
                Mix();
            }
        }
        /// <summary>
        /// Расшифрование блока данных (16 байт: 128 / 8)
        /// </summary>
        /// <param name="block">Блок байт составляющий 128 бит</param>
        private void DecryptBlock(byte[] block)
        {
            bitsBlock = new BitArray(block);
            for (int r = 0; r < roundsCount; r++)
            {
                UnMix();
                var F = Function(roundsCount - r - 1);
                for (int i = 1; i < 4; i++)
                {
                    XOR(F, i);
                }
            }
        }
        /// <summary>
        /// Получение функции F
        /// </summary>
        /// <param name="iKey">Номер части ключа: 0 - 7</param>
        /// <param name="iStream">Номер потока: 0 - 3</param>
        /// <returns></returns>
        private BitArray Function(int iKey = 0, int iStream = 0)
        {
            BitArray F = new BitArray(streamSize);
            for (int i = 0; i < F.Length; i++)
            {
                F[i] = bitsBlock[iStream * streamSize + i] ^
                    key[iKey * streamSize + i];
                ;
            }
            return F;
        }
        /// <summary>
        ///  Функция XOR
        /// </summary>
        /// <param name="F">Поток бит F</param>
        /// <param name="iDestStream">Номер потока назначения: 1 - 3</param>
        private void XOR(BitArray F, int iDestStream)
        {
            int j = iDestStream * streamSize;
            for (int i = 0; i < F.Length; i++)
            {
                bitsBlock[j + i] = bitsBlock[j + i] ^ F[i];
            }
        }
        /// <summary>
        /// Перемешивание потоков: сдвиг влево
        /// </summary>
        private void Mix()
        {
            for (int i = 0; i < streamSize; i++)
            {
                bool tmp = bitsBlock[i];
                //2->1 3->2 4->3
                for (int j = 0; j < 3; j++)
                {
                    bitsBlock[j * streamSize + i] = bitsBlock[(j + 1) * streamSize + i];
                }
                //1->4
                bitsBlock[3 * streamSize + i] = tmp;
            }
        }
        /// <summary>
        /// Обратное перемешивание потоков: сдвиг вправо
        /// </summary>
        private void UnMix()
        {
            for (int i = 0; i < streamSize; i++)
            {
                bool tmp = bitsBlock[3 * streamSize + i];
                //3->4, 2->3, 1->2
                for (int j = 3; j > 0; j--)
                {
                    bitsBlock[j * streamSize + i] = bitsBlock[(j - 1) * streamSize + i];
                }
                //4->1
                bitsBlock[i] = tmp;
            }
        }
        public static byte[] BitArrayToByteArray(BitArray bits)
        {
            byte[] bytes = new byte[(bits.Length - 1) / 8 + 1];
            bits.CopyTo(bytes, 0);
            return bytes;
        }
    }
}
