package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.signature.EcdsaPublicKey;
import com.google.errorprone.annotations.Immutable;
import java.security.interfaces.ECPublicKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EcdsaVerifyJce implements PublicKeyVerify {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public final com.google.crypto.tink.signature.internal.EcdsaVerifyJce a;

    public EcdsaVerifyJce(ECPublicKey eCPublicKey, Enums.HashType hashType, EllipticCurves.EcdsaEncoding ecdsaEncoding) {
        this.a = new com.google.crypto.tink.signature.internal.EcdsaVerifyJce(eCPublicKey, hashType, ecdsaEncoding);
    }

    public static PublicKeyVerify create(EcdsaPublicKey ecdsaPublicKey) {
        return com.google.crypto.tink.signature.internal.EcdsaVerifyJce.create(ecdsaPublicKey);
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) {
        this.a.verify(bArr, bArr2);
    }
}
