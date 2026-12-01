package defpackage;

import java.io.IOException;
import java.io.InputStream;
import java.nio.BufferUnderflowException;
import java.nio.ByteBuffer;
import java.nio.InvalidMarkException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class li extends InputStream {
    public final /* synthetic */ byte a = 1;
    public ByteBuffer b;

    public li(mi miVar) {
        this.b = miVar.d.slice();
    }

    @Override // java.io.InputStream
    public int available() {
        switch (this.a) {
            case 0:
                return this.b.remaining();
            default:
                return super.available();
        }
    }

    @Override // java.io.InputStream
    public void mark(int i) {
        switch (this.a) {
            case 0:
                this.b.mark();
                break;
            default:
                super.mark(i);
                break;
        }
    }

    @Override // java.io.InputStream
    public boolean markSupported() {
        switch (this.a) {
            case 0:
                return true;
            default:
                return super.markSupported();
        }
    }

    @Override // java.io.InputStream
    public int read(byte[] bArr, int i, int i2) {
        switch (this.a) {
            case 0:
                ByteBuffer byteBuffer = this.b;
                if (!byteBuffer.hasRemaining()) {
                    return -1;
                }
                int iMin = Math.min(i2, byteBuffer.remaining());
                byteBuffer.get(bArr, i, iMin);
                return iMin;
            default:
                return super.read(bArr, i, i2);
        }
    }

    @Override // java.io.InputStream
    public void reset() throws IOException {
        switch (this.a) {
            case 0:
                try {
                    this.b.reset();
                    return;
                } catch (InvalidMarkException e) {
                    throw new IOException(e);
                }
            default:
                super.reset();
                return;
        }
    }

    public /* synthetic */ li() {
    }

    @Override // java.io.InputStream
    public final int read() {
        switch (this.a) {
            case 0:
                ByteBuffer byteBuffer = this.b;
                if (byteBuffer.hasRemaining()) {
                    return byteBuffer.get() & r72.MAX_VALUE;
                }
                return -1;
            default:
                try {
                    return this.b.get() & r72.MAX_VALUE;
                } catch (BufferUnderflowException unused) {
                    return -1;
                }
        }
    }
}
