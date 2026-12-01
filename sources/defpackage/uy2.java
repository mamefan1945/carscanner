package defpackage;

import java.io.FilterInputStream;
import java.io.InputStream;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uy2 extends FilterInputStream {
    public final c63 a;
    public byte[] b;
    public long c;
    public boolean d;
    public boolean e;

    public uy2(InputStream inputStream) {
        super(inputStream);
        this.a = new c63();
        this.b = new byte[4096];
        this.d = false;
        this.e = false;
    }

    public final ow2 a() {
        byte[] bArr;
        if (this.c > 0) {
            do {
                bArr = this.b;
            } while (read(bArr, 0, bArr.length) != -1);
        }
        if (this.d || this.e) {
            return new ow2(null, -1L, -1, false, false, null);
        }
        boolean zC = c(30);
        c63 c63Var = this.a;
        if (!zC) {
            this.d = true;
            return c63Var.b();
        }
        ow2 ow2VarB = c63Var.b();
        if (ow2VarB.e) {
            this.e = true;
            return ow2VarB;
        }
        if (ow2VarB.b == 4294967295L) {
            throw new t13("Files bigger than 4GiB are not supported.");
        }
        int i = c63Var.f - 30;
        long j = i;
        int length = this.b.length;
        if (j > length) {
            do {
                length += length;
            } while (length < j);
            this.b = Arrays.copyOf(this.b, length);
        }
        if (!c(i)) {
            this.d = true;
            return c63Var.b();
        }
        ow2 ow2VarB2 = c63Var.b();
        this.c = ow2VarB2.b;
        return ow2VarB2;
    }

    public final boolean c(int i) {
        int iMax = Math.max(0, super.read(this.b, 0, i));
        c63 c63Var = this.a;
        if (iMax != i) {
            int i2 = i - iMax;
            if (Math.max(0, super.read(this.b, iMax, i2)) != i2) {
                c63Var.a(0, iMax, this.b);
                return false;
            }
        }
        c63Var.a(0, i, this.b);
        return true;
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final int read(byte[] bArr, int i, int i2) {
        long j = this.c;
        if (j <= 0 || this.d) {
            return -1;
        }
        int iMax = Math.max(0, super.read(bArr, i, (int) Math.min(j, i2)));
        this.c -= (long) iMax;
        if (iMax != 0) {
            return iMax;
        }
        this.d = true;
        return 0;
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final int read(byte[] bArr) {
        return read(bArr, 0, bArr.length);
    }
}
