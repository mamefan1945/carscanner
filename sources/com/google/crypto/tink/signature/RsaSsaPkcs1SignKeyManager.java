package com.google.crypto.tink.signature;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.signature.internal.RsaSsaPkcs1ProtoSerialization;
import defpackage.e4;
import defpackage.jj1;
import defpackage.p5;
import defpackage.pq;
import java.math.BigInteger;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPkcs1SignKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(10), RsaSsaPkcs1PrivateKey.class, PublicKeySign.class);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new pq(11), RsaSsaPkcs1PublicKey.class, PublicKeyVerify.class);
    public static final PrivateKeyManager c = LegacyKeyManagerImpl.createPrivateKeyManager(SignatureConfig.RSA_PKCS1_PRIVATE_KEY_TYPE_URL, PublicKeySign.class, com.google.crypto.tink.proto.RsaSsaPkcs1PrivateKey.parser());
    public static final KeyManager d = LegacyKeyManagerImpl.create(SignatureConfig.RSA_PKCS1_PUBLIC_KEY_TYPE_URL, PublicKeyVerify.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, com.google.crypto.tink.proto.RsaSsaPkcs1PublicKey.parser());
    public static final e4 e = new e4(25);
    public static final TinkFipsUtil.AlgorithmFipsCompatibility f = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;

    private RsaSsaPkcs1SignKeyManager() {
    }

    public static final KeyTemplate rawRsa3072SsaPkcs1Sha256F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 14));
    }

    public static final KeyTemplate rawRsa4096SsaPkcs1Sha512F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 15));
    }

    public static void registerPair(boolean z) {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = f;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use RSA SSA PKCS1 in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        RsaSsaPkcs1ProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("RSA_SSA_PKCS1_3072_SHA256_F4", PredefinedSignatureParameters.RSA_SSA_PKCS1_3072_SHA256_F4);
        RsaSsaPkcs1Parameters.Builder modulusSizeBits = RsaSsaPkcs1Parameters.builder().setHashType(RsaSsaPkcs1Parameters.HashType.SHA256).setModulusSizeBits(3072);
        BigInteger bigInteger = RsaSsaPkcs1Parameters.F4;
        RsaSsaPkcs1Parameters.Builder publicExponent = modulusSizeBits.setPublicExponent(bigInteger);
        RsaSsaPkcs1Parameters.Variant variant = RsaSsaPkcs1Parameters.Variant.NO_PREFIX;
        map.put("RSA_SSA_PKCS1_3072_SHA256_F4_RAW", publicExponent.setVariant(variant).build());
        map.put("RSA_SSA_PKCS1_3072_SHA256_F4_WITHOUT_PREFIX", PredefinedSignatureParameters.RSA_SSA_PKCS1_3072_SHA256_F4_WITHOUT_PREFIX);
        map.put("RSA_SSA_PKCS1_4096_SHA512_F4", PredefinedSignatureParameters.RSA_SSA_PKCS1_4096_SHA512_F4);
        map.put("RSA_SSA_PKCS1_4096_SHA512_F4_RAW", RsaSsaPkcs1Parameters.builder().setHashType(RsaSsaPkcs1Parameters.HashType.SHA512).setModulusSizeBits(4096).setPublicExponent(bigInteger).setVariant(variant).build());
        mutableParametersRegistryGlobalInstance.putAll(map);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutableKeyCreationRegistry.globalInstance().add(e, RsaSsaPkcs1Parameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(c, algorithmFipsCompatibility, z);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(d, algorithmFipsCompatibility, false);
    }

    public static final KeyTemplate rsa3072SsaPkcs1Sha256F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 17));
    }

    public static final KeyTemplate rsa4096SsaPkcs1Sha512F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 16));
    }
}
