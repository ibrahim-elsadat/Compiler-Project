using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace project_scanner
{
    class Program
    {
        static int error = 0;
        
        public static void func1(string word, int y, Dictionary<string, string> keywords)
        {
            Console.WriteLine("Line : " + y + "   Token Text: " + word + "  Token Type: " + keywords[word]);
        }
        public static void func2(string word, int y)
        {
            Boolean b = false;
            //Console.WriteLine(word);
            for (int p = 0; p < word.Length; p++)
            {
                if (char.IsNumber(word[p]))
                {
                    b = true;
                }
                else
                {
                    b = false;
                    break;
                }
            }
            //Console.WriteLine(b);
            if (b == true)
            {
                Console.WriteLine("Line : " + y + "   Token Text: " + word + "  Token Type: " + "Constant");
            }
            else
            {
                if (!char.IsNumber(word[0]))
                {
                    Console.WriteLine("Line : " + y + "   Token Text: " + word + "  Token Type: " + "Identifier");
                }
                else
                {
                    Console.WriteLine("Line : " + y + "   Error in Token Text: " + word);
                    error++;
                }
            }
        }
        public static Boolean check1(char l)
        {
            if (l != '=' && l != '<' && l != '>' && l != '+' && l != '-' && l != '*' && l != '/' && l != ';' && l != '[' && l != ']' && l != '~')
            {
                return true;
            }
            return false;
        }
        public static Boolean check2(char l1, char l2)
        {
            if ((l1 == '-' && 2 == '>') || (l1 == '&' && l2 == '&') || (l1 == '|' && l2 == '|'))
            {
                return true;
            }
            if ((l1 == '=' && l2 == '=') || (l1== '!' && l2 == '=') || (l1 == '<' && l2 == '=') || (l1 == '>' && l2 == '='))
            {
                return true;
            }
                return false;
        }
        public enum State
        {
            A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z,
            AA, AB, AC, AD, AE, AF, AG, AH, AI, AJ, AK, AL, AM, AN, AO, AP, AQ,
            AR, AS, AT, AU, AV, AW, AX, AY, AZ, BA, BB, BC, BD, BE, BF, BG, BH,
            BI, BJ, BK, BL, BM, BN, BO, BP, BQ, BR, BS, BT, BU, BV, BW, BX, BY, BZ,
            CA, CB, CC, CD, CE, CF, CG, CH, CI, CJ, CK, CL, CM, CN, CO, CP, CQ, CR
        }

        static readonly Dictionary<string, string> keywords = new Dictionary<string, string>()
        {
            {"If", "Condition" }, {"Else", "Condition"}, {"Iow", "Integer"}, {"SIow", "SInteger"}, {"Chlo", "Character"}, {"Chain", "String"},
            { "Iowf", "Float"}, {"SIowf", "SFloat" }, {"Worthless", "Void"}, {"Loopwhen", "Loop"}, {"Iteratewhen", "Loop"}, {"Turnback", "Return"},
            { "Stop", "Break"}, { "Loli", "Struct"}, {"+", "Arithmetic Operation" }, {"-", "Arithmetic Operation"}, {"*", "Arithmetic Operation"},
            { "/", "Arithmetic Operation"}, { "&&", "Logic operators"}, {"||", "Logic operators"}, { "~", "Logic operators"}, {"==", "relational operators" },
            { "<", "relational operators"}, {">", "relational operators"}, { "!=", "relational operators"}, {"<=", "relational operators"},
            { ">=", "relational operators"}, { "=", "Assignment operator"}, { "->", "Access Operator"}, {"{", "Braces"}, { "}", "Braces"},
            { "[", "Braces"}, { "]", "Braces"}, { "'", "Quotation Mark"}, { "\"", "Quotation Mark"}, { "\\d+", "Constant"}, { "Include", "Inclusion"},
            {"(", "Braces"}, { ")", "Braces"}, { ";", "semicolon"}
        };
        static readonly string chars = "!\"#&'-/<=>@BCDEILPSTW[\\]abcdefhiklnoprstuw{}~";
        static readonly int[] charIdxLookup = InitCharIdxLookup();
        static readonly int[,] tranTable = InitTranTable();

        static int[] InitCharIdxLookup()
        {
            int[] lookup = new int[256];
            for (int i = 0; i < 256; i++) lookup[i] = -1;
            for (int i = 0; i < chars.Length; i++)
            {
                lookup[chars[i]] = i;
            }
            return lookup;
        }

        static int[,] InitTranTable()
        {
            int[,] table = new int[95, 45];
            for (int x = 0; x < 95; x++)
            {
                for (int y = 0; y < 45; y++)
                {
                    table[x, y] = -1;
                }
            }

            table[(int)State.A, 0] = (int)State.B;
            table[(int)State.A, 1] = (int)State.C;
            table[(int)State.A, 2] = (int)State.D;
            table[(int)State.A, 3] = (int)State.E;
            table[(int)State.A, 4] = (int)State.F;
            table[(int)State.A, 5] = (int)State.G;
            table[(int)State.A, 6] = (int)State.H;
            table[(int)State.A, 7] = (int)State.I;
            table[(int)State.A, 8] = (int)State.J;
            table[(int)State.A, 9] = (int)State.K;
            table[(int)State.A, 10] = (int)State.L;
            table[(int)State.A, 11] = (int)State.M;
            table[(int)State.A, 12] = (int)State.N;
            table[(int)State.A, 13] = (int)State.O;
            table[(int)State.A, 14] = (int)State.P;
            table[(int)State.A, 15] = (int)State.Q;
            table[(int)State.A, 16] = (int)State.R;
            table[(int)State.A, 17] = (int)State.S;
            table[(int)State.A, 18] = (int)State.T;
            table[(int)State.A, 19] = (int)State.U;
            table[(int)State.A, 20] = (int)State.V;
            table[(int)State.A, 21] = (int)State.W;
            table[(int)State.A, 22] = (int)State.X;
            table[(int)State.A, 23] = (int)State.Y;
            table[(int)State.A, 42] = (int)State.Z;
            table[(int)State.A, 43] = (int)State.AA;
            table[(int)State.A, 44] = (int)State.AB;

            table[(int)State.B, 8] = (int)State.AC;
            table[(int)State.E, 3] = (int)State.AD;
            table[(int)State.G, 9] = (int)State.AE;
            table[(int)State.I, 8] = (int)State.AF;
            table[(int)State.J, 8] = (int)State.AG;
            table[(int)State.K, 8] = (int)State.AH;
            table[(int)State.N, 30] = (int)State.AI;
            table[(int)State.O, 13] = (int)State.AJ;
            table[(int)State.P, 33] = (int)State.AK;
            table[(int)State.Q, 29] = (int)State.AL;
            table[(int)State.Q, 34] = (int)State.AM;
            table[(int)State.Q, 35] = (int)State.AN;
            table[(int)State.Q, 39] = (int)State.AO;
            table[(int)State.R, 35] = (int)State.AP;
            table[(int)State.T, 15] = (int)State.AQ;
            table[(int)State.T, 39] = (int)State.AR;
            table[(int)State.U, 40] = (int)State.AS;
            table[(int)State.V, 35] = (int)State.AT;
            table[(int)State.X, 22] = (int)State.AU;
            table[(int)State.AI, 24] = (int)State.AV;
            table[(int)State.AI, 33] = (int)State.AW;
            table[(int)State.AJ, 13] = (int)State.AJ;
            table[(int)State.AJ, 38] = (int)State.AX;
            table[(int)State.AM, 26] = (int)State.AY;

            table[(int)State.AN, 41] = (int)State.AZ;
            table[(int)State.AO, 28] = (int)State.BA;
            table[(int)State.AP, 33] = (int)State.BB;
            table[(int)State.AP, 35] = (int)State.BC;
            table[(int)State.AQ, 35] = (int)State.BD;
            table[(int)State.AR, 35] = (int)State.BE;
            table[(int)State.AS, 37] = (int)State.BF;
            table[(int)State.AT, 37] = (int)State.BG;
            table[(int)State.AV, 31] = (int)State.BH;
            table[(int)State.AW, 35] = (int)State.BI;
            table[(int)State.AX, 28] = (int)State.BJ;
            table[(int)State.AY, 33] = (int)State.BK;
            table[(int)State.AZ, 29] = (int)State.BL;
            table[(int)State.BA, 37] = (int)State.BM;
            table[(int)State.BB, 31] = (int)State.BN;
            table[(int)State.BC, 36] = (int)State.BO;
            table[(int)State.BD, 41] = (int)State.BP;
            table[(int)State.BE, 36] = (int)State.BQ;
            table[(int)State.BF, 34] = (int)State.BR;
            table[(int)State.BG, 39] = (int)State.BS;
            table[(int)State.BH, 34] = (int)State.BT;
            table[(int)State.BK, 40] = (int)State.BU;
            table[(int)State.BM, 24] = (int)State.BV;
            table[(int)State.BO, 41] = (int)State.BW;

            table[(int)State.BP, 29] = (int)State.BX;
            table[(int)State.BR, 25] = (int)State.BY;
            table[(int)State.BS, 30] = (int)State.BZ;
            table[(int)State.BU, 27] = (int)State.CA;
            table[(int)State.BV, 39] = (int)State.CB;
            table[(int)State.BW, 30] = (int)State.CC;
            table[(int)State.BY, 24] = (int)State.CD;
            table[(int)State.BZ, 33] = (int)State.CE;
            table[(int)State.CA, 28] = (int)State.CF;
            table[(int)State.CB, 28] = (int)State.CG;
            table[(int)State.CC, 28] = (int)State.CH;
            table[(int)State.CD, 26] = (int)State.CI;
            table[(int)State.CE, 28] = (int)State.CJ;
            table[(int)State.CG, 41] = (int)State.CK;
            table[(int)State.CH, 34] = (int)State.CL;
            table[(int)State.CI, 32] = (int)State.CM;
            table[(int)State.CJ, 38] = (int)State.CN;
            table[(int)State.CK, 30] = (int)State.CO;
            table[(int)State.CN, 38] = (int)State.CP;
            table[(int)State.CO, 28] = (int)State.CQ;
            table[(int)State.CQ, 34] = (int)State.CR;
            return table;
        }

        static void Main(string[] args)
        {
            Boolean b = false;
            int state = 0;
            string word = "";
            string line;
            StreamReader file = null;

            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "code.txt");
                if (!File.Exists(path)) path = "code.txt";
                file = new StreamReader(path);
                for (int y = 1; (line = file.ReadLine()) != null; y++)
                {
                    for (int i = 0; i < line.Length; i++)
                    {
                        if (line[i] != ' ')
                        {
                            if (!char.IsPunctuation(line[i]) && check1(line[i]))
                            {
                                //0
                                char c = line[i];
                                int charIdx = (c < 256) ? charIdxLookup[c] : -1;
                                if (state != -1 && charIdx != -1)
                                {
                                    int nextState = tranTable[state, charIdx];
                                    if (nextState == -1)
                                    {
                                        word += c;
                                        continue;
                                    }
                                    else
                                    {
                                        state = nextState;
                                        word += c;
                                    }
                                }
                                else
                                {
                                    word += c;
                                    continue;
                                }
                            }

                            else
                            {
                                if(line[i] == '_')
                                {
                                    word += line[i];
                                    continue;
                                }
                                if (word != "")
                                {
                                    if (keywords.ContainsKey(word))
                                    {
                                        func1(word, y, keywords);
                                    }
                                    else
                                    {
                                        func2(word, y);
                                        state = 0;
                                    }
                                    word = "";
                                    if (i != line.Length - 1)
                                    {
                                        if (check2(line[i], line[i + 1]))
                                        {
                                            word += line[i];
                                            word += line[i + 1];
                                            i += 1;
                                            if (keywords.ContainsKey(word))
                                            {
                                                func1(word, y, keywords);

                                            }
                                            else
                                            {
                                                func2(word, y);
                                                state = 0;
                                            }
                                            word = "";
                                            continue;
                                        }
                                        
                                    }
                                    
                                    word = "" + line[i];
                                    if (keywords.ContainsKey(word))
                                    {
                                        func1(word, y, keywords);

                                    }
                                    else
                                    {
                                        func2(word, y);
                                        state = 0;
                                    }
                                    if (line[i] == ';')
                                    {
                                        y+=1;
                                    }
                                    word = "";
                                }
                                else
                                {
                                    if (i != line.Length - 1)
                                    {
                                        if (check2(line[i], line[i+1]))
                                        {
                                            word += line[i];
                                            word += line[i + 1];
                                            i += 1;
                                            if (keywords.ContainsKey(word))
                                            {
                                                func1(word, y, keywords);

                                            }
                                            else
                                            {
                                                func2(word, y);
                                                state = 0;
                                            }
                                            word = "";
                                            continue;
                                        }
                                    }
                                    word += line[i];
                                    if (keywords.ContainsKey(word))
                                    {
                                        func1(word, y, keywords);

                                    }
                                    else
                                    {
                                        func2(word, y);
                                        state = 0;
                                    }
                                    word = "";
                                }
                            }
                        }
                        else
                        {
                            if (word != "")
                            {
                                if (keywords.ContainsKey(word))
                                {
                                    func1(word, y, keywords);

                                }
                                else
                                {
                                    func2(word, y);
                                    state = 0;
                                }
                            }
                            word = "";
                        }
                    }
                    if (word != "")
                    {
                        if (keywords.ContainsKey(word))
                        {
                            func1(word, y, keywords);

                        }
                        else
                        {
                            func2(word, y);
                            state = 0;
                        }
                    }
                }
            }
            finally
            {
                if (file != null)
                    file.Close();
            }
            Console.WriteLine("\nTotal NO of errors: "+error+"\n");
            Console.ReadLine();
        }

    }
}
