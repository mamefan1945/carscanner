package com.google.crypto.tink.signature;

import com.google.crypto.tink.internal.TinkBugException;
import defpackage.oc1;
import defpackage.t31;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PredefinedSignatureParameters {
    public static final EcdsaParameters ECDSA_P256 = (EcdsaParameters) TinkBugException.exceptionIsBug(new t31((byte) 28));
    public static final EcdsaParameters ECDSA_P384 = (EcdsaParameters) TinkBugException.exceptionIsBug(new oc1((byte) 7));
    public static final EcdsaParameters ECDSA_P521 = (EcdsaParameters) TinkBugException.exceptionIsBug(new oc1((byte) 8));
    public static final EcdsaParameters ECDSA_P256_IEEE_P1363 = (EcdsaParameters) TinkBugException.exceptionIsBug(new oc1((byte) 9));
    public static final EcdsaParameters ECDSA_P384_IEEE_P1363 = (EcdsaParameters) TinkBugException.exceptionIsBug(new oc1((byte) 10));
    public static final EcdsaParameters ECDSA_P256_IEEE_P1363_WITHOUT_PREFIX = (EcdsaParameters) TinkBugException.exceptionIsBug(new oc1((byte) 11));
    public static final EcdsaParameters ECDSA_P521_IEEE_P1363 = (EcdsaParameters) TinkBugException.exceptionIsBug(new t31((byte) 29));
    public static final Ed25519Parameters ED25519 = (Ed25519Parameters) TinkBugException.exceptionIsBug(new oc1((byte) 0));
    public static final Ed25519Parameters ED25519WithRawOutput = (Ed25519Parameters) TinkBugException.exceptionIsBug(new oc1((byte) 1));
    public static final RsaSsaPkcs1Parameters RSA_SSA_PKCS1_3072_SHA256_F4 = (RsaSsaPkcs1Parameters) TinkBugException.exceptionIsBug(new oc1((byte) 2));
    public static final RsaSsaPkcs1Parameters RSA_SSA_PKCS1_3072_SHA256_F4_WITHOUT_PREFIX = (RsaSsaPkcs1Parameters) TinkBugException.exceptionIsBug(new oc1((byte) 3));
    public static final RsaSsaPkcs1Parameters RSA_SSA_PKCS1_4096_SHA512_F4 = (RsaSsaPkcs1Parameters) TinkBugException.exceptionIsBug(new oc1((byte) 4));
    public static final RsaSsaPssParameters RSA_SSA_PSS_3072_SHA256_SHA256_32_F4 = (RsaSsaPssParameters) TinkBugException.exceptionIsBug(new oc1((byte) 5));
    public static final RsaSsaPssParameters RSA_SSA_PSS_4096_SHA512_SHA512_64_F4 = (RsaSsaPssParameters) TinkBugException.exceptionIsBug(new oc1((byte) 6));

    private PredefinedSignatureParameters() {
    }
}
