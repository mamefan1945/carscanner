package defpackage;

import com.google.crypto.tink.subtle.AesCtrHmacStreaming;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.Hkdf;
import com.google.crypto.tink.subtle.StreamSegmentDecrypter;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Arrays;
import javax.crypto.Cipher;
import javax.crypto.Mac;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n4 implements StreamSegmentDecrypter {
    public SecretKeySpec a;
    public SecretKeySpec b;
    public Cipher c;
    public Mac d;
    public byte[] e;
    public final /* synthetic */ AesCtrHmacStreaming f;

    public n4(AesCtrHmacStreaming aesCtrHmacStreaming) {
        this.f = aesCtrHmacStreaming;
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentDecrypter
    public final synchronized void a(byte[] bArr, ByteBuffer byteBuffer) {
        if (byteBuffer.remaining() != this.f.getHeaderLength()) {
            throw new InvalidAlgorithmParameterException("Invalid header length");
        }
        if (byteBuffer.get() != this.f.getHeaderLength()) {
            throw new GeneralSecurityException("Invalid ciphertext");
        }
        this.e = new byte[7];
        byte[] bArr2 = new byte[this.f.a];
        byteBuffer.get(bArr2);
        byteBuffer.get(this.e);
        AesCtrHmacStreaming aesCtrHmacStreaming = this.f;
        byte[] bArrComputeHkdf = Hkdf.computeHkdf(aesCtrHmacStreaming.g, aesCtrHmacStreaming.h, bArr2, bArr, aesCtrHmacStreaming.a + 32);
        this.a = new SecretKeySpec(bArrComputeHkdf, 0, this.f.a, "AES");
        AesCtrHmacStreaming aesCtrHmacStreaming2 = this.f;
        this.b = new SecretKeySpec(bArrComputeHkdf, aesCtrHmacStreaming2.a, 32, aesCtrHmacStreaming2.b);
        this.c = EngineFactory.CIPHER.getInstance("AES/CTR/NoPadding");
        this.d = EngineFactory.MAC.getInstance(this.f.b);
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentDecrypter
    public final synchronized void b(ByteBuffer byteBuffer, int i, boolean z, ByteBuffer byteBuffer2) {
        int iPosition = byteBuffer.position();
        byte[] bArrA = AesCtrHmacStreaming.a(this.e, i, z);
        int iRemaining = byteBuffer.remaining();
        int i2 = this.f.c;
        if (iRemaining < i2) {
            throw new GeneralSecurityException("Ciphertext too short");
        }
        int i3 = (iRemaining - i2) + iPosition;
        ByteBuffer byteBufferDuplicate = byteBuffer.duplicate();
        byteBufferDuplicate.limit(i3);
        ByteBuffer byteBufferDuplicate2 = byteBuffer.duplicate();
        byteBufferDuplicate2.position(i3);
        this.d.init(this.b);
        this.d.update(bArrA);
        this.d.update(byteBufferDuplicate);
        byte[] bArrCopyOf = Arrays.copyOf(this.d.doFinal(), this.f.c);
        byte[] bArr = new byte[this.f.c];
        byteBufferDuplicate2.get(bArr);
        if (!Bytes.equal(bArr, bArrCopyOf)) {
            throw new GeneralSecurityException("Tag mismatch");
        }
        byteBuffer.limit(i3);
        this.c.init(1, this.a, new IvParameterSpec(bArrA));
        this.c.doFinal(byteBuffer, byteBuffer2);
    }
}
