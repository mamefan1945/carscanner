package com.google.crypto.tink.jwt;

import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.EcdsaPublicKey;
import defpackage.my1;
import defpackage.qo0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class c {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new qo0(5), JwtEcdsaPublicKey.class, JwtPublicKeyVerify.class);

    public static EcdsaPublicKey a(JwtEcdsaPublicKey jwtEcdsaPublicKey) throws GeneralSecurityException {
        EcdsaParameters.CurveType curveType;
        EcdsaParameters.HashType hashType;
        EcdsaParameters.Builder signatureEncoding = EcdsaParameters.builder().setSignatureEncoding(EcdsaParameters.SignatureEncoding.IEEE_P1363);
        JwtEcdsaParameters parameters = jwtEcdsaPublicKey.getParameters();
        JwtEcdsaParameters.Algorithm algorithm = parameters.getAlgorithm();
        JwtEcdsaParameters.Algorithm algorithm2 = JwtEcdsaParameters.Algorithm.ES256;
        if (algorithm.equals(algorithm2)) {
            curveType = EcdsaParameters.CurveType.NIST_P256;
        } else if (parameters.getAlgorithm().equals(JwtEcdsaParameters.Algorithm.ES384)) {
            curveType = EcdsaParameters.CurveType.NIST_P384;
        } else {
            if (!parameters.getAlgorithm().equals(JwtEcdsaParameters.Algorithm.ES512)) {
                my1.i(parameters, "unknown algorithm in parameters: ");
                return null;
            }
            curveType = EcdsaParameters.CurveType.NIST_P521;
        }
        EcdsaParameters.Builder curveType2 = signatureEncoding.setCurveType(curveType);
        JwtEcdsaParameters parameters2 = jwtEcdsaPublicKey.getParameters();
        if (parameters2.getAlgorithm().equals(algorithm2)) {
            hashType = EcdsaParameters.HashType.SHA256;
        } else if (parameters2.getAlgorithm().equals(JwtEcdsaParameters.Algorithm.ES384)) {
            hashType = EcdsaParameters.HashType.SHA384;
        } else {
            if (!parameters2.getAlgorithm().equals(JwtEcdsaParameters.Algorithm.ES512)) {
                my1.i(parameters2, "unknown algorithm in parameters: ");
                return null;
            }
            hashType = EcdsaParameters.HashType.SHA512;
        }
        return EcdsaPublicKey.builder().setParameters(curveType2.setHashType(hashType).build()).setPublicPoint(jwtEcdsaPublicKey.getPublicPoint()).build();
    }
}
