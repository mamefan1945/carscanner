package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.HybridDecrypt;
import com.google.crypto.tink.HybridEncrypt;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.hybrid.internal.EciesProtoSerialization;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.EciesAeadHkdfPrivateKey;
import com.google.crypto.tink.proto.EciesAeadHkdfPublicKey;
import com.google.crypto.tink.proto.KeyData;
import defpackage.cs;
import defpackage.e4;
import defpackage.p5;
import defpackage.pq;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesAeadHkdfPrivateKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(23), EciesPrivateKey.class, HybridDecrypt.class);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new pq(22), EciesPublicKey.class, HybridEncrypt.class);
    public static final PrivateKeyManager c = LegacyKeyManagerImpl.createPrivateKeyManager(HybridConfig.ECIES_AEAD_HKDF_PRIVATE_KEY_TYPE_URL, HybridDecrypt.class, EciesAeadHkdfPrivateKey.parser());
    public static final KeyManager d = LegacyKeyManagerImpl.create(HybridConfig.ECIES_AEAD_HKDF_PUBLIC_KEY_TYPE_URL, HybridEncrypt.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, EciesAeadHkdfPublicKey.parser());
    public static final e4 e = new e4(11);

    private EciesAeadHkdfPrivateKeyManager() {
    }

    public static final KeyTemplate eciesP256HkdfHmacSha256Aes128CtrHmacSha256Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new cs((byte) 26));
    }

    public static final KeyTemplate eciesP256HkdfHmacSha256Aes128GcmTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new cs((byte) 25));
    }

    public static final KeyTemplate rawEciesP256HkdfHmacSha256Aes128CtrHmacSha256CompressedTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new cs((byte) 28));
    }

    public static final KeyTemplate rawEciesP256HkdfHmacSha256Aes128GcmCompressedTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new cs((byte) 27));
    }

    public static void registerPair(boolean z) throws GeneralSecurityException {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering ECIES Hybrid Encryption is not supported in FIPS mode");
            return;
        }
        EciesProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        EciesParameters.Builder builder = EciesParameters.builder();
        EciesParameters.CurveType curveType = EciesParameters.CurveType.NIST_P256;
        EciesParameters.Builder curveType2 = builder.setCurveType(curveType);
        EciesParameters.HashType hashType = EciesParameters.HashType.SHA256;
        EciesParameters.Builder hashType2 = curveType2.setHashType(hashType);
        EciesParameters.PointFormat pointFormat = EciesParameters.PointFormat.UNCOMPRESSED;
        EciesParameters.Builder nistCurvePointFormat = hashType2.setNistCurvePointFormat(pointFormat);
        EciesParameters.Variant variant = EciesParameters.Variant.TINK;
        EciesParameters.Builder variant2 = nistCurvePointFormat.setVariant(variant);
        AesGcmParameters.Builder tagSizeBytes = AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16);
        AesGcmParameters.Variant variant3 = AesGcmParameters.Variant.NO_PREFIX;
        map.put("ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM", variant2.setDemParameters(tagSizeBytes.setVariant(variant3).build()).build());
        EciesParameters.Builder nistCurvePointFormat2 = EciesParameters.builder().setCurveType(curveType).setHashType(hashType).setNistCurvePointFormat(pointFormat);
        EciesParameters.Variant variant4 = EciesParameters.Variant.NO_PREFIX;
        map.put("ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM_RAW", nistCurvePointFormat2.setVariant(variant4).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(variant3).build()).build());
        EciesParameters.Builder hashType3 = EciesParameters.builder().setCurveType(curveType).setHashType(hashType);
        EciesParameters.PointFormat pointFormat2 = EciesParameters.PointFormat.COMPRESSED;
        map.put("ECIES_P256_COMPRESSED_HKDF_HMAC_SHA256_AES128_GCM", hashType3.setNistCurvePointFormat(pointFormat2).setVariant(variant).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(variant3).build()).build());
        map.put("ECIES_P256_COMPRESSED_HKDF_HMAC_SHA256_AES128_GCM_RAW", EciesParameters.builder().setCurveType(curveType).setHashType(hashType).setNistCurvePointFormat(pointFormat2).setVariant(variant4).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(variant3).build()).build());
        map.put("ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM_COMPRESSED_WITHOUT_PREFIX", EciesParameters.builder().setCurveType(curveType).setHashType(hashType).setNistCurvePointFormat(pointFormat2).setVariant(variant4).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(variant3).build()).build());
        EciesParameters.Builder variant5 = EciesParameters.builder().setCurveType(curveType).setHashType(hashType).setNistCurvePointFormat(pointFormat).setVariant(variant);
        AesCtrHmacAeadParameters.Builder ivSizeBytes = AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16);
        AesCtrHmacAeadParameters.HashType hashType4 = AesCtrHmacAeadParameters.HashType.SHA256;
        AesCtrHmacAeadParameters.Builder hashType5 = ivSizeBytes.setHashType(hashType4);
        AesCtrHmacAeadParameters.Variant variant6 = AesCtrHmacAeadParameters.Variant.NO_PREFIX;
        map.put("ECIES_P256_HKDF_HMAC_SHA256_AES128_CTR_HMAC_SHA256", variant5.setDemParameters(hashType5.setVariant(variant6).build()).build());
        map.put("ECIES_P256_HKDF_HMAC_SHA256_AES128_CTR_HMAC_SHA256_RAW", EciesParameters.builder().setCurveType(curveType).setHashType(hashType).setNistCurvePointFormat(pointFormat).setVariant(variant4).setDemParameters(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16).setHashType(hashType4).setVariant(variant6).build()).build());
        map.put("ECIES_P256_COMPRESSED_HKDF_HMAC_SHA256_AES128_CTR_HMAC_SHA256", EciesParameters.builder().setCurveType(curveType).setHashType(hashType).setNistCurvePointFormat(pointFormat2).setVariant(variant).setDemParameters(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16).setHashType(hashType4).setVariant(variant6).build()).build());
        map.put("ECIES_P256_COMPRESSED_HKDF_HMAC_SHA256_AES128_CTR_HMAC_SHA256_RAW", EciesParameters.builder().setCurveType(curveType).setHashType(hashType).setNistCurvePointFormat(pointFormat2).setVariant(variant4).setDemParameters(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16).setHashType(hashType4).setVariant(variant6).build()).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutableKeyCreationRegistry.globalInstance().add(e, EciesParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManager(c, z);
        KeyManagerRegistry.globalInstance().registerKeyManager(d, false);
    }
}
