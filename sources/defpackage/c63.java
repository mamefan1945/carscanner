package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c63 {
    public byte[] a = new byte[4096];
    public int b = 0;
    public int e = -1;
    public long c = -1;
    public boolean h = false;
    public int f = 30;
    public long d = -1;
    public int g = -1;
    public String i = null;

    public final int a(int i, int i2, byte[] bArr) {
        int iC = c(30, bArr, i, i2);
        if (iC != -1) {
            if (this.c == -1) {
                byte[] bArr2 = this.a;
                long jN = ((long) ((nr2.n(2, bArr2) << 16) | nr2.n(0, bArr2))) & 4294967295L;
                this.c = jN;
                if (jN == 67324752) {
                    this.h = false;
                    byte[] bArr3 = this.a;
                    this.d = ((long) ((nr2.n(20, bArr3) << 16) | nr2.n(18, bArr3))) & 4294967295L;
                    this.g = nr2.n(8, this.a);
                    this.e = nr2.n(26, this.a);
                    int iN = this.e + 30 + nr2.n(28, this.a);
                    this.f = iN;
                    int length = this.a.length;
                    if (length < iN) {
                        do {
                            length += length;
                        } while (length < iN);
                        this.a = Arrays.copyOf(this.a, length);
                    }
                } else {
                    this.h = true;
                }
            }
            int iC2 = c(this.f, bArr, i + iC, i2 - iC);
            if (iC2 != -1) {
                int i3 = iC + iC2;
                if (!this.h && this.i == null) {
                    this.i = new String(this.a, 30, this.e);
                }
                return i3;
            }
        }
        return -1;
    }

    public final ow2 b() {
        int i = this.b;
        int i2 = this.f;
        String str = this.i;
        long j = this.d;
        int i3 = this.g;
        if (i < i2) {
            return new ow2(str, j, i3, true, this.h, Arrays.copyOf(this.a, i));
        }
        ow2 ow2Var = new ow2(str, j, i3, false, this.h, Arrays.copyOf(this.a, i2));
        this.b = 0;
        this.e = -1;
        this.c = -1L;
        this.h = false;
        this.f = 30;
        this.d = -1L;
        this.g = -1;
        this.i = null;
        return ow2Var;
    }

    public final int c(int i, byte[] bArr, int i2, int i3) {
        int i4 = this.b;
        if (i4 >= i) {
            return 0;
        }
        int iMin = Math.min(i3, i - i4);
        System.arraycopy(bArr, i2, this.a, this.b, iMin);
        int i5 = this.b + iMin;
        this.b = i5;
        if (i5 < i) {
            return -1;
        }
        return iMin;
    }
}
