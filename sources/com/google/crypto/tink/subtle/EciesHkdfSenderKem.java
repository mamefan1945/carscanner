package com.google.crypto.tink.subtle;

import defpackage.cs;
import java.security.GeneralSecurityException;
import java.security.KeyPair;
import java.security.interfaces.ECPrivateKey;
import java.security.interfaces.ECPublicKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesHkdfSenderKem {
    public final ECPublicKey a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class KemKey {
        public final com.google.crypto.tink.util.Bytes a;
        public final com.google.crypto.tink.util.Bytes b;

        public KemKey(byte[] bArr, byte[] bArr2) {
            if (bArr == null) {
                cs.h("KemBytes must be non-null");
                throw null;
            }
            if (bArr2 == null) {
                cs.h("symmetricKey must be non-null");
                throw null;
            }
            this.a = com.google.crypto.tink.util.Bytes.copyFrom(bArr);
            this.b = com.google.crypto.tink.util.Bytes.copyFrom(bArr2);
        }

        public byte[] getKemBytes() {
            return this.a.toByteArray();
        }

        public byte[] getSymmetricKey() {
            return this.b.toByteArray();
        }
    }

    public EciesHkdfSenderKem(ECPublicKey eCPublicKey) {
        this.a = eCPublicKey;
    }

    public KemKey generateKey(String str, byte[] bArr, byte[] bArr2, int i, EllipticCurves.PointFormatType pointFormatType) throws GeneralSecurityException {
        ECPublicKey eCPublicKey = this.a;
        KeyPair keyPairGenerateKeyPair = EllipticCurves.generateKeyPair(eCPublicKey.getParams());
        ECPublicKey eCPublicKey2 = (ECPublicKey) keyPairGenerateKeyPair.getPublic();
        byte[] bArrComputeSharedSecret = EllipticCurves.computeSharedSecret((ECPrivateKey) keyPairGenerateKeyPair.getPrivate(), eCPublicKey);
        byte[] bArrPointEncode = EllipticCurves.pointEncode(eCPublicKey2.getParams().getCurve(), pointFormatType, eCPublicKey2.getW());
        return new KemKey(bArrPointEncode, Hkdf.computeEciesHkdfSymmetricKey(bArrPointEncode, bArrComputeSharedSecret, str, bArr, bArr2, i));
    }
}
