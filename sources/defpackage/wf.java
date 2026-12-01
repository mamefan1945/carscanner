package defpackage;

import android.os.Bundle;
import androidx.navigation.NavType;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wf extends NavType {
    public final /* synthetic */ byte b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ wf(byte b, boolean z) {
        super(z);
        this.b = b;
    }

    public static float[] b(String str) {
        str.getClass();
        return new float[]{NavType.FloatType.parseValue(str).floatValue()};
    }

    public static int[] c(String str) {
        str.getClass();
        return new int[]{NavType.IntType.parseValue(str).intValue()};
    }

    public static long[] d(String str) {
        str.getClass();
        return new long[]{NavType.LongType.parseValue(str).longValue()};
    }

    public static boolean[] e(String str) {
        str.getClass();
        return new boolean[]{NavType.BoolType.parseValue(str).booleanValue()};
    }

    @Override // androidx.navigation.NavType
    public final void a(Bundle bundle, String str, Object obj) {
        int i = 0;
        switch (this.b) {
            case 0:
                boolean[] zArr = (boolean[]) obj;
                str.getClass();
                if (zArr == null) {
                    bundle.putString(str, null);
                } else {
                    bundle.putBooleanArray(str, zArr);
                }
                break;
            case 1:
                List list = (List) obj;
                str.getClass();
                if (list == null) {
                    bundle.putString(str, null);
                } else {
                    bundle.putBooleanArray(str, uo.U(list));
                }
                break;
            case 2:
                float[] fArr = (float[]) obj;
                str.getClass();
                if (fArr == null) {
                    bundle.putString(str, null);
                } else {
                    bundle.putFloatArray(str, fArr);
                }
                break;
            case 3:
                List list2 = (List) obj;
                str.getClass();
                if (list2 == null) {
                    bundle.putString(str, null);
                } else {
                    float[] fArr2 = new float[list2.size()];
                    Iterator it = list2.iterator();
                    while (it.hasNext()) {
                        fArr2[i] = ((Number) it.next()).floatValue();
                        i++;
                    }
                    bundle.putFloatArray(str, fArr2);
                }
                break;
            case 4:
                int[] iArr = (int[]) obj;
                str.getClass();
                if (iArr == null) {
                    bundle.putString(str, null);
                } else {
                    bundle.putIntArray(str, iArr);
                }
                break;
            case 5:
                List list3 = (List) obj;
                str.getClass();
                if (list3 != null) {
                    bundle.putIntArray(str, uo.W(list3));
                }
                break;
            case 6:
                long[] jArr = (long[]) obj;
                str.getClass();
                if (jArr == null) {
                    bundle.putString(str, null);
                } else {
                    bundle.putLongArray(str, jArr);
                }
                break;
            case 7:
                List list4 = (List) obj;
                str.getClass();
                if (list4 == null) {
                    bundle.putString(str, null);
                } else {
                    long[] jArr2 = new long[list4.size()];
                    Iterator it2 = list4.iterator();
                    while (it2.hasNext()) {
                        jArr2[i] = ((Number) it2.next()).longValue();
                        i++;
                    }
                    bundle.putLongArray(str, jArr2);
                }
                break;
            case 8:
                String[] strArr = (String[]) obj;
                str.getClass();
                if (strArr == null) {
                    bundle.putString(str, null);
                } else {
                    bundle.putStringArray(str, strArr);
                }
                break;
            default:
                List list5 = (List) obj;
                str.getClass();
                if (list5 == null) {
                    bundle.putString(str, null);
                } else {
                    String[] strArr2 = (String[]) list5.toArray(new String[0]);
                    strArr2.getClass();
                    bundle.putStringArray(str, strArr2);
                }
                break;
        }
    }

    @Override // androidx.navigation.NavType
    public final Object get(Bundle bundle, String str) {
        switch (this.b) {
            case 0:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                boolean[] booleanArray = bundle.getBooleanArray(str);
                if (booleanArray != null) {
                    return booleanArray;
                }
                pw2.g(str);
                throw null;
            case 1:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                boolean[] booleanArray2 = bundle.getBooleanArray(str);
                if (booleanArray2 != null) {
                    return nb.K(booleanArray2);
                }
                pw2.g(str);
                throw null;
            case 2:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                float[] floatArray = bundle.getFloatArray(str);
                if (floatArray != null) {
                    return floatArray;
                }
                pw2.g(str);
                throw null;
            case 3:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                float[] floatArray2 = bundle.getFloatArray(str);
                if (floatArray2 != null) {
                    return nb.H(floatArray2);
                }
                pw2.g(str);
                throw null;
            case 4:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                int[] intArray = bundle.getIntArray(str);
                if (intArray != null) {
                    return intArray;
                }
                pw2.g(str);
                throw null;
            case 5:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                int[] intArray2 = bundle.getIntArray(str);
                if (intArray2 == null) {
                    pw2.g(str);
                    throw null;
                }
                int length = intArray2.length;
                if (length == 0) {
                    return y40.INSTANCE;
                }
                if (length == 1) {
                    return vo.h(Integer.valueOf(intArray2[0]));
                }
                ArrayList arrayList = new ArrayList(intArray2.length);
                for (int i : intArray2) {
                    arrayList.add(Integer.valueOf(i));
                }
                return arrayList;
            case 6:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                long[] longArray = bundle.getLongArray(str);
                if (longArray != null) {
                    return longArray;
                }
                pw2.g(str);
                throw null;
            case 7:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                long[] longArray2 = bundle.getLongArray(str);
                if (longArray2 != null) {
                    return nb.I(longArray2);
                }
                pw2.g(str);
                throw null;
            case 8:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                String[] stringArray = bundle.getStringArray(str);
                if (stringArray != null) {
                    return stringArray;
                }
                pw2.g(str);
                throw null;
            default:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                String[] stringArray2 = bundle.getStringArray(str);
                if (stringArray2 != null) {
                    return nb.J(stringArray2);
                }
                pw2.g(str);
                throw null;
        }
    }

    @Override // androidx.navigation.NavType
    public final String getName() {
        switch (this.b) {
            case 0:
                return "boolean[]";
            case 1:
                return "List<Boolean>";
            case 2:
                return "float[]";
            case 3:
                return "List<Float>";
            case 4:
                return "integer[]";
            case 5:
                return "List<Int>";
            case 6:
                return "long[]";
            case 7:
                return "List<Long>";
            case 8:
                return "string[]";
            default:
                return "List<String>";
        }
    }

    @Override // androidx.navigation.NavType
    public final Object parseValue(String str, Object obj) {
        switch (this.b) {
            case 0:
                boolean[] zArr = (boolean[]) obj;
                str.getClass();
                if (zArr == null) {
                    return e(str);
                }
                boolean[] zArrE = e(str);
                int length = zArr.length;
                boolean[] zArrCopyOf = Arrays.copyOf(zArr, length + 1);
                System.arraycopy(zArrE, 0, zArrCopyOf, length, 1);
                return zArrCopyOf;
            case 1:
                List list = (List) obj;
                str.getClass();
                return list != null ? uo.P(vo.h(NavType.BoolType.parseValue(str)), list) : vo.h(NavType.BoolType.parseValue(str));
            case 2:
                float[] fArr = (float[]) obj;
                str.getClass();
                if (fArr == null) {
                    return b(str);
                }
                float[] fArrB = b(str);
                int length2 = fArr.length;
                float[] fArrCopyOf = Arrays.copyOf(fArr, length2 + 1);
                System.arraycopy(fArrB, 0, fArrCopyOf, length2, 1);
                return fArrCopyOf;
            case 3:
                List list2 = (List) obj;
                str.getClass();
                return list2 != null ? uo.P(vo.h(NavType.FloatType.parseValue(str)), list2) : vo.h(NavType.FloatType.parseValue(str));
            case 4:
                int[] iArr = (int[]) obj;
                str.getClass();
                if (iArr == null) {
                    return c(str);
                }
                int[] iArrC = c(str);
                int length3 = iArr.length;
                int[] iArrCopyOf = Arrays.copyOf(iArr, length3 + 1);
                System.arraycopy(iArrC, 0, iArrCopyOf, length3, 1);
                return iArrCopyOf;
            case 5:
                List list3 = (List) obj;
                str.getClass();
                return list3 != null ? uo.P(vo.h(NavType.IntType.parseValue(str)), list3) : vo.h(NavType.IntType.parseValue(str));
            case 6:
                long[] jArr = (long[]) obj;
                str.getClass();
                if (jArr == null) {
                    return d(str);
                }
                long[] jArrD = d(str);
                int length4 = jArr.length;
                long[] jArrCopyOf = Arrays.copyOf(jArr, length4 + 1);
                System.arraycopy(jArrD, 0, jArrCopyOf, length4, 1);
                return jArrCopyOf;
            case 7:
                List list4 = (List) obj;
                str.getClass();
                return list4 != null ? uo.P(vo.h(NavType.LongType.parseValue(str)), list4) : vo.h(NavType.LongType.parseValue(str));
            case 8:
                String[] strArr = (String[]) obj;
                str.getClass();
                if (strArr == null) {
                    return new String[]{str};
                }
                String[] strArr2 = {str};
                int length5 = strArr.length;
                Object[] objArrCopyOf = Arrays.copyOf(strArr, length5 + 1);
                System.arraycopy(strArr2, 0, objArrCopyOf, length5, 1);
                return (String[]) objArrCopyOf;
            default:
                List list5 = (List) obj;
                str.getClass();
                return list5 != null ? uo.P(vo.h(str), list5) : vo.h(str);
        }
    }

    @Override // androidx.navigation.NavType
    public final boolean valueEquals(Object obj, Object obj2) {
        Boolean[] boolArr;
        Float[] fArr;
        Integer[] numArr;
        Long[] lArr;
        int i = 0;
        Object[] objArr = null;
        switch (this.b) {
            case 0:
                boolean[] zArr = (boolean[]) obj;
                boolean[] zArr2 = (boolean[]) obj2;
                if (zArr != null) {
                    boolArr = new Boolean[zArr.length];
                    int length = zArr.length;
                    for (int i2 = 0; i2 < length; i2++) {
                        boolArr[i2] = Boolean.valueOf(zArr[i2]);
                    }
                } else {
                    boolArr = null;
                }
                if (zArr2 != null) {
                    objArr = new Boolean[zArr2.length];
                    int length2 = zArr2.length;
                    while (i < length2) {
                        objArr[i] = Boolean.valueOf(zArr2[i]);
                        i++;
                    }
                }
                return nb.x(boolArr, objArr);
            case 1:
                List list = (List) obj;
                List list2 = (List) obj2;
                return nb.x(list != null ? (Boolean[]) list.toArray(new Boolean[0]) : null, list2 != null ? (Boolean[]) list2.toArray(new Boolean[0]) : null);
            case 2:
                float[] fArr2 = (float[]) obj;
                float[] fArr3 = (float[]) obj2;
                if (fArr2 != null) {
                    fArr = new Float[fArr2.length];
                    int length3 = fArr2.length;
                    for (int i3 = 0; i3 < length3; i3++) {
                        fArr[i3] = Float.valueOf(fArr2[i3]);
                    }
                } else {
                    fArr = null;
                }
                if (fArr3 != null) {
                    objArr = new Float[fArr3.length];
                    int length4 = fArr3.length;
                    while (i < length4) {
                        objArr[i] = Float.valueOf(fArr3[i]);
                        i++;
                    }
                }
                return nb.x(fArr, objArr);
            case 3:
                List list3 = (List) obj;
                List list4 = (List) obj2;
                return nb.x(list3 != null ? (Float[]) list3.toArray(new Float[0]) : null, list4 != null ? (Float[]) list4.toArray(new Float[0]) : null);
            case 4:
                int[] iArr = (int[]) obj;
                int[] iArr2 = (int[]) obj2;
                if (iArr != null) {
                    numArr = new Integer[iArr.length];
                    int length5 = iArr.length;
                    for (int i4 = 0; i4 < length5; i4++) {
                        numArr[i4] = Integer.valueOf(iArr[i4]);
                    }
                } else {
                    numArr = null;
                }
                if (iArr2 != null) {
                    objArr = new Integer[iArr2.length];
                    int length6 = iArr2.length;
                    while (i < length6) {
                        objArr[i] = Integer.valueOf(iArr2[i]);
                        i++;
                    }
                }
                return nb.x(numArr, objArr);
            case 5:
                List list5 = (List) obj;
                List list6 = (List) obj2;
                return nb.x(list5 != null ? (Integer[]) list5.toArray(new Integer[0]) : null, list6 != null ? (Integer[]) list6.toArray(new Integer[0]) : null);
            case 6:
                long[] jArr = (long[]) obj;
                long[] jArr2 = (long[]) obj2;
                if (jArr != null) {
                    lArr = new Long[jArr.length];
                    int length7 = jArr.length;
                    for (int i5 = 0; i5 < length7; i5++) {
                        lArr[i5] = Long.valueOf(jArr[i5]);
                    }
                } else {
                    lArr = null;
                }
                if (jArr2 != null) {
                    objArr = new Long[jArr2.length];
                    int length8 = jArr2.length;
                    while (i < length8) {
                        objArr[i] = Long.valueOf(jArr2[i]);
                        i++;
                    }
                }
                return nb.x(lArr, objArr);
            case 7:
                List list7 = (List) obj;
                List list8 = (List) obj2;
                return nb.x(list7 != null ? (Long[]) list7.toArray(new Long[0]) : null, list8 != null ? (Long[]) list8.toArray(new Long[0]) : null);
            case 8:
                return nb.x((String[]) obj, (String[]) obj2);
            default:
                List list9 = (List) obj;
                List list10 = (List) obj2;
                return nb.x(list9 != null ? (String[]) list9.toArray(new String[0]) : null, list10 != null ? (String[]) list10.toArray(new String[0]) : null);
        }
    }

    @Override // androidx.navigation.NavType
    public final Object parseValue(String str) {
        switch (this.b) {
            case 0:
                return e(str);
            case 1:
                str.getClass();
                return vo.h(NavType.BoolType.parseValue(str));
            case 2:
                return b(str);
            case 3:
                str.getClass();
                return vo.h(NavType.FloatType.parseValue(str));
            case 4:
                return c(str);
            case 5:
                str.getClass();
                return vo.h(NavType.IntType.parseValue(str));
            case 6:
                return d(str);
            case 7:
                str.getClass();
                return vo.h(NavType.LongType.parseValue(str));
            case 8:
                str.getClass();
                return new String[]{str};
            default:
                str.getClass();
                return vo.h(str);
        }
    }
}
