package defpackage;

import com.google.crypto.tink.subtle.AesGcmHkdfStreaming;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.Hkdf;
import com.google.crypto.tink.subtle.StreamSegmentDecrypter;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c5 implements StreamSegmentDecrypter {
    public SecretKeySpec a;
    public Cipher b;
    public byte[] c;
    public final /* synthetic */ AesGcmHkdfStreaming d;

    public c5(AesGcmHkdfStreaming aesGcmHkdfStreaming) {
        this.d = aesGcmHkdfStreaming;
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentDecrypter
    public final synchronized void a(byte[] bArr, ByteBuffer byteBuffer) {
        if (byteBuffer.remaining() != this.d.getHeaderLength()) {
            throw new InvalidAlgorithmParameterException("Invalid header length");
        }
        if (byteBuffer.get() != this.d.getHeaderLength()) {
            throw new GeneralSecurityException("Invalid ciphertext");
        }
        this.c = new byte[7];
        byte[] bArr2 = new byte[this.d.a];
        byteBuffer.get(bArr2);
        byteBuffer.get(this.c);
        AesGcmHkdfStreaming aesGcmHkdfStreaming = this.d;
        this.a = new SecretKeySpec(Hkdf.computeHkdf(aesGcmHkdfStreaming.e, aesGcmHkdfStreaming.f, bArr2, bArr, aesGcmHkdfStreaming.a), "AES");
        this.b = EngineFactory.CIPHER.getInstance("AES/GCM/NoPadding");
    }

    @Override // com.google.crypto.tink.subtle.StreamSegmentDecrypter
    public final synchronized void b(ByteBuffer byteBuffer, int i, boolean z, ByteBuffer byteBuffer2) {
        this.b.init(2, this.a, AesGcmHkdfStreaming.a(this.c, i, z));
        this.b.doFinal(byteBuffer, byteBuffer2);
    }
}
