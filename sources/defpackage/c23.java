package defpackage;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.OutputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c23 extends OutputStream {
    public final c63 a = new c63();
    public final File b;
    public final z83 c;
    public long d;
    public long e;
    public FileOutputStream f;
    public ow2 g;

    public c23(File file, z83 z83Var) {
        this.b = file;
        this.c = z83Var;
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0075  */
    @Override // java.io.OutputStream
    public final void write(byte[] bArr, int i, int i2) throws IOException {
        byte[] bArr2;
        int i3;
        while (i2 > 0) {
            long j = this.d;
            z83 z83Var = this.c;
            if (j == 0 && this.e == 0) {
                c63 c63Var = this.a;
                int iA = c63Var.a(i, i2, bArr);
                if (iA == -1) {
                    return;
                }
                i += iA;
                i2 -= iA;
                ow2 ow2VarB = c63Var.b();
                this.g = ow2VarB;
                if (ow2VarB.e) {
                    this.d = 0L;
                    byte[] bArr3 = ow2VarB.f;
                    z83Var.k(bArr3.length, bArr3);
                    this.e = this.g.f.length;
                } else if (ow2VarB.c != 0) {
                    byte[] bArr4 = this.g.f;
                    z83Var.k(bArr4.length, bArr4);
                    this.d = this.g.b;
                } else {
                    String str = ow2VarB.a;
                    if (str == null ? false : str.endsWith("/")) {
                        byte[] bArr5 = this.g.f;
                        z83Var.k(bArr5.length, bArr5);
                        this.d = this.g.b;
                    } else {
                        z83Var.i(this.g.f);
                        File file = new File(this.b, this.g.a);
                        file.getParentFile().mkdirs();
                        this.d = this.g.b;
                        this.f = new FileOutputStream(file);
                    }
                }
            }
            int i4 = i;
            int iMin = i2;
            String str2 = this.g.a;
            if (str2 == null ? false : str2.endsWith("/")) {
                i = i4;
                i2 = iMin;
            } else {
                ow2 ow2Var = this.g;
                if (ow2Var.e) {
                    bArr2 = bArr;
                    z83Var.d(this.e, bArr2, i4, iMin);
                    i3 = iMin;
                    this.e += (long) i3;
                } else {
                    bArr2 = bArr;
                    i3 = iMin;
                    boolean z = ow2Var.c == 0;
                    long j2 = this.d;
                    if (z) {
                        iMin = (int) Math.min(i3, j2);
                        this.f.write(bArr2, i4, iMin);
                        long j3 = this.d - ((long) iMin);
                        this.d = j3;
                        if (j3 == 0) {
                            this.f.close();
                        }
                    } else {
                        iMin = (int) Math.min(i3, j2);
                        ow2 ow2Var2 = this.g;
                        z83Var.d((((long) ow2Var2.f.length) + ow2Var2.b) - this.d, bArr2, i4, iMin);
                        this.d -= (long) iMin;
                    }
                }
                i = i4 + iMin;
                i2 = i3 - iMin;
                bArr = bArr2;
            }
        }
    }

    @Override // java.io.OutputStream
    public final void write(byte[] bArr) throws IOException {
        write(bArr, 0, bArr.length);
    }

    @Override // java.io.OutputStream
    public final void write(int i) throws IOException {
        write(new byte[]{(byte) i}, 0, 1);
    }
}
