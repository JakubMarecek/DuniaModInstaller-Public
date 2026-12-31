/* 
 * Mod Installer Dynamic Link Library
 * Copyright (C) 2020  Jakub Mareček (info@jakubmarecek.cz)
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with Mod Installer.  If not, see <https://www.gnu.org/licenses/>.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ModInstallerDataCore
{
    internal class Brainfuck
    {
        public static void GenerateBinary(string file)
        {
            static string repeat(string s, int n)
            {
                StringBuilder b = new StringBuilder();
                for (int i = 0; i < n; i++) b.Append(s);
                return b.ToString();
            }

            string[,] G = new string[256, 256];

            // initial state for G[x][y]: go from x to y using +s or -s.                                
            for (int x = 0; x < 256; x++)
            {
                for (int y = 0; y < 256; y++)
                {
                    int delta = y - x;
                    if (delta > 128) delta -= 256;
                    if (delta < -128) delta += 256;

                    if (delta >= 0)
                    {
                        G[x, y] = repeat("+", delta);
                    }
                    else
                    {
                        G[x, y] = repeat("-", -delta);
                    }
                }
            }

            // keep applying rules until we can't find any more shortenings                             
            bool iter = true;
            while (iter)
            {
                iter = false;

                // multiplication by n/d                                                                
                for (int x = 0; x < 256; x++)
                {
                    for (int n = 1; n < 40; n++)
                    {
                        for (int d = 1; d < 40; d++)
                        {
                            int j = x;
                            int y = 0;
                            for (int i = 0; i < 256; i++)
                            {
                                if (j == 0) break;
                                j = (j - d + 256) & 255;
                                y = (y + n) & 255;
                            }
                            if (j == 0)
                            {
                                string s = "[" + repeat("-", d) + ">" + repeat("+", n) + "<]>";
                                if (s.Length < G[x, y].Length)
                                {
                                    G[x, y] = s;
                                    iter = true;
                                }
                            }

                            j = x;
                            y = 0;
                            for (int i = 0; i < 256; i++)
                            {
                                if (j == 0) break;
                                j = (j + d) & 255;
                                y = (y - n + 256) & 255;
                            }
                            if (j == 0)
                            {
                                string s = "[" + repeat("+", d) + ">" + repeat("-", n) + "<]>";
                                if (s.Length < G[x, y].Length)
                                {
                                    G[x, y] = s;
                                    iter = true;
                                }
                            }
                        }
                    }
                }

                // combine number schemes                                                               
                for (int x = 0; x < 256; x++)
                {
                    for (int y = 0; y < 256; y++)
                    {
                        for (int z = 0; z < 256; z++)
                        {
                            if (G[x, z].Length + G[z, y].Length < G[x, y].Length)
                            {
                                G[x, y] = G[x, z] + G[z, y];
                                iter = true;
                            }
                        }
                    }
                }
            }

            byte[] source = File.ReadAllBytes(file);
            string output = "";

            char lastc = char.MinValue;
            foreach (char c in source)
            {
                string a = G[lastc, c];
                string b = G[0, c];
                if (a.Length <= b.Length)
                {
                    output += a;
                }
                else
                {
                    output += ">" + b;
                }
                output += ".";
                lastc = c;
            }

            File.WriteAllText(file.Replace(".bin", "") + ".bf", output);
        }

        public static byte[] DecodeBinary(byte[] source)
        {
            List<byte> output = new();

            byte[] tape = new byte[30000];
            int pointer = 0;

            var unmatchedBracketCounter = 0;
            for (int i = 0; i < source.Length; i++)
            {
                switch ((char)source[i])
                {
                    case '>':
                        pointer++;
                        break;
                    case '<':
                        pointer--;
                        break;
                    case '+':
                        tape[pointer]++;
                        break;
                    case '-':
                        tape[pointer]--;
                        break;
                    case '.':
                        output.Add(tape[pointer]);
                        break;
                    case ',':
                        //var key = Console.ReadKey();
                        //tape[pointer] = (byte)key.KeyChar;
                        tape[pointer] = (byte)'&';
                        break;
                    case '[':
                        if (tape[pointer] == 0)
                        {
                            unmatchedBracketCounter++;
                            while (source[i] != ']' || unmatchedBracketCounter != 0)
                            {
                                i++;

                                if (source[i] == '[')
                                {
                                    unmatchedBracketCounter++;
                                }
                                else if (source[i] == ']')
                                {
                                    unmatchedBracketCounter--;
                                }
                            }
                        }
                        break;
                    case ']':
                        if (tape[pointer] != 0)
                        {
                            unmatchedBracketCounter++;
                            while (source[i] != '[' || unmatchedBracketCounter != 0)
                            {
                                i--;

                                if (source[i] == ']')
                                {
                                    unmatchedBracketCounter++;
                                }
                                else if (source[i] == '[')
                                {
                                    unmatchedBracketCounter--;
                                }
                            }
                        }
                        break;
                }
            }

            return output.ToArray();
        }
    }
}
