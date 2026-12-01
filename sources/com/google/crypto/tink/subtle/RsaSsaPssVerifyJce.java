package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.signature.RsaSsaPssParameters;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import com.google.crypto.tink.signature.internal.RsaSsaPssVerifyConscrypt;
import com.google.errorprone.annotations.Immutable;
import defpackage.my1;
import java.security.GeneralSecurityException;
import java.security.NoSuchProviderException;
import java.security.interfaces.RSAPublicKey;
import java.security.spec.RSAPublicKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class RsaSsaPssVerifyJce implements PublicKeyVerify {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public static final EnumTypeProtoConverter b = EnumTypeProtoConverter.builder().add(Enums.HashType.SHA256, RsaSsaPssParameters.HashType.SHA256).add(Enums.HashType.SHA384, RsaSsaPssParameters.HashType.SHA384).add(Enums.HashType.SHA512, RsaSsaPssParameters.HashType.SHA512).build();
    public static final byte[] c = new byte[0];
    public static final byte[] d = {0};
    public final PublicKeyVerify a;

    public RsaSsaPssVerifyJce(RSAPublicKey rSAPublicKey, Enums.HashType hashType, Enums.HashType hashType2, int i) {
        this.a = create(RsaSsaPssPublicKey.builder().setParameters(RsaSsaPssParameters.builder().setModulusSizeBits(rSAPublicKey.getModulus().bitLength()).setPublicExponent(rSAPublicKey.getPublicExponent()).setSigHashType(a(hashType)).setMgf1HashType(a(hashType2)).setSaltLengthBytes(i).setVariant(RsaSsaPssParameters.Variant.NO_PREFIX).build()).setModulus(rSAPublicKey.getModulus()).build());
    }

    public static RsaSsaPssParameters.HashType a(Enums.HashType hashType) throws GeneralSecurityException {
        int i = g.a[hashType.ordinal()];
        if (i == 1) {
            return RsaSsaPssParameters.HashType.SHA256;
        }
        if (i == 2) {
            return RsaSsaPssParameters.HashType.SHA384;
        }
        if (i == 3) {
            return RsaSsaPssParameters.HashType.SHA512;
        }
        my1.i(hashType, "Unsupported hash: ");
        return null;
    }

    public static PublicKeyVerify create(RsaSsaPssPublicKey rsaSsaPssPublicKey) {
        try {
            return RsaSsaPssVerifyConscrypt.create(rsaSsaPssPublicKey);
        } catch (NoSuchProviderException unused) {
            RSAPublicKey rSAPublicKey = (RSAPublicKey) EngineFactory.KEY_FACTORY.getInstance("RSA").generatePublic(new RSAPublicKeySpec(rsaSsaPssPublicKey.getModulus(), rsaSsaPssPublicKey.getParameters().getPublicExponent()));
            RsaSsaPssParameters parameters = rsaSsaPssPublicKey.getParameters();
            RsaSsaPssParameters.HashType sigHashType = parameters.getSigHashType();
            EnumTypeProtoConverter enumTypeProtoConverter = b;
            return new h(rSAPublicKey, (Enums.HashType) enumTypeProtoConverter.toProtoEnum(sigHashType), (Enums.HashType) enumTypeProtoConverter.toProtoEnum(parameters.getMgf1HashType()), parameters.getSaltLengthBytes(), rsaSsaPssPublicKey.getOutputPrefix().toByteArray(), rsaSsaPssPublicKey.getParameters().getVariant().equals(RsaSsaPssParameters.Variant.LEGACY) ? d : c);
        }
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) {
        this.a.verify(bArr, bArr2);
    }
}
