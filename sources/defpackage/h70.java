package defpackage;

import java.io.DataOutputStream;
import java.io.FilterOutputStream;
import java.io.IOException;
import java.io.OutputStream;
import java.nio.ByteOrder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h70 extends FilterOutputStream {
    public final DataOutputStream a;
    public ByteOrder b;

    public h70(OutputStream outputStream, ByteOrder byteOrder) {
        super(outputStream);
        this.a = new DataOutputStream(outputStream);
        this.b = byteOrder;
    }

    public final void a(int i) throws IOException {
        this.a.write(i);
    }

    public final void c(int i) throws IOException {
        ByteOrder byteOrder = this.b;
        ByteOrder byteOrder2 = ByteOrder.LITTLE_ENDIAN;
        DataOutputStream dataOutputStream = this.a;
        if (byteOrder == byteOrder2) {
            dataOutputStream.write(i & p11.ACTION_MASK);
            dataOutputStream.write((i >>> 8) & p11.ACTION_MASK);
            dataOutputStream.write((i >>> 16) & p11.ACTION_MASK);
            dataOutputStream.write((i >>> 24) & p11.ACTION_MASK);
            return;
        }
        if (byteOrder == ByteOrder.BIG_ENDIAN) {
            dataOutputStream.write((i >>> 24) & p11.ACTION_MASK);
            dataOutputStream.write((i >>> 16) & p11.ACTION_MASK);
            dataOutputStream.write((i >>> 8) & p11.ACTION_MASK);
            dataOutputStream.write(i & p11.ACTION_MASK);
        }
    }

    public final void i(short s) throws IOException {
        ByteOrder byteOrder = this.b;
        ByteOrder byteOrder2 = ByteOrder.LITTLE_ENDIAN;
        DataOutputStream dataOutputStream = this.a;
        if (byteOrder == byteOrder2) {
            dataOutputStream.write(s & 255);
            dataOutputStream.write((s >>> 8) & p11.ACTION_MASK);
        } else if (byteOrder == ByteOrder.BIG_ENDIAN) {
            dataOutputStream.write((s >>> 8) & p11.ACTION_MASK);
            dataOutputStream.write(s & 255);
        }
    }

    public final void l(long j) throws IOException {
        if (j <= 4294967295L) {
            c((int) j);
        } else {
            jj1.h("val is larger than the maximum value of a 32-bit unsigned integer");
        }
    }

    public final void m(int i) throws IOException {
        if (i <= 65535) {
            i((short) i);
        } else {
            jj1.h("val is larger than the maximum value of a 16-bit unsigned integer");
        }
    }

    @Override // java.io.FilterOutputStream, java.io.OutputStream
    public final void write(byte[] bArr) throws IOException {
        this.a.write(bArr);
    }

    @Override // java.io.FilterOutputStream, java.io.OutputStream
    public final void write(byte[] bArr, int i, int i2) throws IOException {
        this.a.write(bArr, i, i2);
    }
}
