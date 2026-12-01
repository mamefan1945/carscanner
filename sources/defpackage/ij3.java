package defpackage;

import androidx.work.WorkInfo;
import java.io.IOException;
import java.io.OutputStream;
import java.util.logging.Level;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ij3 extends jj3 {
    public final byte[] d;
    public final int e;
    public int f;
    public final OutputStream g;

    public ij3(OutputStream outputStream, int i) {
        if (i < 0) {
            jj1.h("bufferSize must be >= 0");
            throw null;
        }
        int iMax = Math.max(i, 20);
        this.d = new byte[iMax];
        this.e = iMax;
        if (outputStream != null) {
            this.g = outputStream;
        } else {
            cs.h("out");
            throw null;
        }
    }

    public final void d() throws IOException {
        this.g.write(this.d, 0, this.f);
        this.f = 0;
    }

    public final void e(int i) throws IOException {
        if (this.e - this.f < i) {
            d();
        }
    }

    public final void f(int i) {
        int i2 = this.f;
        byte[] bArr = this.d;
        bArr[i2] = (byte) i;
        bArr[i2 + 1] = (byte) (i >> 8);
        bArr[i2 + 2] = (byte) (i >> 16);
        bArr[i2 + 3] = (byte) (i >> 24);
        this.f = i2 + 4;
    }

    public final void g(long j) {
        int i = this.f;
        byte[] bArr = this.d;
        bArr[i] = (byte) j;
        bArr[i + 1] = (byte) (j >> 8);
        bArr[i + 2] = (byte) (j >> 16);
        bArr[i + 3] = (byte) (j >> 24);
        bArr[i + 4] = (byte) (j >> 32);
        bArr[i + 5] = (byte) (j >> 40);
        bArr[i + 6] = (byte) (j >> 48);
        bArr[i + 7] = (byte) (j >> 56);
        this.f = i + 8;
    }

    public final void h(int i) {
        boolean z = jj3.c;
        byte[] bArr = this.d;
        if (z) {
            while (true) {
                int i2 = i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
                int i3 = this.f;
                if (i2 == 0) {
                    this.f = i3 + 1;
                    byte b = (byte) i;
                    il3.c.u(bArr, il3.f + ((long) i3), b);
                    return;
                }
                this.f = i3 + 1;
                il3.c.u(bArr, il3.f + ((long) i3), (byte) (i | 128));
                i >>>= 7;
            }
        } else {
            while (true) {
                int i4 = i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
                int i5 = this.f;
                if (i4 == 0) {
                    this.f = i5 + 1;
                    bArr[i5] = (byte) i;
                    return;
                } else {
                    this.f = i5 + 1;
                    bArr[i5] = (byte) (i | 128);
                    i >>>= 7;
                }
            }
        }
    }

    public final void i(long j) {
        boolean z = jj3.c;
        byte[] bArr = this.d;
        if (z) {
            while (true) {
                long j2 = j & (-128);
                int i = (int) j;
                int i2 = this.f;
                if (j2 == 0) {
                    this.f = i2 + 1;
                    il3.c.u(bArr, il3.f + ((long) i2), (byte) i);
                    return;
                }
                this.f = i2 + 1;
                byte b = (byte) (i | 128);
                il3.c.u(bArr, il3.f + ((long) i2), b);
                j >>>= 7;
            }
        } else {
            while (true) {
                long j3 = j & (-128);
                int i3 = (int) j;
                int i4 = this.f;
                if (j3 == 0) {
                    this.f = i4 + 1;
                    bArr[i4] = (byte) i3;
                    return;
                } else {
                    this.f = i4 + 1;
                    bArr[i4] = (byte) (i3 | 128);
                    j >>>= 7;
                }
            }
        }
    }

    public final void j(hj3 hj3Var) throws IOException {
        t(hj3Var.f());
        gj3 gj3Var = (gj3) hj3Var;
        w(gj3Var.f(), gj3Var.zza);
    }

    public final void k(int i, int i2) throws IOException {
        e(14);
        h((i << 3) | 5);
        f(i2);
    }

    public final void l(int i) throws IOException {
        e(4);
        f(i);
    }

    public final void m(int i, long j) throws IOException {
        e(18);
        h((i << 3) | 1);
        g(j);
    }

    public final void n(long j) throws IOException {
        e(8);
        g(j);
    }

    public final void o(int i, int i2) throws IOException {
        e(20);
        h(i << 3);
        if (i2 >= 0) {
            h(i2);
        } else {
            i(i2);
        }
    }

    public final void p(int i) throws IOException {
        if (i >= 0) {
            t(i);
        } else {
            v(i);
        }
    }

    public final void q(String str) throws IOException {
        try {
            int length = str.length() * 3;
            int iB = jj3.b(length);
            int i = iB + length;
            int i2 = this.e;
            if (i > i2) {
                byte[] bArr = new byte[length];
                int iA = kl3.a(str, bArr, 0, length);
                t(iA);
                w(iA, bArr);
                return;
            }
            if (i > i2 - this.f) {
                d();
            }
            int iB2 = jj3.b(str.length());
            int i3 = this.f;
            byte[] bArr2 = this.d;
            try {
                if (iB2 == iB) {
                    int i4 = i3 + iB2;
                    this.f = i4;
                    int iA2 = kl3.a(str, bArr2, i4, i2 - i4);
                    this.f = i3;
                    h((iA2 - i3) - iB2);
                    this.f = iA2;
                } else {
                    int iB3 = kl3.b(str);
                    h(iB3);
                    this.f = kl3.a(str, bArr2, this.f, iB3);
                }
            } catch (ArrayIndexOutOfBoundsException e) {
                throw new ij1(e);
            } catch (jl3 e2) {
                this.f = i3;
                throw e2;
            }
        } catch (jl3 e3) {
            jj3.b.logp(Level.WARNING, "com.google.protobuf.CodedOutputStream", "inefficientWriteStringNoTag", "Converting ill-formed UTF-16. Your Protocol Buffer will not round trip correctly!", (Throwable) e3);
            byte[] bytes = str.getBytes(zj3.a);
            try {
                int length2 = bytes.length;
                t(length2);
                w(length2, bytes);
            } catch (IndexOutOfBoundsException e4) {
                throw new ij1(e4);
            }
        }
    }

    public final void r(int i, int i2) {
        t((i << 3) | i2);
    }

    public final void s(int i, int i2) throws IOException {
        e(20);
        h(i << 3);
        h(i2);
    }

    public final void t(int i) {
        e(5);
        h(i);
    }

    public final void u(int i, long j) throws IOException {
        e(20);
        h(i << 3);
        i(j);
    }

    public final void v(long j) throws IOException {
        e(10);
        i(j);
    }

    public final void w(int i, byte[] bArr) throws IOException {
        int i2 = this.f;
        int i3 = this.e;
        int i4 = i3 - i2;
        byte[] bArr2 = this.d;
        if (i4 >= i) {
            System.arraycopy(bArr, 0, bArr2, i2, i);
            this.f += i;
            return;
        }
        System.arraycopy(bArr, 0, bArr2, i2, i4);
        this.f = i3;
        d();
        int i5 = i - i4;
        if (i5 > i3) {
            this.g.write(bArr, i4, i5);
        } else {
            System.arraycopy(bArr, i4, bArr2, 0, i5);
            this.f = i5;
        }
    }
}
