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
import com.google.crypto.tink.signature.internal.RsaSsaPssProtoSerialization;
import defpackage.e4;
import defpackage.jj1;
import defpackage.p5;
import defpackage.pq;
import java.math.BigInteger;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPssSignKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(12), RsaSsaPssPrivateKey.class, PublicKeySign.class);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new pq(13), RsaSsaPssPublicKey.class, PublicKeyVerify.class);
    public static final PrivateKeyManager c = LegacyKeyManagerImpl.createPrivateKeyManager(SignatureConfig.RSA_PSS_PRIVATE_KEY_TYPE_URL, PublicKeySign.class, com.google.crypto.tink.proto.RsaSsaPssPrivateKey.parser());
    public static final KeyManager d = LegacyKeyManagerImpl.create(SignatureConfig.RSA_PSS_PUBLIC_KEY_TYPE_URL, PublicKeyVerify.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, com.google.crypto.tink.proto.RsaSsaPssPublicKey.parser());
    public static final e4 e = new e4(26);
    public static final TinkFipsUtil.AlgorithmFipsCompatibility f = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;

    private RsaSsaPssSignKeyManager() {
    }

    public static final KeyTemplate rawRsa3072PssSha256F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 25));
    }

    public static final KeyTemplate rawRsa4096PssSha512F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 26));
    }

    public static void registerPair(boolean z) {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = f;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use RSA SSA PSS in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        RsaSsaPssProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        RsaSsaPssParameters.Builder builder = RsaSsaPssParameters.builder();
        RsaSsaPssParameters.HashType hashType = RsaSsaPssParameters.HashType.SHA256;
        RsaSsaPssParameters.Builder modulusSizeBits = builder.setSigHashType(hashType).setMgf1HashType(hashType).setSaltLengthBytes(32).setModulusSizeBits(3072);
        BigInteger bigInteger = RsaSsaPssParameters.F4;
        RsaSsaPssParameters.Builder publicExponent = modulusSizeBits.setPublicExponent(bigInteger);
        RsaSsaPssParameters.Variant variant = RsaSsaPssParameters.Variant.TINK;
        map.put("RSA_SSA_PSS_3072_SHA256_F4", publicExponent.setVariant(variant).build());
        RsaSsaPssParameters.Builder publicExponent2 = RsaSsaPssParameters.builder().setSigHashType(hashType).setMgf1HashType(hashType).setSaltLengthBytes(32).setModulusSizeBits(3072).setPublicExponent(bigInteger);
        RsaSsaPssParameters.Variant variant2 = RsaSsaPssParameters.Variant.NO_PREFIX;
        map.put("RSA_SSA_PSS_3072_SHA256_F4_RAW", publicExponent2.setVariant(variant2).build());
        map.put("RSA_SSA_PSS_3072_SHA256_SHA256_32_F4", PredefinedSignatureParameters.RSA_SSA_PSS_3072_SHA256_SHA256_32_F4);
        RsaSsaPssParameters.Builder builder2 = RsaSsaPssParameters.builder();
        RsaSsaPssParameters.HashType hashType2 = RsaSsaPssParameters.HashType.SHA512;
        map.put("RSA_SSA_PSS_4096_SHA512_F4", builder2.setSigHashType(hashType2).setMgf1HashType(hashType2).setSaltLengthBytes(64).setModulusSizeBits(4096).setPublicExponent(bigInteger).setVariant(variant).build());
        map.put("RSA_SSA_PSS_4096_SHA512_F4_RAW", RsaSsaPssParameters.builder().setSigHashType(hashType2).setMgf1HashType(hashType2).setSaltLengthBytes(64).setModulusSizeBits(4096).setPublicExponent(bigInteger).setVariant(variant2).build());
        map.put("RSA_SSA_PSS_4096_SHA512_SHA512_64_F4", PredefinedSignatureParameters.RSA_SSA_PSS_4096_SHA512_SHA512_64_F4);
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutableKeyCreationRegistry.globalInstance().add(e, RsaSsaPssParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(c, algorithmFipsCompatibility, z);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(d, algorithmFipsCompatibility, false);
    }

    public static final KeyTemplate rsa3072PssSha256F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 27));
    }

    public static final KeyTemplate rsa4096PssSha512F4Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new jj1((byte) 24));
    }
}
