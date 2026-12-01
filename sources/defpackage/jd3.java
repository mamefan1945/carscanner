package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jd3 {
    public static final jd3 f = new jd3(0, new int[0], new Object[0], false);
    public int a;
    public int[] b;
    public Object[] c;
    public int d = -1;
    public boolean e;

    public jd3(int i, int[] iArr, Object[] objArr, boolean z) {
        this.a = i;
        this.b = iArr;
        this.c = objArr;
        this.e = z;
    }

    public static jd3 b() {
        return new jd3(0, new int[8], new Object[8], true);
    }

    public final int a() {
        int iC;
        int iA;
        int iC2;
        int i = this.d;
        if (i != -1) {
            return i;
        }
        int iB = 0;
        for (int i2 = 0; i2 < this.a; i2++) {
            int i3 = this.b[i2];
            int i4 = i3 >>> 3;
            int i5 = i3 & 7;
            if (i5 != 0) {
                if (i5 != 1) {
                    if (i5 == 2) {
                        int i6 = i4 << 3;
                        f83 f83Var = (f83) this.c[i2];
                        int iC3 = y83.c(i6);
                        int iG = f83Var.g();
                        iB = kr2.b(iG, iG, iC3, iB);
                    } else if (i5 == 3) {
                        int iC4 = y83.c(i4 << 3);
                        iC = iC4 + iC4;
                        iA = ((jd3) this.c[i2]).a();
                    } else {
                        if (i5 != 5) {
                            throw new IllegalStateException(new gb3());
                        }
                        ((Integer) this.c[i2]).getClass();
                        iC2 = y83.c(i4 << 3) + 4;
                    }
                } else {
                    ((Long) this.c[i2]).getClass();
                    iC2 = y83.c(i4 << 3) + 8;
                }
                iB = iC2 + iB;
            } else {
                int i7 = i4 << 3;
                long jLongValue = ((Long) this.c[i2]).longValue();
                iC = y83.c(i7);
                iA = y83.a(jLongValue);
            }
            iB = iA + iC + iB;
        }
        this.d = iB;
        return iB;
    }

    public final void c(int i, Object obj) {
        if (!this.e) {
            kq0.g();
            return;
        }
        e(this.a + 1);
        int[] iArr = this.b;
        int i2 = this.a;
        iArr[i2] = i;
        this.c[i2] = obj;
        this.a = i2 + 1;
    }

    public final void d(qw2 qw2Var) throws ij1 {
        s83 s83Var = (s83) qw2Var.b;
        if (this.a != 0) {
            for (int i = 0; i < this.a; i++) {
                int i2 = this.b[i];
                Object obj = this.c[i];
                int i3 = i2 & 7;
                int i4 = i2 >>> 3;
                if (i3 == 0) {
                    s83Var.p(i4, ((Long) obj).longValue());
                } else if (i3 == 1) {
                    s83Var.h(i4, ((Long) obj).longValue());
                } else if (i3 == 2) {
                    s83Var.e(i4, (f83) obj);
                } else if (i3 == 3) {
                    s83Var.m(i4, 3);
                    ((jd3) obj).d(qw2Var);
                    s83Var.m(i4, 4);
                } else {
                    if (i3 != 5) {
                        my1.m(new gb3());
                        return;
                    }
                    s83Var.f(i4, ((Integer) obj).intValue());
                }
            }
        }
    }

    public final void e(int i) {
        int[] iArr = this.b;
        if (i > iArr.length) {
            int i2 = this.a;
            int i3 = (i2 / 2) + i2;
            if (i3 >= i) {
                i = i3;
            }
            if (i < 8) {
                i = 8;
            }
            this.b = Arrays.copyOf(iArr, i);
            this.c = Arrays.copyOf(this.c, i);
        }
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj != null && (obj instanceof jd3)) {
            jd3 jd3Var = (jd3) obj;
            int i = this.a;
            if (i == jd3Var.a) {
                int[] iArr = this.b;
                int[] iArr2 = jd3Var.b;
                for (int i2 = 0; i2 < i; i2++) {
                    if (iArr[i2] == iArr2[i2]) {
                    }
                }
                Object[] objArr = this.c;
                Object[] objArr2 = jd3Var.c;
                int i3 = this.a;
                for (int i4 = 0; i4 < i3; i4++) {
                    if (objArr[i4].equals(objArr2[i4])) {
                    }
                }
                return true;
            }
        }
        return false;
    }

    public final int hashCode() {
        int i = this.a;
        int i2 = i + 527;
        int[] iArr = this.b;
        int iHashCode = 17;
        int i3 = 17;
        for (int i4 = 0; i4 < i; i4++) {
            i3 = (i3 * 31) + iArr[i4];
        }
        int i5 = ((i2 * 31) + i3) * 31;
        Object[] objArr = this.c;
        int i6 = this.a;
        for (int i7 = 0; i7 < i6; i7++) {
            iHashCode = (iHashCode * 31) + objArr[i7].hashCode();
        }
        return i5 + iHashCode;
    }
}
