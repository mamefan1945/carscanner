package defpackage;

import com.google.crypto.tink.shaded.protobuf.c3;
import com.google.crypto.tink.shaded.protobuf.k;
import java.io.InputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class um1 extends InputStream {
    public tm1 a;
    public k b;
    public int c;
    public int d;
    public int e;
    public int f;
    public final /* synthetic */ c3 g;

    public um1(c3 c3Var) {
        this.g = c3Var;
        tm1 tm1Var = new tm1(c3Var);
        this.a = tm1Var;
        k next = tm1Var.next();
        this.b = next;
        this.c = next.size();
        this.d = 0;
        this.e = 0;
    }

    public final void a() {
        if (this.b != null) {
            int i = this.d;
            int i2 = this.c;
            if (i == i2) {
                this.e += i2;
                this.d = 0;
                if (!this.a.hasNext()) {
                    this.b = null;
                    this.c = 0;
                } else {
                    k next = this.a.next();
                    this.b = next;
                    this.c = next.size();
                }
            }
        }
    }

    @Override // java.io.InputStream
    public final int available() {
        return this.g.d - (this.e + this.d);
    }

    public final int c(int i, int i2, byte[] bArr) {
        int i3 = i2;
        while (i3 > 0) {
            a();
            if (this.b == null) {
                break;
            }
            int iMin = Math.min(this.c - this.d, i3);
            if (bArr != null) {
                this.b.copyTo(bArr, this.d, i, iMin);
                i += iMin;
            }
            this.d += iMin;
            i3 -= iMin;
        }
        return i2 - i3;
    }

    @Override // java.io.InputStream
    public final void mark(int i) {
        this.f = this.e + this.d;
    }

    @Override // java.io.InputStream
    public final boolean markSupported() {
        return true;
    }

    @Override // java.io.InputStream
    public final int read(byte[] bArr, int i, int i2) {
        bArr.getClass();
        if (i < 0 || i2 < 0 || i2 > bArr.length - i) {
            throw new IndexOutOfBoundsException();
        }
        int iC = c(i, i2, bArr);
        if (iC == 0) {
            if (i2 > 0) {
                return -1;
            }
            if (this.g.d - (this.e + this.d) == 0) {
                return -1;
            }
        }
        return iC;
    }

    @Override // java.io.InputStream
    public final synchronized void reset() {
        tm1 tm1Var = new tm1(this.g);
        this.a = tm1Var;
        k next = tm1Var.next();
        this.b = next;
        this.c = next.size();
        this.d = 0;
        this.e = 0;
        c(0, this.f, null);
    }

    @Override // java.io.InputStream
    public final long skip(long j) {
        if (j < 0) {
            throw new IndexOutOfBoundsException();
        }
        if (j > hv1.NodeLinkMask) {
            j = 2147483647L;
        }
        return c(0, (int) j, null);
    }

    @Override // java.io.InputStream
    public final int read() {
        a();
        k kVar = this.b;
        if (kVar == null) {
            return -1;
        }
        int i = this.d;
        this.d = i + 1;
        return kVar.byteAt(i) & r72.MAX_VALUE;
    }
}
