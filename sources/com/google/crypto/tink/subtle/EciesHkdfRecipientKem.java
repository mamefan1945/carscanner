package com.google.crypto.tink.subtle;

import java.security.interfaces.ECPrivateKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesHkdfRecipientKem {
    public final ECPrivateKey a;

    public EciesHkdfRecipientKem(ECPrivateKey eCPrivateKey) {
        this.a = eCPrivateKey;
    }

    public byte[] generateKey(byte[] bArr, String str, byte[] bArr2, byte[] bArr3, int i, EllipticCurves.PointFormatType pointFormatType) {
        ECPrivateKey eCPrivateKey = this.a;
        return Hkdf.computeEciesHkdfSymmetricKey(bArr, EllipticCurves.computeSharedSecret(eCPrivateKey, EllipticCurves.getEcPublicKey(eCPrivateKey.getParams(), pointFormatType, bArr)), str, bArr2, bArr3, i);
    }
}
