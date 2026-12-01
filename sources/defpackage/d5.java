package defpackage;

import com.google.crypto.tink.subtle.AesGcmHkdfStreaming;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.Hkdf;
import com.google.crypto.tink.subtle.Random;
import com.google.crypto.tink.subtle.StreamSegmentEncrypter;
import java.nio.ByteBuffer;
import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d5 implements StreamSegmentEncrypter {
    public final SecretKeySpec a;
    public final Cipher b = EngineFactory.CIPHER.getInstance("AES/GCM/NoPadding");
    public final byte[] c;
    public final ByteBuffer d;
    public long e;

    public d5(AesGcmHkdfStreaming aesGcmHkdfStreaming, byte[] bArr) {
        this.e = 0L;
        this.e = 0L;
        int i = aesGcmHkdfStreaming.a;
        byte[] bArrRandBytes = Random.randBytes(i);
        byte[] bArrRandBytes2 = Random.randBytes(7);
        this.c = bArrRandBytes2;
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(aesGcmHkdfStreaming.getHeaderLength());
        this.d = byteBufferAllocate;
        byteBufferAllocate.put((byte) aesGcmHkdfStreaming.getHeaderLength());
        byteBufferAllocate.put(bArrRandBytes);
        byteBufferAllocate.put(bArrRandBytes2);
        byteBufferAllocate.flip();
        this.a = new SecretKeySpec(Hkdf.computeHkdf(aesGcmHkdfStreaming.e, aesGcmHkdfStreaming.f, bArrRandBytes, bArr, i), "AES");
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentEncrypter
    public final synchronized void a(ByteBuffer byteBuffer, boolean z, ByteBuffer byteBuffer2) {
        this.b.init(1, this.a, AesGcmHkdfStreaming.a(this.c, this.e, z));
        this.e++;
        this.b.doFinal(byteBuffer, byteBuffer2);
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentEncrypter
    public final synchronized void b(ByteBuffer byteBuffer, ByteBuffer byteBuffer2, ByteBuffer byteBuffer3) {
        try {
            this.b.init(1, this.a, AesGcmHkdfStreaming.a(this.c, this.e, false));
            this.e++;
            boolean zHasRemaining = byteBuffer2.hasRemaining();
            Cipher cipher = this.b;
            if (zHasRemaining) {
                cipher.update(byteBuffer, byteBuffer3);
                this.b.doFinal(byteBuffer2, byteBuffer3);
            } else {
                cipher.doFinal(byteBuffer, byteBuffer3);
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentEncrypter
    public final ByteBuffer c() {
        return this.d.asReadOnlyBuffer();
    }
}
