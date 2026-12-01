package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.signature.RsaSsaPkcs1Parameters;
import com.google.crypto.tink.signature.RsaSsaPkcs1PublicKey;
import com.google.crypto.tink.signature.internal.RsaSsaPkcs1VerifyConscrypt;
import com.google.errorprone.annotations.Immutable;
import defpackage.my1;
import java.security.GeneralSecurityException;
import java.security.NoSuchProviderException;
import java.security.interfaces.RSAPublicKey;
import java.security.spec.RSAPublicKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class RsaSsaPkcs1VerifyJce implements PublicKeyVerify {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public static final byte[] b = new byte[0];
    public static final byte[] c = {0};
    public static final EnumTypeProtoConverter d = EnumTypeProtoConverter.builder().add(Enums.HashType.SHA256, RsaSsaPkcs1Parameters.HashType.SHA256).add(Enums.HashType.SHA384, RsaSsaPkcs1Parameters.HashType.SHA384).add(Enums.HashType.SHA512, RsaSsaPkcs1Parameters.HashType.SHA512).build();
    public final PublicKeyVerify a;

    public RsaSsaPkcs1VerifyJce(RSAPublicKey rSAPublicKey, Enums.HashType hashType) throws GeneralSecurityException {
        RsaSsaPkcs1Parameters.HashType hashType2;
        RsaSsaPkcs1Parameters.Builder publicExponent = RsaSsaPkcs1Parameters.builder().setModulusSizeBits(rSAPublicKey.getModulus().bitLength()).setPublicExponent(rSAPublicKey.getPublicExponent());
        int i = c.a[hashType.ordinal()];
        if (i == 1) {
            hashType2 = RsaSsaPkcs1Parameters.HashType.SHA256;
        } else if (i == 2) {
            hashType2 = RsaSsaPkcs1Parameters.HashType.SHA384;
        } else {
            if (i != 3) {
                my1.i(hashType, "Unsupported hash: ");
                throw null;
            }
            hashType2 = RsaSsaPkcs1Parameters.HashType.SHA512;
        }
        this.a = create(RsaSsaPkcs1PublicKey.builder().setParameters(publicExponent.setHashType(hashType2).setVariant(RsaSsaPkcs1Parameters.Variant.NO_PREFIX).build()).setModulus(rSAPublicKey.getModulus()).build());
    }

    public static PublicKeyVerify create(RsaSsaPkcs1PublicKey rsaSsaPkcs1PublicKey) {
        try {
            return RsaSsaPkcs1VerifyConscrypt.create(rsaSsaPkcs1PublicKey);
        } catch (NoSuchProviderException unused) {
            return new d((RSAPublicKey) EngineFactory.KEY_FACTORY.getInstance("RSA").generatePublic(new RSAPublicKeySpec(rsaSsaPkcs1PublicKey.getModulus(), rsaSsaPkcs1PublicKey.getParameters().getPublicExponent())), (Enums.HashType) d.toProtoEnum(rsaSsaPkcs1PublicKey.getParameters().getHashType()), rsaSsaPkcs1PublicKey.getOutputPrefix().toByteArray(), rsaSsaPkcs1PublicKey.getParameters().getVariant().equals(RsaSsaPkcs1Parameters.Variant.LEGACY) ? c : b);
        }
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) {
        this.a.verify(bArr, bArr2);
    }
}
