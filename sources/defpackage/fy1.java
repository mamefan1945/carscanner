package defpackage;

import com.google.crypto.tink.subtle.StreamSegmentDecrypter;
import java.io.IOException;
import java.nio.ByteBuffer;
import java.nio.channels.ReadableByteChannel;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fy1 implements ReadableByteChannel {
    public final ReadableByteChannel a;
    public final ByteBuffer b;
    public final ByteBuffer c;
    public final ByteBuffer d;
    public boolean e;
    public boolean f;
    public boolean g;
    public boolean h;
    public final byte[] i;
    public int j;
    public final StreamSegmentDecrypter k;
    public final int l;
    public final int m;

    public fy1(c71 c71Var, ReadableByteChannel readableByteChannel, byte[] bArr) {
        this.k = c71Var.newStreamSegmentDecrypter();
        this.a = readableByteChannel;
        this.d = ByteBuffer.allocate(c71Var.getHeaderLength());
        this.i = Arrays.copyOf(bArr, bArr.length);
        int ciphertextSegmentSize = c71Var.getCiphertextSegmentSize();
        this.l = ciphertextSegmentSize;
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(ciphertextSegmentSize + 1);
        this.b = byteBufferAllocate;
        byteBufferAllocate.limit(0);
        this.m = ciphertextSegmentSize - c71Var.getCiphertextOffset();
        ByteBuffer byteBufferAllocate2 = ByteBuffer.allocate(c71Var.getPlaintextSegmentSize() + 16);
        this.c = byteBufferAllocate2;
        byteBufferAllocate2.limit(0);
        this.e = false;
        this.f = false;
        this.g = false;
        this.j = 0;
        this.h = true;
    }

    public final boolean a() throws IOException {
        byte b;
        int i;
        boolean z = this.f;
        ByteBuffer byteBuffer = this.b;
        if (!z) {
            do {
                i = this.a.read(byteBuffer);
                if (i <= 0) {
                    break;
                }
            } while (byteBuffer.remaining() > 0);
            if (i == -1) {
                this.f = true;
            }
        }
        if (byteBuffer.remaining() > 0 && !this.f) {
            return false;
        }
        if (this.f) {
            b = 0;
        } else {
            b = byteBuffer.get(byteBuffer.position() - 1);
            byteBuffer.position(byteBuffer.position() - 1);
        }
        byteBuffer.flip();
        ByteBuffer byteBuffer2 = this.c;
        byteBuffer2.clear();
        try {
            this.k.b(byteBuffer, this.j, this.f, byteBuffer2);
            this.j++;
            byteBuffer2.flip();
            byteBuffer.clear();
            if (!this.f) {
                byteBuffer.clear();
                byteBuffer.limit(this.l + 1);
                byteBuffer.put(b);
            }
            return true;
        } catch (GeneralSecurityException e) {
            this.h = false;
            byteBuffer2.limit(0);
            throw new IOException(e.getMessage() + "\n" + toString() + "\nsegmentNr:" + this.j + " endOfCiphertext:" + this.f, e);
        }
    }

    public final boolean c() throws IOException {
        ByteBuffer byteBuffer;
        int i;
        if (this.f) {
            gi0.l("Ciphertext is too short");
            return false;
        }
        do {
            ReadableByteChannel readableByteChannel = this.a;
            byteBuffer = this.d;
            i = readableByteChannel.read(byteBuffer);
            if (i <= 0) {
                break;
            }
        } while (byteBuffer.remaining() > 0);
        if (i == -1) {
            this.f = true;
        }
        if (byteBuffer.remaining() > 0) {
            return false;
        }
        byteBuffer.flip();
        try {
            this.k.a(this.i, byteBuffer);
            this.e = true;
            return true;
        } catch (GeneralSecurityException e) {
            this.h = false;
            this.c.limit(0);
            throw new IOException(e);
        }
    }

    @Override // java.nio.channels.Channel, java.io.Closeable, java.lang.AutoCloseable
    public final synchronized void close() {
        this.a.close();
    }

    @Override // java.nio.channels.Channel
    public final synchronized boolean isOpen() {
        return this.a.isOpen();
    }

    @Override // java.nio.channels.ReadableByteChannel
    public final synchronized int read(ByteBuffer byteBuffer) {
        try {
            if (!this.h) {
                throw new IOException("This StreamingAeadDecryptingChannel is in an undefined state");
            }
            if (!this.e) {
                if (!c()) {
                    return 0;
                }
                this.b.clear();
                this.b.limit(this.m + 1);
            }
            if (this.g) {
                return -1;
            }
            int iPosition = byteBuffer.position();
            while (byteBuffer.remaining() > 0) {
                if (this.c.remaining() == 0) {
                    if (!this.f) {
                        if (!a()) {
                            break;
                        }
                    } else {
                        this.g = true;
                        break;
                    }
                }
                if (this.c.remaining() <= byteBuffer.remaining()) {
                    byteBuffer.put(this.c);
                } else {
                    int iRemaining = byteBuffer.remaining();
                    ByteBuffer byteBufferDuplicate = this.c.duplicate();
                    byteBufferDuplicate.limit(byteBufferDuplicate.position() + iRemaining);
                    byteBuffer.put(byteBufferDuplicate);
                    ByteBuffer byteBuffer2 = this.c;
                    byteBuffer2.position(byteBuffer2.position() + iRemaining);
                }
            }
            int iPosition2 = byteBuffer.position() - iPosition;
            if (iPosition2 == 0 && this.g) {
                return -1;
            }
            return iPosition2;
        } catch (Throwable th) {
            throw th;
        }
    }

    public final synchronized String toString() {
        return "StreamingAeadDecryptingChannel\nsegmentNr:" + this.j + "\nciphertextSegmentSize:" + this.l + "\nheaderRead:" + this.e + "\nendOfCiphertext:" + this.f + "\nendOfPlaintext:" + this.g + "\ndefinedState:" + this.h + "\nHeader position:" + this.d.position() + " limit:" + this.d.position() + "\nciphertextSgement position:" + this.b.position() + " limit:" + this.b.limit() + "\nplaintextSegment position:" + this.c.position() + " limit:" + this.c.limit();
    }
}
