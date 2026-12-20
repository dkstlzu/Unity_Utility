using System;

namespace dkstlzu.Utility
{
    public static class EnumHelper
    {
        public static void ClapIndexOfEnum(Type enumType, int from, int to, out int startIndex, out int endIndex)
        {
            startIndex = -1;
            endIndex = -1;

            int[] intarr = (int[])Enum.GetValues(enumType);
            bool startCheck = false, endCheck = false;

            if (intarr[intarr.Length-1] < from) startCheck = true;
            if (intarr[0] > to) endCheck = true;

            if (startCheck && endCheck) return;

            for (int i = 0; i < intarr.Length; i++)
            {

                if (startCheck && endCheck) return;

                if (intarr[i] >= from && intarr[i] <= to && !startCheck)
                {
                    startIndex = i;
                    startCheck = true;
                }

                if (intarr[i] >= to && !endCheck)
                {
                    endIndex = i-1;
                    endCheck = true;
                }
            }
            if (endIndex < 0) endIndex = intarr.Length-1;
        }
        public static void ClapIndexOfEnum<EnumType>(int from, int to, out int startIndex, out int endIndex) where EnumType : Enum
        {
            ClapIndexOfEnum(typeof(EnumType), from, to, out startIndex, out endIndex);
        }

        /// <summary>
        /// 로드된 모든 어셈블리에서 enum 타입을 찾습니다. (Unity 7은 Assembly-CSharp 이름에 의존할 수 없습니다)
        /// </summary>
        public static Type GetEnumType(string enumName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType(enumName, false, true);
                if (type != null && type.IsEnum)
                {
                    return type;
                }
            }

            UnityEngine.Debug.LogWarning($"EnumHelper.GetEnumType() : {enumName} 타입을 찾을 수 없습니다. 네임스페이스를 포함한 전체 이름인지 확인하세요.");
            return null;
        }

        public static int GetFirstValue(Type type)
        {
            int[] values = (int[])Enum.GetValues(type);
            return values[0];
        }

        public static int GetIndexOf(Enum enumValue)
        {
            return Array.IndexOf(Enum.GetValues(enumValue.GetType()), enumValue);
        }
        public static int GetIndexOf(string enumValueString, Type type)
        {
            return Array.IndexOf(Enum.GetValues(type), Enum.Parse(type, enumValueString) as Enum);
        }
        public static int GetIndexOf<TEnum>(string enumValueString)
        {
            return Array.IndexOf(Enum.GetValues(typeof(TEnum)), Enum.Parse(typeof(TEnum), enumValueString) as Enum);
        }
    }
}
