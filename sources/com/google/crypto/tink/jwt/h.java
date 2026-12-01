package com.google.crypto.tink.jwt;

import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.signature.RsaSsaPkcs1Parameters;
import com.google.crypto.tink.signature.RsaSsaPkcs1PublicKey;
import defpackage.my1;
import defpackage.qo0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class h {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new qo0(21), JwtRsaSsaPkcs1PublicKey.class, JwtPublicKeyVerify.class);

    public static RsaSsaPkcs1PublicKey a(JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey) {
        RsaSsaPkcs1Parameters.HashType hashType;
        RsaSsaPkcs1Parameters.Builder publicExponent = RsaSsaPkcs1Parameters.builder().setModulusSizeBits(jwtRsaSsaPkcs1PublicKey.getParameters().getModulusSizeBits()).setPublicExponent(jwtRsaSsaPkcs1PublicKey.getParameters().getPublicExponent());
        JwtRsaSsaPkcs1Parameters.Algorithm algorithm = jwtRsaSsaPkcs1PublicKey.getParameters().getAlgorithm();
        if (algorithm.equals(JwtRsaSsaPkcs1Parameters.Algorithm.RS256)) {
            hashType = RsaSsaPkcs1Parameters.HashType.SHA256;
        } else if (algorithm == JwtRsaSsaPkcs1Parameters.Algorithm.RS384) {
            hashType = RsaSsaPkcs1Parameters.HashType.SHA384;
        } else {
            if (algorithm != JwtRsaSsaPkcs1Parameters.Algorithm.RS512) {
                my1.i(algorithm, "unknown algorithm ");
                return null;
            }
            hashType = RsaSsaPkcs1Parameters.HashType.SHA512;
        }
        return RsaSsaPkcs1PublicKey.builder().setParameters(publicExponent.setHashType(hashType).setVariant(RsaSsaPkcs1Parameters.Variant.NO_PREFIX).build()).setModulus(jwtRsaSsaPkcs1PublicKey.getModulus()).build();
    }
}
