package defpackage;

import com.google.crypto.tink.aead.internal.InsecureNonceAesGcmJce;
import com.google.crypto.tink.hybrid.internal.HpkeAead;
import com.google.crypto.tink.hybrid.internal.HpkeUtil;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i5 implements HpkeAead {
    public final byte a;

    /* JADX WARN: Multi-variable type inference failed */
    public i5(int i) throws InvalidAlgorithmParameterException {
        if (i != 16 && i != 32) {
            throw new InvalidAlgorithmParameterException(b2.j(i, "Unsupported key length: "));
        }
        this.a = i;
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public final byte[] a(byte[] bArr, byte[] bArr2, byte[] bArr3, int i, byte[] bArr4) throws InvalidAlgorithmParameterException {
        if (bArr.length == this.a) {
            return new InsecureNonceAesGcmJce(bArr).decrypt(bArr2, bArr3, i, bArr4);
        }
        throw new InvalidAlgorithmParameterException("Unexpected key length: " + bArr.length);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public final byte[] b(byte[] bArr, byte[] bArr2, byte[] bArr3, int i, byte[] bArr4) throws InvalidAlgorithmParameterException {
        if (bArr.length == this.a) {
            return new InsecureNonceAesGcmJce(bArr).encrypt(bArr2, bArr3, i, bArr4);
        }
        throw new InvalidAlgorithmParameterException("Unexpected key length: " + bArr.length);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public final byte[] d(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4) {
        return b(bArr, bArr2, bArr3, 0, bArr4);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public final int e() {
        return this.a;
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public final byte[] g() throws GeneralSecurityException {
        byte b = this.a;
        if (b == 16) {
            return HpkeUtil.AES_128_GCM_AEAD_ID;
        }
        if (b == 32) {
            return HpkeUtil.AES_256_GCM_AEAD_ID;
        }
        p5.j("Could not determine HPKE AEAD ID");
        return null;
    }
}
