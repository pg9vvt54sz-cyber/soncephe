using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SonCephe.Map
{
    /// <summary>
    /// Küçük JSON okuyucu (harita düzeni, bina/prop meta verisi). JsonUtility iç içe dizileri okuyamadığı için kullanılır.
    /// Nesne → Dictionary&lt;string, object&gt;, dizi → List&lt;object&gt;, sayı → double.
    /// </summary>
    public static class SCJson
    {
        public static object Parse(string s)
        {
            int i = 0;
            var v = Value(s, ref i);
            return v;
        }

        static void Ws(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
        }

        static object Value(string s, ref int i)
        {
            Ws(s, ref i);
            if (i >= s.Length) throw new FormatException("JSON beklenmedik son");
            char c = s[i];
            switch (c)
            {
                case '{': return Obj(s, ref i);
                case '[': return Arr(s, ref i);
                case '"': return Str(s, ref i);
                case 't': i += 4; return true;
                case 'f': i += 5; return false;
                case 'n': i += 4; return null;
                default: return Num(s, ref i);
            }
        }

        static Dictionary<string, object> Obj(string s, ref int i)
        {
            var d = new Dictionary<string, object>();
            i++;
            Ws(s, ref i);
            if (s[i] == '}') { i++; return d; }
            while (true)
            {
                Ws(s, ref i);
                string k = Str(s, ref i);
                Ws(s, ref i);
                i++; // ':'
                d[k] = Value(s, ref i);
                Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                i++; // '}'
                return d;
            }
        }

        static List<object> Arr(string s, ref int i)
        {
            var l = new List<object>();
            i++;
            Ws(s, ref i);
            if (s[i] == ']') { i++; return l; }
            while (true)
            {
                l.Add(Value(s, ref i));
                Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                i++; // ']'
                return l;
            }
        }

        static string Str(string s, ref int i)
        {
            var sb = new StringBuilder();
            i++;
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') break;
                if (c == '\\')
                {
                    char e = s[i++];
                    switch (e)
                    {
                        case 'n': sb.Append('\n'); break;
                        case 't': sb.Append('\t'); break;
                        case 'r': sb.Append('\r'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'u': sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber)); i += 4; break;
                        default: sb.Append(e); break;
                    }
                }
                else sb.Append(c);
            }
            return sb.ToString();
        }

        static object Num(string s, ref int i)
        {
            int st = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            return double.Parse(s.Substring(st, i - st), CultureInfo.InvariantCulture);
        }

        // ---- yardımcılar
        public static Dictionary<string, object> O(object o) => o as Dictionary<string, object>;
        public static List<object> L(object o) => o as List<object> ?? new List<object>();
        public static float F(object o, float def = 0f) => o == null ? def : Convert.ToSingle(o, CultureInfo.InvariantCulture);
        public static int I(object o, int def = 0) => o == null ? def : Convert.ToInt32(o, CultureInfo.InvariantCulture);
        public static string S(object o, string def = "") => o == null ? def : o.ToString();
        public static bool B(object o, bool def = false) => o is bool b ? b : def;

        public static object Get(Dictionary<string, object> d, string k)
        {
            return d != null && d.TryGetValue(k, out var v) ? v : null;
        }

        public static UnityEngine.Vector3 V3(object o)
        {
            var l = L(o);
            return l.Count >= 3 ? new UnityEngine.Vector3(F(l[0]), F(l[1]), F(l[2])) : UnityEngine.Vector3.zero;
        }

        public static UnityEngine.Vector2 V2(object o)
        {
            var l = L(o);
            return l.Count >= 2 ? new UnityEngine.Vector2(F(l[0]), F(l[1])) : UnityEngine.Vector2.zero;
        }
    }
}
