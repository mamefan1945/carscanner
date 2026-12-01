package com.google.crypto.tink.jwt;

import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.signature.RsaSsaPssParameters;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import defpackage.my1;
import defpackage.qo0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class k {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new qo0(29), JwtRsaSsaPssPublicKey.class, JwtPublicKeyVerify.class);

    public static RsaSsaPssParameters.HashType a(JwtRsaSsaPssParameters.Algorithm algorithm) throws GeneralSecurityException {
        if (algorithm.equals(JwtRsaSsaPssParameters.Algorithm.PS256)) {
            return RsaSsaPssParameters.HashType.SHA256;
        }
        if (algorithm == JwtRsaSsaPssParameters.Algorithm.PS384) {
            return RsaSsaPssParameters.HashType.SHA384;
        }
        if (algorithm == JwtRsaSsaPssParameters.Algorithm.PS512) {
            return RsaSsaPssParameters.HashType.SHA512;
        }
        my1.i(algorithm, "unknown algorithm ");
        return null;
    }

    public static RsaSsaPssPublicKey b(JwtRsaSsaPssPublicKey jwtRsaSsaPssPublicKey) throws GeneralSecurityException {
        int i;
        RsaSsaPssParameters.Builder mgf1HashType = RsaSsaPssParameters.builder().setModulusSizeBits(jwtRsaSsaPssPublicKey.getParameters().getModulusSizeBits()).setPublicExponent(jwtRsaSsaPssPublicKey.getParameters().getPublicExponent()).setSigHashType(a(jwtRsaSsaPssPublicKey.getParameters().getAlgorithm())).setMgf1HashType(a(jwtRsaSsaPssPublicKey.getParameters().getAlgorithm()));
        JwtRsaSsaPssParameters.Algorithm algorithm = jwtRsaSsaPssPublicKey.getParameters().getAlgorithm();
        if (algorithm.equals(JwtRsaSsaPssParameters.Algorithm.PS256)) {
            i = 32;
        } else if (algorithm == JwtRsaSsaPssParameters.Algorithm.PS384) {
            i = 48;
        } else {
            if (algorithm != JwtRsaSsaPssParameters.Algorithm.PS512) {
                my1.i(algorithm, "unknown algorithm ");
                return null;
            }
            i = 64;
        }
        return RsaSsaPssPublicKey.builder().setParameters(mgf1HashType.setSaltLengthBytes(i).setVariant(RsaSsaPssParameters.Variant.NO_PREFIX).build()).setModulus(jwtRsaSsaPssPublicKey.getModulus()).build();
    }
}
