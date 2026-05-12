using MathNet.Numerics.Distributions;
using System.Runtime.InteropServices;
(int N, double C, double b) GetStat(int len)
{
    int N = 1; 
    uint M = 1U << len;
    double C, b;
    double t = 2.326347874;
    while (true)
    {
        C = N * 0.25 + t * Math.Sqrt(N * 0.1875);
        b = 1 - Normal.CDF(0, 1, (N * 0.5 - C) / Math.Sqrt(N * 0.25));
        if (b * M < 1)
        {
            return (N, C, b);
        }
        N++;
    }
}
(int N, double C, double b) D1 = GetStat(30);
(int N, double C, double b) D2 = GetStat(31);
Console.WriteLine($"Для L1: N = {D1.N}; C = {D1.C}; b = {D1.b}.");
Console.WriteLine($"Для L2: N = {D2.N}; C = {D2.C}; b = {D2.b}.");
bool[] z = ReadZ();
List<uint> CL1 = GetCandidates(30, D1.C);
Console.WriteLine($"Кількість кандидатів для L1: {CL1.Count}");
List<uint> CL2 = GetCandidates(31, D2.C);
Console.WriteLine($"Кількість кандидатів для L2: {CL2.Count}");
(uint L1, uint L2, uint L3) K = GetL3(CL1, CL2);
Console.WriteLine($"L1: {Convert.ToString(K.L1, 2).PadLeft(30, '0')}");
Console.WriteLine($"L2: {Convert.ToString(K.L2, 2).PadLeft(31, '0')}");
Console.WriteLine($"L3: {Convert.ToString(K.L3, 2).PadLeft(32, '0')}");
Console.WriteLine($"Перевірка ключа: {correct_key(K.L1, K.L2, K.L3, z)}");

bool[] ReadZ()
{
    string text = File.ReadAllText("input.txt");
    List<bool> res = new List<bool>();
    foreach (var item in text)
    {
        if (item == '0' || item == '1')
        {
            res.Add(item == '1');
        }
    }
    return res.ToArray();
}
bool CheckR(uint s, int len)
{
    int R = 0;
    if (len == 30)
    {
        for (int i = 0; i < D1.N; i++)
        {
            if (NextL1(ref s) != z[i])
            {
                R++;
                if (R > D1.C)
                {
                    return false;
                }
            }
        }
        return R < D1.C;
    }
    else
    {
        for (int i = 0; i < D2.N; i++)
        {
            if (NextL2(ref s) != z[i])
            {
                R++;
                if (R > D2.C)
                {
                    return false;
                }
            }
        }
        return R < D2.C;
    }
}
List<uint> GetCandidates(int len, double C)
{
    List<uint> results = new List<uint>();
    long max = 1L << len;
    Parallel.For(1L, max, i =>
    {
        if (CheckR((uint)i, len))
        {
            results.Add((uint)i);
        }
    });
    return results;
}

(uint, uint, uint) GetL3(List<uint> CL1, List<uint> CL2)
{
    uint L3 = 0;
    foreach (uint L1 in CL1)
    {
        foreach (uint L2 in CL2)
        {
            if (find_L3(L1, L2, z, ref L3))
            {
                return (L1, L2, L3);
            }
        }
    }
    return (0, 0, 0);
}


bool NextL1(ref uint s)
{
    bool bit = (s & 1) != 0;
    L1(ref s);
    return bit;
}

bool NextL2(ref uint s)
{
    bool bit = (s & 1) != 0;
    L2(ref s);
    return bit;
}

bool NextL3(ref uint s)
{
    bool bit = (s & 1) != 0;
    L3(ref s);
    return bit;
}

[DllImport("Geffe.dll")]
[SuppressGCTransition]
static extern void L1(ref uint n);

[DllImport("Geffe.dll")]
[SuppressGCTransition]
static extern void L2(ref uint n);

[DllImport("Geffe.dll")]
[SuppressGCTransition]
static extern void L3(ref uint n);

[DllImport("Geffe.dll", CallingConvention = CallingConvention.Cdecl)]
[return: MarshalAs(UnmanagedType.I1)]
static extern bool find_L3(uint L1_val, uint L2_val, [In, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I1, SizeConst = 2048)] bool[] z, ref uint found_L3);

[DllImport("Geffe.dll", CallingConvention = CallingConvention.Cdecl)]
[return: MarshalAs(UnmanagedType.I1)]
static extern bool correct_key(uint L1_val, uint L2_val, uint L3_val, [In, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I1, SizeConst = 2048)] bool[] z);