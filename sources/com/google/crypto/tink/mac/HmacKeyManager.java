package com.google.crypto.tink.mac;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.Mac;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableKeyDerivationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.mac.internal.HmacProtoSerialization;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.gi0;
import defpackage.l4;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HmacKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new p5((byte) 29), HmacKey.class, ChunkedMac.class);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new p5((byte) 26), HmacKey.class, Mac.class);
    public static final KeyManager c = LegacyKeyManagerImpl.create(MacConfig.HMAC_TYPE_URL, Mac.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.HmacKey.parser());
    public static final l4 d = new l4(6);
    public static final e4 e = new e4(14);
    public static final TinkFipsUtil.AlgorithmFipsCompatibility f = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;

    private HmacKeyManager() {
    }

    public static final KeyTemplate hmacSha256HalfDigestTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new gi0((byte) 1));
    }

    public static final KeyTemplate hmacSha256Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new gi0((byte) 0));
    }

    public static final KeyTemplate hmacSha512HalfDigestTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new v20((byte) 29));
    }

    public static final KeyTemplate hmacSha512Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new v20((byte) 28));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = f;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use HMAC in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        HmacProtoSerialization.register();
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("HMAC_SHA256_128BITTAG", PredefinedMacParameters.HMAC_SHA256_128BITTAG);
        HmacParameters.Builder tagSizeBytes = HmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(16);
        HmacParameters.Variant variant = HmacParameters.Variant.NO_PREFIX;
        HmacParameters.Builder variant2 = tagSizeBytes.setVariant(variant);
        HmacParameters.HashType hashType = HmacParameters.HashType.SHA256;
        map.put("HMAC_SHA256_128BITTAG_RAW", variant2.setHashType(hashType).build());
        HmacParameters.Builder tagSizeBytes2 = HmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(32);
        HmacParameters.Variant variant3 = HmacParameters.Variant.TINK;
        map.put("HMAC_SHA256_256BITTAG", tagSizeBytes2.setVariant(variant3).setHashType(hashType).build());
        map.put("HMAC_SHA256_256BITTAG_RAW", HmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(32).setVariant(variant).setHashType(hashType).build());
        HmacParameters.Builder variant4 = HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(16).setVariant(variant3);
        HmacParameters.HashType hashType2 = HmacParameters.HashType.SHA512;
        map.put("HMAC_SHA512_128BITTAG", variant4.setHashType(hashType2).build());
        map.put("HMAC_SHA512_128BITTAG_RAW", HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(16).setVariant(variant).setHashType(hashType2).build());
        map.put("HMAC_SHA512_256BITTAG", HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(32).setVariant(variant3).setHashType(hashType2).build());
        map.put("HMAC_SHA512_256BITTAG_RAW", HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(32).setVariant(variant).setHashType(hashType2).build());
        map.put("HMAC_SHA512_512BITTAG", PredefinedMacParameters.HMAC_SHA512_512BITTAG);
        map.put("HMAC_SHA512_512BITTAG_RAW", HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(64).setVariant(variant).setHashType(hashType2).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyCreationRegistry.globalInstance().add(e, HmacParameters.class);
        MutableKeyDerivationRegistry.globalInstance().add(d, HmacParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(c, algorithmFipsCompatibility, z);
    }
}
