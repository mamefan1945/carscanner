package defpackage;

import com.google.crypto.tink.subtle.StreamSegmentDecrypter;
import java.io.FilterInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gy1 extends FilterInputStream {
    public final ByteBuffer a;
    public final ByteBuffer b;
    public final int c;
    public boolean d;
    public boolean e;
    public boolean f;
    public boolean g;
    public final byte[] h;
    public int i;
    public final StreamSegmentDecrypter j;
    public final int k;
    public final int l;

    public gy1(c71 c71Var, InputStream inputStream, byte[] bArr) {
        super(inputStream);
        this.j = c71Var.newStreamSegmentDecrypter();
        this.c = c71Var.getHeaderLength();
        this.h = Arrays.copyOf(bArr, bArr.length);
        int ciphertextSegmentSize = c71Var.getCiphertextSegmentSize();
        this.k = ciphertextSegmentSize;
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(ciphertextSegmentSize + 1);
        this.a = byteBufferAllocate;
        byteBufferAllocate.limit(0);
        this.l = ciphertextSegmentSize - c71Var.getCiphertextOffset();
        ByteBuffer byteBufferAllocate2 = ByteBuffer.allocate(c71Var.getPlaintextSegmentSize() + 16);
        this.b = byteBufferAllocate2;
        byteBufferAllocate2.limit(0);
        this.d = false;
        this.e = false;
        this.f = false;
        this.i = 0;
        this.g = false;
    }

    public final void a() throws IOException {
        byte b;
        while (!this.e && this.a.remaining() > 0) {
            int i = ((FilterInputStream) this).in.read(this.a.array(), this.a.position(), this.a.remaining());
            if (i > 0) {
                ByteBuffer byteBuffer = this.a;
                byteBuffer.position(byteBuffer.position() + i);
            } else if (i == -1) {
                this.e = true;
            } else if (i == 0) {
                gi0.l("Could not read bytes from the ciphertext stream");
                return;
            }
        }
        if (this.e) {
            b = 0;
        } else {
            ByteBuffer byteBuffer2 = this.a;
            b = byteBuffer2.get(byteBuffer2.position() - 1);
            ByteBuffer byteBuffer3 = this.a;
            byteBuffer3.position(byteBuffer3.position() - 1);
        }
        this.a.flip();
        this.b.clear();
        try {
            this.j.b(this.a, this.i, this.e, this.b);
            this.i++;
            this.b.flip();
            this.a.clear();
            if (this.e) {
                return;
            }
            this.a.clear();
            this.a.limit(this.k + 1);
            this.a.put(b);
        } catch (GeneralSecurityException e) {
            this.g = true;
            this.b.limit(0);
            throw new IOException(e.getMessage() + "\n" + toString() + "\nsegmentNr:" + this.i + " endOfCiphertext:" + this.e, e);
        }
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final synchronized int available() {
        return this.b.remaining();
    }

    public final void c() throws IOException {
        if (this.d) {
            this.g = true;
            this.b.limit(0);
            gi0.l("Decryption failed.");
            return;
        }
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(this.c);
        while (byteBufferAllocate.remaining() > 0) {
            int i = ((FilterInputStream) this).in.read(byteBufferAllocate.array(), byteBufferAllocate.position(), byteBufferAllocate.remaining());
            if (i == -1) {
                this.g = true;
                this.b.limit(0);
                gi0.l("Ciphertext is too short");
                return;
            } else {
                if (i == 0) {
                    gi0.l("Could not read bytes from the ciphertext stream");
                    return;
                }
                byteBufferAllocate.position(byteBufferAllocate.position() + i);
            }
        }
        byteBufferAllocate.flip();
        try {
            this.j.a(this.h, byteBufferAllocate);
            this.d = true;
        } catch (GeneralSecurityException e) {
            throw new IOException(e);
        }
    }

    @Override // java.io.FilterInputStream, java.io.InputStream, java.io.Closeable, java.lang.AutoCloseable
    public final synchronized void close() {
        super.close();
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final synchronized void mark(int i) {
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final boolean markSupported() {
        return false;
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final synchronized int read(byte[] bArr, int i, int i2) {
        try {
            if (this.g) {
                throw new IOException("Decryption failed.");
            }
            if (!this.d) {
                c();
                this.a.clear();
                this.a.limit(this.l + 1);
            }
            if (this.f) {
                return -1;
            }
            int i3 = 0;
            while (i3 < i2) {
                if (this.b.remaining() == 0) {
                    if (this.e) {
                        this.f = true;
                        break;
                    }
                    a();
                }
                int iMin = Math.min(this.b.remaining(), i2 - i3);
                this.b.get(bArr, i3 + i, iMin);
                i3 += iMin;
            }
            if (i3 == 0 && this.f) {
                return -1;
            }
            return i3;
        } catch (Throwable th) {
            throw th;
        }
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final long skip(long j) {
        int i;
        long j2 = this.k;
        if (j <= 0) {
            return 0L;
        }
        int iMin = (int) Math.min(j2, j);
        byte[] bArr = new byte[iMin];
        long j3 = j;
        while (j3 > 0 && (i = read(bArr, 0, (int) Math.min(iMin, j3))) > 0) {
            j3 -= (long) i;
        }
        return j - j3;
    }

    public final synchronized String toString() {
        return "StreamingAeadDecryptingStream\nsegmentNr:" + this.i + "\nciphertextSegmentSize:" + this.k + "\nheaderRead:" + this.d + "\nendOfCiphertext:" + this.e + "\nendOfPlaintext:" + this.f + "\ndecryptionErrorOccured:" + this.g + "\nciphertextSgement position:" + this.a.position() + " limit:" + this.a.limit() + "\nplaintextSegment position:" + this.b.position() + " limit:" + this.b.limit();
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final int read(byte[] bArr) {
        return read(bArr, 0, bArr.length);
    }

    @Override // java.io.FilterInputStream, java.io.InputStream
    public final int read() throws IOException {
        byte[] bArr = new byte[1];
        int i = read(bArr, 0, 1);
        if (i == 1) {
            return bArr[0] & r72.MAX_VALUE;
        }
        if (i == -1) {
            return i;
        }
        gi0.l("Reading failed");
        return 0;
    }
}
