package defpackage;

import com.google.crypto.tink.subtle.StreamSegmentEncrypter;
import java.io.IOException;
import java.nio.ByteBuffer;
import java.nio.channels.ClosedChannelException;
import java.nio.channels.WritableByteChannel;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hy1 implements WritableByteChannel {
    public WritableByteChannel a;
    public StreamSegmentEncrypter b;
    public ByteBuffer c;
    public ByteBuffer d;
    public int e;
    public boolean f;

    @Override // java.nio.channels.Channel, java.io.Closeable, java.lang.AutoCloseable
    public final synchronized void close() {
        WritableByteChannel writableByteChannel;
        if (this.f) {
            while (this.d.remaining() > 0) {
                if (this.a.write(this.d) <= 0) {
                    throw new IOException("Failed to write ciphertext before closing");
                }
            }
            try {
                this.d.clear();
                this.c.flip();
                this.b.a(this.c, true, this.d);
                this.d.flip();
                do {
                    int iRemaining = this.d.remaining();
                    writableByteChannel = this.a;
                    if (iRemaining <= 0) {
                        writableByteChannel.close();
                        this.f = false;
                        return;
                    }
                } while (writableByteChannel.write(this.d) > 0);
                throw new IOException("Failed to write ciphertext before closing");
            } catch (GeneralSecurityException e) {
                throw new IOException(e);
            }
        }
    }

    @Override // java.nio.channels.Channel
    public final boolean isOpen() {
        return this.f;
    }

    @Override // java.nio.channels.WritableByteChannel
    public final synchronized int write(ByteBuffer byteBuffer) {
        try {
            if (!this.f) {
                throw new ClosedChannelException();
            }
            if (this.d.remaining() > 0) {
                this.a.write(this.d);
            }
            int iPosition = byteBuffer.position();
            while (byteBuffer.remaining() > this.c.remaining()) {
                if (this.d.remaining() > 0) {
                    return byteBuffer.position() - iPosition;
                }
                int iRemaining = this.c.remaining();
                ByteBuffer byteBufferSlice = byteBuffer.slice();
                byteBufferSlice.limit(iRemaining);
                byteBuffer.position(byteBuffer.position() + iRemaining);
                try {
                    this.c.flip();
                    this.d.clear();
                    int iRemaining2 = byteBufferSlice.remaining();
                    StreamSegmentEncrypter streamSegmentEncrypter = this.b;
                    ByteBuffer byteBuffer2 = this.c;
                    if (iRemaining2 != 0) {
                        streamSegmentEncrypter.b(byteBuffer2, byteBufferSlice, this.d);
                    } else {
                        streamSegmentEncrypter.a(byteBuffer2, false, this.d);
                    }
                    this.d.flip();
                    this.a.write(this.d);
                    this.c.clear();
                    this.c.limit(this.e);
                } catch (GeneralSecurityException e) {
                    throw new IOException(e);
                }
            }
            this.c.put(byteBuffer);
            return byteBuffer.position() - iPosition;
        } catch (Throwable th) {
            throw th;
        }
    }
}
