package defpackage;

import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.subtle.AesCtrHmacStreaming;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.EngineWrapper;
import com.google.crypto.tink.subtle.Hkdf;
import com.google.crypto.tink.subtle.Random;
import com.google.crypto.tink.subtle.StreamSegmentEncrypter;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import javax.crypto.Cipher;
import javax.crypto.Mac;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o4 implements StreamSegmentEncrypter {
    public final SecretKeySpec a;
    public final SecretKeySpec b;
    public final Cipher c;
    public final Mac d;
    public final byte[] e;
    public final ByteBuffer f;
    public long g;
    public final /* synthetic */ AesCtrHmacStreaming h;

    public o4(AesCtrHmacStreaming aesCtrHmacStreaming, byte[] bArr) throws GeneralSecurityException {
        this.h = aesCtrHmacStreaming;
        this.g = 0L;
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = AesCtrHmacStreaming.FIPS;
        this.c = EngineFactory.CIPHER.getInstance("AES/CTR/NoPadding");
        EngineFactory<EngineWrapper.TMac, Mac> engineFactory = EngineFactory.MAC;
        String str = aesCtrHmacStreaming.b;
        this.d = engineFactory.getInstance(str);
        this.g = 0L;
        int i = aesCtrHmacStreaming.a;
        byte[] bArrRandBytes = Random.randBytes(i);
        byte[] bArrRandBytes2 = Random.randBytes(7);
        this.e = bArrRandBytes2;
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(aesCtrHmacStreaming.getHeaderLength());
        this.f = byteBufferAllocate;
        byteBufferAllocate.put((byte) aesCtrHmacStreaming.getHeaderLength());
        byteBufferAllocate.put(bArrRandBytes);
        byteBufferAllocate.put(bArrRandBytes2);
        byteBufferAllocate.flip();
        byte[] bArrComputeHkdf = Hkdf.computeHkdf(aesCtrHmacStreaming.g, aesCtrHmacStreaming.h, bArrRandBytes, bArr, i + 32);
        this.a = new SecretKeySpec(bArrComputeHkdf, 0, i, "AES");
        this.b = new SecretKeySpec(bArrComputeHkdf, i, 32, str);
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentEncrypter
    public final synchronized void a(ByteBuffer byteBuffer, boolean z, ByteBuffer byteBuffer2) {
        int iPosition = byteBuffer2.position();
        byte[] bArrA = AesCtrHmacStreaming.a(this.e, this.g, z);
        this.c.init(1, this.a, new IvParameterSpec(bArrA));
        this.g++;
        this.c.doFinal(byteBuffer, byteBuffer2);
        ByteBuffer byteBufferDuplicate = byteBuffer2.duplicate();
        byteBufferDuplicate.flip();
        byteBufferDuplicate.position(iPosition);
        this.d.init(this.b);
        this.d.update(bArrA);
        this.d.update(byteBufferDuplicate);
        byteBuffer2.put(this.d.doFinal(), 0, this.h.c);
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentEncrypter
    public final synchronized void b(ByteBuffer byteBuffer, ByteBuffer byteBuffer2, ByteBuffer byteBuffer3) {
        int iPosition = byteBuffer3.position();
        byte[] bArrA = AesCtrHmacStreaming.a(this.e, this.g, false);
        this.c.init(1, this.a, new IvParameterSpec(bArrA));
        this.g++;
        this.c.update(byteBuffer, byteBuffer3);
        this.c.doFinal(byteBuffer2, byteBuffer3);
        ByteBuffer byteBufferDuplicate = byteBuffer3.duplicate();
        byteBufferDuplicate.flip();
        byteBufferDuplicate.position(iPosition);
        this.d.init(this.b);
        this.d.update(bArrA);
        this.d.update(byteBufferDuplicate);
        byteBuffer3.put(this.d.doFinal(), 0, this.h.c);
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentEncrypter
    public final ByteBuffer c() {
        return this.f.asReadOnlyBuffer();
    }
}
