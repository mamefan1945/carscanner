package defpackage;

import com.google.crypto.tink.StreamingAead;
import com.google.crypto.tink.subtle.StreamSegmentDecrypter;
import com.google.crypto.tink.subtle.StreamSegmentEncrypter;
import java.io.IOException;
import java.nio.ByteBuffer;
import java.nio.channels.WritableByteChannel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class c71 implements StreamingAead {
    public abstract int getCiphertextOffset();

    public abstract int getCiphertextOverhead();

    public abstract int getCiphertextSegmentSize();

    public abstract int getHeaderLength();

    public abstract int getPlaintextSegmentSize();

    public WritableByteChannel newEncryptingChannel(WritableByteChannel writableByteChannel, byte[] bArr) throws IOException {
        hy1 hy1Var = new hy1();
        hy1Var.f = true;
        hy1Var.a = writableByteChannel;
        StreamSegmentEncrypter streamSegmentEncrypterNewStreamSegmentEncrypter = newStreamSegmentEncrypter(bArr);
        hy1Var.b = streamSegmentEncrypterNewStreamSegmentEncrypter;
        int plaintextSegmentSize = getPlaintextSegmentSize();
        hy1Var.e = plaintextSegmentSize;
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(plaintextSegmentSize);
        hy1Var.c = byteBufferAllocate;
        byteBufferAllocate.limit(plaintextSegmentSize - getCiphertextOffset());
        ByteBuffer byteBufferAllocate2 = ByteBuffer.allocate(getCiphertextSegmentSize());
        hy1Var.d = byteBufferAllocate2;
        byteBufferAllocate2.put(streamSegmentEncrypterNewStreamSegmentEncrypter.c());
        byteBufferAllocate2.flip();
        writableByteChannel.write(byteBufferAllocate2);
        return hy1Var;
    }

    public abstract StreamSegmentDecrypter newStreamSegmentDecrypter();

    public abstract StreamSegmentEncrypter newStreamSegmentEncrypter(byte[] bArr);
}
