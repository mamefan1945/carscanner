package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.signature.EcdsaPrivateKey;
import com.google.errorprone.annotations.Immutable;
import java.security.interfaces.ECPrivateKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EcdsaSignJce implements PublicKeySign {
    public final com.google.crypto.tink.signature.internal.EcdsaSignJce a;

    public EcdsaSignJce(ECPrivateKey eCPrivateKey, Enums.HashType hashType, EllipticCurves.EcdsaEncoding ecdsaEncoding) {
        this.a = new com.google.crypto.tink.signature.internal.EcdsaSignJce(eCPrivateKey, hashType, ecdsaEncoding);
    }

    public static PublicKeySign create(EcdsaPrivateKey ecdsaPrivateKey) {
        return com.google.crypto.tink.signature.internal.EcdsaSignJce.create(ecdsaPrivateKey);
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public byte[] sign(byte[] bArr) {
        return this.a.sign(bArr);
    }
}
