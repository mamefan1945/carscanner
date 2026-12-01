package defpackage;

import com.google.crypto.tink.subtle.StreamSegmentDecrypter;
import java.io.IOException;
import java.nio.ByteBuffer;
import java.nio.channels.ClosedChannelException;
import java.nio.channels.NonWritableChannelException;
import java.nio.channels.SeekableByteChannel;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ly1 implements SeekableByteChannel {
    public final SeekableByteChannel a;
    public final ByteBuffer b;
    public final ByteBuffer c;
    public final ByteBuffer d;
    public final long e;
    public final int f;
    public final int g;
    public final byte[] h;
    public final StreamSegmentDecrypter i;
    public long j;
    public final long k;
    public boolean l;
    public boolean m;
    public int n;
    public boolean o;
    public final int p;
    public final int q;
    public final int r;
    public final int s;

    public ly1(c71 c71Var, SeekableByteChannel seekableByteChannel, byte[] bArr) throws IOException {
        this.i = c71Var.newStreamSegmentDecrypter();
        this.a = seekableByteChannel;
        this.d = ByteBuffer.allocate(c71Var.getHeaderLength());
        int ciphertextSegmentSize = c71Var.getCiphertextSegmentSize();
        this.q = ciphertextSegmentSize;
        this.b = ByteBuffer.allocate(ciphertextSegmentSize);
        int plaintextSegmentSize = c71Var.getPlaintextSegmentSize();
        this.p = plaintextSegmentSize;
        this.c = ByteBuffer.allocate(plaintextSegmentSize + 16);
        this.j = 0L;
        this.l = false;
        this.n = -1;
        this.m = false;
        long size = seekableByteChannel.size();
        this.e = size;
        this.h = Arrays.copyOf(bArr, bArr.length);
        this.o = seekableByteChannel.isOpen();
        long j = ciphertextSegmentSize;
        int i = (int) (size / j);
        int i2 = (int) (size % j);
        int ciphertextOverhead = c71Var.getCiphertextOverhead();
        if (i2 > 0) {
            i++;
            this.f = i;
            if (i2 < ciphertextOverhead) {
                gi0.l("Invalid ciphertext size");
                throw null;
            }
            this.g = i2;
        } else {
            this.f = i;
            this.g = ciphertextSegmentSize;
        }
        int ciphertextOffset = c71Var.getCiphertextOffset();
        this.r = ciphertextOffset;
        int headerLength = ciphertextOffset - c71Var.getHeaderLength();
        this.s = headerLength;
        if (headerLength < 0) {
            gi0.l("Invalid ciphertext offset or header length");
            throw null;
        }
        long j2 = (((long) i) * ((long) ciphertextOverhead)) + ((long) ciphertextOffset);
        if (j2 <= size) {
            this.k = size - j2;
        } else {
            gi0.l("Ciphertext is too short");
            throw null;
        }
    }

    public final boolean a(int i) throws IOException {
        int i2;
        if (i < 0 || i >= (i2 = this.f)) {
            gi0.l("Invalid position");
            return false;
        }
        boolean z = i == i2 - 1;
        if (i != this.n) {
            int i3 = this.q;
            long j = ((long) i) * ((long) i3);
            if (z) {
                i3 = this.g;
            }
            if (i == 0) {
                int i4 = this.r;
                i3 -= i4;
                j = i4;
            }
            this.a.position(j);
            this.b.clear();
            this.b.limit(i3);
            this.n = i;
            this.m = false;
        } else if (this.m) {
            return true;
        }
        if (this.b.remaining() > 0) {
            this.a.read(this.b);
        }
        if (this.b.remaining() > 0) {
            return false;
        }
        this.b.flip();
        this.c.clear();
        try {
            this.i.b(this.b, i, z, this.c);
            this.c.flip();
            this.m = true;
            return true;
        } catch (GeneralSecurityException e) {
            this.n = -1;
            throw new IOException("Failed to decrypt", e);
        }
    }

    public final boolean c() throws IOException {
        this.a.position(this.d.position() + this.s);
        this.a.read(this.d);
        if (this.d.remaining() > 0) {
            return false;
        }
        this.d.flip();
        try {
            this.i.a(this.h, this.d);
            this.l = true;
            return true;
        } catch (GeneralSecurityException e) {
            throw new IOException(e);
        }
    }

    @Override // java.nio.channels.Channel, java.io.Closeable, java.lang.AutoCloseable
    public final synchronized void close() {
        this.a.close();
        this.o = false;
    }

    @Override // java.nio.channels.Channel
    public final synchronized boolean isOpen() {
        return this.o;
    }

    @Override // java.nio.channels.SeekableByteChannel
    public final synchronized long position() {
        return this.j;
    }

    @Override // java.nio.channels.SeekableByteChannel, java.nio.channels.ReadableByteChannel
    public final synchronized int read(ByteBuffer byteBuffer) {
        if (!this.o) {
            throw new ClosedChannelException();
        }
        if (!this.l && !c()) {
            return 0;
        }
        int iPosition = byteBuffer.position();
        while (byteBuffer.remaining() > 0) {
            long j = this.j;
            if (j >= this.k) {
                break;
            }
            long j2 = ((long) this.r) + j;
            long j3 = this.p;
            int i = (int) (j2 / j3);
            int i2 = i == 0 ? (int) j : (int) (j2 % j3);
            if (!a(i)) {
                break;
            }
            this.c.position(i2);
            if (this.c.remaining() <= byteBuffer.remaining()) {
                this.j += (long) this.c.remaining();
                byteBuffer.put(this.c);
            } else {
                int iRemaining = byteBuffer.remaining();
                ByteBuffer byteBufferDuplicate = this.c.duplicate();
                byteBufferDuplicate.limit(byteBufferDuplicate.position() + iRemaining);
                byteBuffer.put(byteBufferDuplicate);
                this.j += (long) iRemaining;
                ByteBuffer byteBuffer2 = this.c;
                byteBuffer2.position(byteBuffer2.position() + iRemaining);
            }
        }
        int iPosition2 = byteBuffer.position() - iPosition;
        if (iPosition2 == 0 && this.j == this.k && this.m && this.n == this.f - 1 && this.c.remaining() == 0) {
            return -1;
        }
        return iPosition2;
    }

    @Override // java.nio.channels.SeekableByteChannel
    public final long size() {
        return this.k;
    }

    public final synchronized String toString() {
        StringBuilder sb;
        String str;
        sb = new StringBuilder();
        try {
            str = "position:" + this.a.position();
        } catch (IOException unused) {
            str = "position: n/a";
        }
        sb.append("StreamingAeadSeekableDecryptingChannel\nciphertextChannel");
        sb.append(str);
        sb.append("\nciphertextChannelSize:");
        sb.append(this.e);
        sb.append("\nplaintextSize:");
        sb.append(this.k);
        sb.append("\nciphertextSegmentSize:");
        sb.append(this.q);
        sb.append("\nnumberOfSegments:");
        sb.append(this.f);
        sb.append("\nheaderRead:");
        sb.append(this.l);
        sb.append("\nplaintextPosition:");
        sb.append(this.j);
        sb.append("\nHeader position:");
        sb.append(this.d.position());
        sb.append(" limit:");
        sb.append(this.d.position());
        sb.append("\ncurrentSegmentNr:");
        sb.append(this.n);
        sb.append("\nciphertextSgement position:");
        sb.append(this.b.position());
        sb.append(" limit:");
        sb.append(this.b.limit());
        sb.append("\nisCurrentSegmentDecrypted:");
        sb.append(this.m);
        sb.append("\nplaintextSegment position:");
        sb.append(this.c.position());
        sb.append(" limit:");
        sb.append(this.c.limit());
        return sb.toString();
    }

    @Override // java.nio.channels.SeekableByteChannel
    public final SeekableByteChannel truncate(long j) {
        throw new NonWritableChannelException();
    }

    @Override // java.nio.channels.SeekableByteChannel, java.nio.channels.WritableByteChannel
    public final int write(ByteBuffer byteBuffer) {
        throw new NonWritableChannelException();
    }

    @Override // java.nio.channels.SeekableByteChannel
    public final synchronized SeekableByteChannel position(long j) {
        this.j = j;
        return this;
    }
}
