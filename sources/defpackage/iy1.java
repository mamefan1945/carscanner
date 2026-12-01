package defpackage;

import com.google.crypto.tink.subtle.StreamSegmentEncrypter;
import java.io.FilterOutputStream;
import java.io.IOException;
import java.io.OutputStream;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class iy1 extends FilterOutputStream {
    public final StreamSegmentEncrypter a;
    public final int b;
    public final ByteBuffer c;
    public final ByteBuffer d;
    public boolean e;

    public iy1(c71 c71Var, OutputStream outputStream, byte[] bArr) throws IOException {
        super(outputStream);
        StreamSegmentEncrypter streamSegmentEncrypterNewStreamSegmentEncrypter = c71Var.newStreamSegmentEncrypter(bArr);
        this.a = streamSegmentEncrypterNewStreamSegmentEncrypter;
        int plaintextSegmentSize = c71Var.getPlaintextSegmentSize();
        this.b = plaintextSegmentSize;
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(plaintextSegmentSize);
        this.c = byteBufferAllocate;
        this.d = ByteBuffer.allocate(c71Var.getCiphertextSegmentSize());
        byteBufferAllocate.limit(plaintextSegmentSize - c71Var.getCiphertextOffset());
        ByteBuffer byteBufferC = streamSegmentEncrypterNewStreamSegmentEncrypter.c();
        byte[] bArr2 = new byte[byteBufferC.remaining()];
        byteBufferC.get(bArr2);
        ((FilterOutputStream) this).out.write(bArr2);
        this.e = true;
    }

    @Override // java.io.FilterOutputStream, java.io.OutputStream, java.io.Closeable, java.lang.AutoCloseable
    public final synchronized void close() {
        if (this.e) {
            try {
                this.c.flip();
                this.d.clear();
                this.a.a(this.c, true, this.d);
                this.d.flip();
                ((FilterOutputStream) this).out.write(this.d.array(), this.d.position(), this.d.remaining());
                this.e = false;
                super.close();
            } catch (GeneralSecurityException e) {
                throw new IOException("ptBuffer.remaining():" + this.c.remaining() + " ctBuffer.remaining():" + this.d.remaining(), e);
            }
        }
    }

    @Override // java.io.FilterOutputStream, java.io.OutputStream
    public final synchronized void write(byte[] bArr, int i, int i2) {
        try {
            if (!this.e) {
                throw new IOException("Trying to write to closed stream");
            }
            while (true) {
                int iRemaining = this.c.remaining();
                ByteBuffer byteBuffer = this.c;
                if (i2 > iRemaining) {
                    int iRemaining2 = byteBuffer.remaining();
                    ByteBuffer byteBufferWrap = ByteBuffer.wrap(bArr, i, iRemaining2);
                    i += iRemaining2;
                    i2 -= iRemaining2;
                    try {
                        this.c.flip();
                        this.d.clear();
                        this.a.b(this.c, byteBufferWrap, this.d);
                        this.d.flip();
                        ((FilterOutputStream) this).out.write(this.d.array(), this.d.position(), this.d.remaining());
                        this.c.clear();
                        this.c.limit(this.b);
                    } catch (GeneralSecurityException e) {
                        throw new IOException(e);
                    }
                } else {
                    byteBuffer.put(bArr, i, i2);
                }
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    @Override // java.io.FilterOutputStream, java.io.OutputStream
    public final void write(byte[] bArr) {
        write(bArr, 0, bArr.length);
    }

    @Override // java.io.FilterOutputStream, java.io.OutputStream
    public final void write(int i) {
        write(new byte[]{(byte) i}, 0, 1);
    }
}
