package androidx.constraintlayout.core.utils;

import java.lang.reflect.Array;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GridEngine {
    public static final int HORIZONTAL = 0;
    public static final int VERTICAL = 1;
    public int a;
    public int b;
    public int c;
    public int d;
    public int e;
    public String f;
    public String g;
    public int h;
    public int i = 0;
    public boolean[][] j;
    public int[][] k;

    public GridEngine(int i, int i2, int i3) {
        this.b = i;
        this.e = i2;
        this.c = i3;
        if (i > 50) {
            this.b = 3;
        }
        if (i2 > 50) {
            this.e = 3;
        }
        g();
        int i4 = this.a;
        int i5 = this.d;
        if (i3 > i4 * i5 || i3 < 1) {
            this.c = i4 * i5;
        }
        d();
        a(false);
    }

    public static int[][] f(String str) {
        if (str == null) {
            return null;
        }
        String[] strArrSplit = str.split(",");
        int[][] iArr = (int[][]) Array.newInstance((Class<?>) Integer.TYPE, strArrSplit.length, 3);
        for (int i = 0; i < strArrSplit.length; i++) {
            String[] strArrSplit2 = strArrSplit[i].trim().split(":");
            String[] strArrSplit3 = strArrSplit2[1].split("x");
            iArr[i][0] = Integer.parseInt(strArrSplit2[0]);
            iArr[i][1] = Integer.parseInt(strArrSplit3[0]);
            iArr[i][2] = Integer.parseInt(strArrSplit3[1]);
        }
        return iArr;
    }

    public final void a(boolean z) {
        int[][] iArrF;
        int[][] iArrF2;
        if (z) {
            for (int i = 0; i < this.j.length; i++) {
                int i2 = 0;
                while (true) {
                    boolean[][] zArr = this.j;
                    if (i2 < zArr[0].length) {
                        zArr[i][i2] = true;
                        i2++;
                    }
                }
            }
            for (int i3 = 0; i3 < this.k.length; i3++) {
                int i4 = 0;
                while (true) {
                    int[][] iArr = this.k;
                    if (i4 < iArr[0].length) {
                        iArr[i3][i4] = -1;
                        i4++;
                    }
                }
            }
        }
        this.i = 0;
        String str = this.g;
        if (str != null && !str.trim().isEmpty() && (iArrF2 = f(this.g)) != null) {
            for (int i5 = 0; i5 < iArrF2.length; i5++) {
                int iC = c(iArrF2[i5][0]);
                int iB = b(iArrF2[i5][0]);
                int[] iArr2 = iArrF2[i5];
                if (!e(iC, iB, iArr2[1], iArr2[2])) {
                    break;
                }
            }
        }
        String str2 = this.f;
        if (str2 != null && !str2.trim().isEmpty() && (iArrF = f(this.f)) != null) {
            for (int i6 = 0; i6 < iArrF.length; i6++) {
                int iC2 = c(iArrF[i6][0]);
                int iB2 = b(iArrF[i6][0]);
                int[] iArr3 = iArrF[i6];
                if (!e(iC2, iB2, iArr3[1], iArr3[2])) {
                    break;
                }
                int[] iArr4 = iArrF[i6];
                int i7 = iArr4[1];
                int i8 = iArr4[2];
                int[] iArr5 = this.k[i6];
                iArr5[0] = iB2;
                iArr5[1] = iC2;
                iArr5[2] = (iB2 + i8) - 1;
                iArr5[3] = (iC2 + i7) - 1;
            }
        }
        for (int i9 = 0; i9 < this.c; i9++) {
            if (leftOfWidget(i9) == -1) {
                boolean z2 = false;
                int i10 = 0;
                while (!z2) {
                    i10 = this.i;
                    if (i10 >= this.a * this.d) {
                        i10 = -1;
                        break;
                    }
                    int iC3 = c(i10);
                    int iB3 = b(this.i);
                    boolean[] zArr2 = this.j[iC3];
                    if (zArr2[iB3]) {
                        zArr2[iB3] = false;
                        z2 = true;
                    }
                    this.i++;
                }
                int iC4 = c(i10);
                int iB4 = b(i10);
                if (i10 == -1) {
                    return;
                }
                int[] iArr6 = this.k[i9];
                iArr6[0] = iB4;
                iArr6[1] = iC4;
                iArr6[2] = iB4;
                iArr6[3] = iC4;
            }
        }
    }

    public final int b(int i) {
        return this.h == 1 ? i / this.a : i % this.d;
    }

    public int bottomOfWidget(int i) {
        int[][] iArr = this.k;
        if (iArr == null || i >= iArr.length) {
            return 0;
        }
        return iArr[i][3];
    }

    public final int c(int i) {
        return this.h == 1 ? i % this.a : i / this.d;
    }

    public final void d() {
        boolean[][] zArr = (boolean[][]) Array.newInstance((Class<?>) Boolean.TYPE, this.a, this.d);
        this.j = zArr;
        for (boolean[] zArr2 : zArr) {
            Arrays.fill(zArr2, true);
        }
        int i = this.c;
        if (i > 0) {
            int[][] iArr = (int[][]) Array.newInstance((Class<?>) Integer.TYPE, i, 4);
            this.k = iArr;
            for (int[] iArr2 : iArr) {
                Arrays.fill(iArr2, -1);
            }
        }
    }

    public final boolean e(int i, int i2, int i3, int i4) {
        for (int i5 = i; i5 < i + i3; i5++) {
            for (int i6 = i2; i6 < i2 + i4; i6++) {
                boolean[][] zArr = this.j;
                if (i5 < zArr.length && i6 < zArr[0].length) {
                    boolean[] zArr2 = zArr[i5];
                    if (zArr2[i6]) {
                        zArr2[i6] = false;
                    }
                }
                return false;
            }
        }
        return true;
    }

    public final void g() {
        int i;
        int i2 = this.b;
        if (i2 != 0 && (i = this.e) != 0) {
            this.a = i2;
            this.d = i;
            return;
        }
        int i3 = this.e;
        if (i3 > 0) {
            this.d = i3;
            this.a = ((this.c + i3) - 1) / i3;
        } else if (i2 > 0) {
            this.a = i2;
            this.d = ((this.c + i2) - 1) / i2;
        } else {
            int iSqrt = (int) (Math.sqrt(this.c) + 1.5d);
            this.a = iSqrt;
            this.d = ((this.c + iSqrt) - 1) / iSqrt;
        }
    }

    public int leftOfWidget(int i) {
        int[][] iArr = this.k;
        if (iArr == null || i >= iArr.length) {
            return 0;
        }
        return iArr[i][0];
    }

    public int rightOfWidget(int i) {
        int[][] iArr = this.k;
        if (iArr == null || i >= iArr.length) {
            return 0;
        }
        return iArr[i][2];
    }

    public void setColumns(int i) {
        if (i <= 50 && this.e != i) {
            this.e = i;
            g();
        }
    }

    public void setNumWidgets(int i) {
        if (i > this.a * this.d) {
            return;
        }
        this.c = i;
    }

    public void setOrientation(int i) {
        if ((i == 0 || i == 1) && this.h != i) {
            this.h = i;
        }
    }

    public void setRows(int i) {
        if (i <= 50 && this.b != i) {
            this.b = i;
            g();
        }
    }

    public void setSkips(String str) {
        String str2 = this.g;
        if (str2 == null || !str2.equals(str)) {
            this.g = str;
        }
    }

    public void setSpans(CharSequence charSequence) {
        String str = this.f;
        if (str == null || !str.equals(charSequence.toString())) {
            this.f = charSequence.toString();
        }
    }

    public void setup() {
        boolean[][] zArr;
        int[][] iArr = this.k;
        boolean z = false;
        if (iArr != null && iArr.length == this.c && (zArr = this.j) != null && zArr.length == this.a && zArr[0].length == this.d) {
            z = true;
        }
        if (!z) {
            d();
        }
        a(z);
    }

    public int topOfWidget(int i) {
        int[][] iArr = this.k;
        if (iArr == null || i >= iArr.length) {
            return 0;
        }
        return iArr[i][1];
    }

    public GridEngine(int i, int i2) {
        this.b = i;
        this.e = i2;
        if (i > 50) {
            this.b = 3;
        }
        if (i2 > 50) {
            this.e = 3;
        }
        g();
        d();
    }

    public GridEngine() {
    }
}
