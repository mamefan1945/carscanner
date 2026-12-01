package defpackage;

import androidx.work.WorkInfo;
import com.google.crypto.tink.shaded.protobuf.CodedOutputStream;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class fo extends CodedOutputStream {
    public final byte[] e;
    public final int f;
    public int g;
    public int h;

    public fo(int i) {
        super(0);
        if (i < 0) {
            jj1.h("bufferSize must be >= 0");
            throw null;
        }
        int iMax = Math.max(i, 20);
        this.e = new byte[iMax];
        this.f = iMax;
    }

    public final void b(byte b) {
        int i = this.g;
        this.g = i + 1;
        this.e[i] = b;
        this.h++;
    }

    public final void c(int i) {
        int i2 = this.g;
        int i3 = i2 + 1;
        this.g = i3;
        byte b = (byte) (i & p11.ACTION_MASK);
        byte[] bArr = this.e;
        bArr[i2] = b;
        int i4 = i2 + 2;
        this.g = i4;
        bArr[i3] = (byte) ((i >> 8) & p11.ACTION_MASK);
        int i5 = i2 + 3;
        this.g = i5;
        bArr[i4] = (byte) ((i >> 16) & p11.ACTION_MASK);
        this.g = i2 + 4;
        bArr[i5] = (byte) ((i >> 24) & p11.ACTION_MASK);
        this.h += 4;
    }

    public final void d(long j) {
        int i = this.g;
        int i2 = i + 1;
        this.g = i2;
        byte[] bArr = this.e;
        bArr[i] = (byte) (j & 255);
        int i3 = i + 2;
        this.g = i3;
        bArr[i2] = (byte) ((j >> 8) & 255);
        int i4 = i + 3;
        this.g = i4;
        bArr[i3] = (byte) ((j >> 16) & 255);
        int i5 = i + 4;
        this.g = i5;
        bArr[i4] = (byte) (255 & (j >> 24));
        int i6 = i + 5;
        this.g = i6;
        bArr[i5] = (byte) (((int) (j >> 32)) & p11.ACTION_MASK);
        int i7 = i + 6;
        this.g = i7;
        bArr[i6] = (byte) (((int) (j >> 40)) & p11.ACTION_MASK);
        int i8 = i + 7;
        this.g = i8;
        bArr[i7] = (byte) (((int) (j >> 48)) & p11.ACTION_MASK);
        this.g = i + 8;
        bArr[i8] = (byte) (((int) (j >> 56)) & p11.ACTION_MASK);
        this.h += 8;
    }

    public final void e(int i, int i2) {
        f((i << 3) | i2);
    }

    public final void f(int i) {
        boolean z = CodedOutputStream.d;
        byte[] bArr = this.e;
        if (!z) {
            while ((i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT) != 0) {
                int i2 = this.g;
                this.g = i2 + 1;
                bArr[i2] = (byte) ((i | 128) & p11.ACTION_MASK);
                this.h++;
                i >>>= 7;
            }
            int i3 = this.g;
            this.g = i3 + 1;
            bArr[i3] = (byte) i;
            this.h++;
            return;
        }
        long j = this.g;
        while ((i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT) != 0) {
            int i4 = this.g;
            this.g = i4 + 1;
            p92.o(bArr, i4, (byte) ((i | 128) & p11.ACTION_MASK));
            i >>>= 7;
        }
        int i5 = this.g;
        this.g = i5 + 1;
        p92.o(bArr, i5, (byte) i);
        this.h += (int) (((long) this.g) - j);
    }

    public final void g(long j) {
        boolean z = CodedOutputStream.d;
        byte[] bArr = this.e;
        if (!z) {
            while ((j & (-128)) != 0) {
                int i = this.g;
                this.g = i + 1;
                bArr[i] = (byte) ((((int) j) | 128) & p11.ACTION_MASK);
                this.h++;
                j >>>= 7;
            }
            int i2 = this.g;
            this.g = i2 + 1;
            bArr[i2] = (byte) j;
            this.h++;
            return;
        }
        long j2 = this.g;
        while ((j & (-128)) != 0) {
            int i3 = this.g;
            this.g = i3 + 1;
            p92.o(bArr, i3, (byte) ((((int) j) | 128) & p11.ACTION_MASK));
            j >>>= 7;
        }
        int i4 = this.g;
        this.g = i4 + 1;
        p92.o(bArr, i4, (byte) j);
        this.h += (int) (((long) this.g) - j2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final int getTotalBytesWritten() {
        return this.h;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final int spaceLeft() {
        throw new UnsupportedOperationException("spaceLeft() can only be called on CodedOutputStreams that are writing to a flat array or ByteBuffer.");
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public void writeLazy(byte[] bArr, int i, int i2) {
        write(bArr, i, i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public void writeLazy(ByteBuffer byteBuffer) {
        write(byteBuffer);
    }
}
