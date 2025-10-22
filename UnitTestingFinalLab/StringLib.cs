using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestingFinalLab;

public static class StringLib {

    public static string ToUpper(string str) {
        char[] chars = str.ToCharArray();
        foreach(var c in chars) {
            if(c >= 'a' && c <= 'z') {
                str = str.Replace(c, (char)(c - 32));
            }
        }
        return str.ToString();
    }

    public static string ToLower(string str) {
        char[] chars = str.ToCharArray();
        foreach(var c in chars) {
            if(c >= 'A' && c <= 'Z') {
                str = str.Replace(c, (char)(c + 32));
            }
        }
        return str.ToString();
    }

    public static string Reverse(string str) {
        char[] charArray = str.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    public static int Count(string str) {
        int count = 0;
        foreach(var c in str.ToCharArray()) {
            count++;
        }
        return count;
    }

    public static string Trim(string str) {
        str = TrimLeft(str);
        str = TrimRight(str);
        return str;
    }

    public static string TrimLeft(string str) {
        for(int i = 0; i < str.Length;) {
            if(str.Substring(i, 1) == " ")
                str = str.Substring(1);
            else
                break;
        }
        return str;
    }

    public static string TrimRight(string str) {
        for(int i = str.Length - 1; i >= 0; i--) {
            if(str.Substring(i, 1) == " ")
                str = str.Remove(i);
            else
                break;
        }
        return str;
    }
}
