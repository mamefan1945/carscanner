package defpackage;

import androidx.work.WorkInfo;
import java.util.Locale;
import java.util.logging.Level;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s83 extends y83 {
    public final byte[] d;
    public final int e;
    public int f;

    public s83(byte[] bArr, int i) {
        int length = bArr.length;
        if (((length - i) | i) < 0) {
            Locale locale = Locale.US;
            jj1.h(b2.l(length, "Array range is invalid. Buffer.length=", ", offset=0, length=", i));
            throw null;
        }
        this.d = bArr;
        this.f = 0;
        this.e = i;
    }

    public final void d(int i, int i2, byte[] bArr) throws ij1 {
        try {
            System.arraycopy(bArr, i, this.d, this.f, i2);
            this.f += i2;
        } catch (IndexOutOfBoundsException e) {
            throw new ij1(this.f, this.e, i2, e);
        }
    }

    public final void e(int i, f83 f83Var) throws ij1 {
        o((i << 3) | 2);
        o(f83Var.g());
        f83Var.i(this);
    }

    public final void f(int i, int i2) throws ij1 {
        o((i << 3) | 5);
        g(i2);
    }

    public final void g(int i) throws ij1 {
        int i2 = this.f;
        try {
            byte[] bArr = this.d;
            bArr[i2] = (byte) i;
            bArr[i2 + 1] = (byte) (i >> 8);
            bArr[i2 + 2] = (byte) (i >> 16);
            bArr[i2 + 3] = (byte) (i >> 24);
            this.f = i2 + 4;
        } catch (IndexOutOfBoundsException e) {
            throw new ij1(i2, this.e, 4, e);
        }
    }

    public final void h(int i, long j) throws ij1 {
        o((i << 3) | 1);
        i(j);
    }

    public final void i(long j) throws ij1 {
        int i = this.f;
        try {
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
        } catch (IndexOutOfBoundsException e) {
            throw new ij1(i, this.e, 8, e);
        }
    }

    public final void j(int i, int i2) throws ij1 {
        o(i << 3);
        k(i2);
    }

    public final void k(int i) throws ij1 {
        if (i >= 0) {
            o(i);
        } else {
            q(i);
        }
    }

    public final void l(int i, String str) throws ij1 {
        o((i << 3) | 2);
        int i2 = this.f;
        try {
            int iC = y83.c(str.length() * 3);
            int iC2 = y83.c(str.length());
            int i3 = this.e;
            byte[] bArr = this.d;
            if (iC2 != iC) {
                o(rd3.c(str));
                int i4 = this.f;
                this.f = rd3.b(str, bArr, i4, i3 - i4);
            } else {
                int i5 = i2 + iC2;
                this.f = i5;
                int iB = rd3.b(str, bArr, i5, i3 - i5);
                this.f = i2;
                o((iB - i2) - iC2);
                this.f = iB;
            }
        } catch (IndexOutOfBoundsException e) {
            throw new ij1(e);
        } catch (qd3 e2) {
            this.f = i2;
            y83.b.logp(Level.WARNING, "com.google.protobuf.CodedOutputStream", "inefficientWriteStringNoTag", "Converting ill-formed UTF-16. Your Protocol Buffer will not round trip correctly!", (Throwable) e2);
            byte[] bytes = str.getBytes(eb3.a);
            try {
                int length = bytes.length;
                o(length);
                d(0, length, bytes);
            } catch (IndexOutOfBoundsException e3) {
                throw new ij1(e3);
            }
        }
    }

    public final void m(int i, int i2) throws ij1 {
        o((i << 3) | i2);
    }

    public final void n(int i, int i2) throws ij1 {
        o(i << 3);
        o(i2);
    }

    public final void o(int i) throws ij1 {
        int i2;
        int i3 = this.f;
        while (true) {
            int i4 = i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
            byte[] bArr = this.d;
            if (i4 == 0) {
                i2 = i3 + 1;
                bArr[i3] = (byte) i;
                this.f = i2;
                return;
            } else {
                i2 = i3 + 1;
                try {
                    bArr[i3] = (byte) (i | 128);
                    i >>>= 7;
                    i3 = i2;
                } catch (IndexOutOfBoundsException e) {
                    throw new ij1(i2, this.e, 1, e);
                }
            }
            throw new ij1(i2, this.e, 1, e);
        }
    }

    public final void p(int i, long j) throws ij1 {
        o(i << 3);
        q(j);
    }

    public final void q(long j) throws ij1 {
        int i;
        int i2 = this.f;
        boolean z = y83.c;
        byte[] bArr = this.d;
        int i3 = this.e;
        if (!z || i3 - i2 < 10) {
            int i4 = i2;
            long j2 = j;
            while ((j2 & (-128)) != 0) {
                int i5 = i4 + 1;
                try {
                    bArr[i4] = (byte) (((int) j2) | 128);
                    j2 >>>= 7;
                    i4 = i5;
                } catch (IndexOutOfBoundsException e) {
                    e = e;
                    i = i5;
                    throw new ij1(i, i3, 1, e);
                }
            }
            i = i4 + 1;
            try {
                bArr[i4] = (byte) j2;
            } catch (IndexOutOfBoundsException e2) {
                e = e2;
                throw new ij1(i, i3, 1, e);
            }
        } else {
            int i6 = i2;
            long j3 = j;
            while ((j3 & (-128)) != 0) {
                pd3.c.u(bArr, pd3.f + ((long) i6), (byte) (((int) j3) | 128));
                j3 >>>= 7;
                i6++;
            }
            i = i6 + 1;
            pd3.c.u(bArr, pd3.f + ((long) i6), (byte) j3);
        }
        this.f = i;
    }
}
