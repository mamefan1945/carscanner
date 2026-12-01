package defpackage;

import java.util.ArrayList;
import java.util.List;
import java.util.NoSuchElementException;

/* JADX INFO: loaded from: classes2.dex */
public abstract class ty1 extends bz1 {
    public static final boolean A(int i, int i2, CharSequence charSequence, String str, boolean z) {
        str.getClass();
        charSequence.getClass();
        if (i >= 0 && str.length() - i2 >= 0 && i <= charSequence.length() - i2) {
            for (int i3 = 0; i3 < i2; i3++) {
                if (px2.j(str.charAt(i3), charSequence.charAt(i + i3), z)) {
                }
            }
            return true;
        }
        return false;
    }

    public static final List B(String str, CharSequence charSequence) {
        int iU = u(charSequence, str, 0, false);
        if (iU == -1) {
            return vo.h(charSequence.toString());
        }
        ArrayList arrayList = new ArrayList(10);
        int length = 0;
        do {
            arrayList.add(charSequence.subSequence(length, iU).toString());
            length = str.length() + iU;
            iU = u(charSequence, str, length, false);
        } while (iU != -1);
        arrayList.add(charSequence.subSequence(length, charSequence.length()).toString());
        return arrayList;
    }

    public static String C(String str, String str2, String str3) {
        int iV = v(0, 6, str, str2, false);
        return iV == -1 ? str3 : str.substring(str2.length() + iV, str.length());
    }

    public static String D(String str) {
        int iY = y(str, '/');
        return iY == -1 ? str : str.substring(iY + 1, str.length());
    }

    public static String E(String str) {
        int length = str.length();
        if (127 <= length) {
            length = 127;
        }
        return str.substring(0, length);
    }

    public static CharSequence F(CharSequence charSequence) {
        int length = charSequence.length() - 1;
        int i = 0;
        boolean z = false;
        while (i <= length) {
            boolean zL = px2.l(charSequence.charAt(!z ? i : length));
            if (z) {
                if (!zL) {
                    break;
                }
                length--;
            } else if (zL) {
                i++;
            } else {
                z = true;
            }
        }
        return charSequence.subSequence(i, length + 1);
    }

    public static final int u(CharSequence charSequence, String str, int i, boolean z) {
        String str2;
        boolean z2;
        boolean zRegionMatches;
        charSequence.getClass();
        str.getClass();
        if (!z && (charSequence instanceof String)) {
            return ((String) charSequence).indexOf(str, i);
        }
        int length = charSequence.length();
        if (i < 0) {
            i = 0;
        }
        int length2 = charSequence.length();
        if (length > length2) {
            length = length2;
        }
        dm0 dm0Var = new dm0(i, length, 1);
        boolean z3 = charSequence instanceof String;
        int i2 = dm0Var.c;
        int i3 = dm0Var.b;
        int i4 = dm0Var.a;
        if (z3) {
            if ((i2 > 0 && i4 <= i3) || (i2 < 0 && i3 <= i4)) {
                int i5 = i4;
                while (true) {
                    String str3 = (String) charSequence;
                    int length3 = str.length();
                    if (z) {
                        str2 = str;
                        z2 = z;
                        zRegionMatches = str2.regionMatches(z2, 0, str3, i5, length3);
                    } else {
                        zRegionMatches = str.regionMatches(0, str3, i5, length3);
                        str2 = str;
                        z2 = z;
                    }
                    if (zRegionMatches) {
                        return i5;
                    }
                    if (i5 != i3) {
                        i5 += i2;
                        str = str2;
                        z = z2;
                    }
                }
            }
        } else if ((i2 > 0 && i4 <= i3) || (i2 < 0 && i3 <= i4)) {
            while (!A(i4, str.length(), charSequence, str, z)) {
                if (i4 != i3) {
                    i4 += i2;
                }
            }
            return i4;
        }
        return -1;
    }

    public static /* synthetic */ int v(int i, int i2, CharSequence charSequence, String str, boolean z) {
        if ((i2 & 2) != 0) {
            i = 0;
        }
        if ((i2 & 4) != 0) {
            z = false;
        }
        return u(charSequence, str, i, z);
    }

    public static int w(String str, char c, int i, int i2) {
        if ((i2 & 2) != 0) {
            i = 0;
        }
        return str.indexOf(c, i);
    }

    public static boolean x(CharSequence charSequence) {
        charSequence.getClass();
        for (int i = 0; i < charSequence.length(); i++) {
            if (!px2.l(charSequence.charAt(i))) {
                return false;
            }
        }
        return true;
    }

    public static int y(CharSequence charSequence, char c) {
        int length = charSequence.length() - 1;
        if (charSequence instanceof String) {
            return ((String) charSequence).lastIndexOf(c, length);
        }
        char c2 = 0;
        char[] cArr = {c};
        if (charSequence instanceof String) {
            int length2 = cArr.length;
            if (length2 == 0) {
                throw new NoSuchElementException("Array is empty.");
            }
            if (length2 == 1) {
                c2 = cArr[0];
            } else {
                jj1.h("Array has more than one element.");
            }
            return ((String) charSequence).lastIndexOf(c2, length);
        }
        int length3 = charSequence.length() - 1;
        if (length > length3) {
            length = length3;
        }
        while (-1 < length) {
            if (px2.j(cArr[0], charSequence.charAt(length), false)) {
                return length;
            }
            length--;
        }
        return -1;
    }

    public static List z(CharSequence charSequence) {
        is0 is0Var = new is0(charSequence);
        if (!is0Var.hasNext()) {
            return y40.INSTANCE;
        }
        Object next = is0Var.next();
        if (!is0Var.hasNext()) {
            return vo.h(next);
        }
        ArrayList arrayList = new ArrayList();
        arrayList.add(next);
        while (is0Var.hasNext()) {
            arrayList.add(is0Var.next());
        }
        return arrayList;
    }
}
