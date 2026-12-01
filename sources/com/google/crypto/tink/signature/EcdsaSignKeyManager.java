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
import com.google.crypto.tink.signature.internal.EcdsaProtoSerialization;
import defpackage.cs;
import defpackage.e4;
import defpackage.p5;
import defpackage.pq;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EcdsaSignKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(3), EcdsaPrivateKey.class, PublicKeySign.class);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new pq(4), EcdsaPublicKey.class, PublicKeyVerify.class);
    public static final PrivateKeyManager c = LegacyKeyManagerImpl.createPrivateKeyManager(SignatureConfig.ECDSA_PRIVATE_KEY_TYPE_URL, PublicKeySign.class, com.google.crypto.tink.proto.EcdsaPrivateKey.parser());
    public static final KeyManager d = LegacyKeyManagerImpl.create(SignatureConfig.ECDSA_PUBLIC_KEY_TYPE_URL, PublicKeyVerify.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, com.google.crypto.tink.proto.EcdsaPublicKey.parser());
    public static final e4 e = new e4(10);
    public static final TinkFipsUtil.AlgorithmFipsCompatibility f = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;

    private EcdsaSignKeyManager() {
    }

    public static final KeyTemplate ecdsaP256Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new cs((byte) 23));
    }

    public static final KeyTemplate rawEcdsaP256Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new cs((byte) 24));
    }

    public static void registerPair(boolean z) {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = f;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use ECDSA in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        EcdsaProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("ECDSA_P256", PredefinedSignatureParameters.ECDSA_P256);
        map.put("ECDSA_P256_IEEE_P1363", PredefinedSignatureParameters.ECDSA_P256_IEEE_P1363);
        map.put("ECDSA_P256_RAW", EcdsaParameters.builder().setHashType(EcdsaParameters.HashType.SHA256).setCurveType(EcdsaParameters.CurveType.NIST_P256).setSignatureEncoding(EcdsaParameters.SignatureEncoding.IEEE_P1363).setVariant(EcdsaParameters.Variant.NO_PREFIX).build());
        map.put("ECDSA_P256_IEEE_P1363_WITHOUT_PREFIX", PredefinedSignatureParameters.ECDSA_P256_IEEE_P1363_WITHOUT_PREFIX);
        map.put("ECDSA_P384", PredefinedSignatureParameters.ECDSA_P384);
        map.put("ECDSA_P384_IEEE_P1363", PredefinedSignatureParameters.ECDSA_P384_IEEE_P1363);
        EcdsaParameters.Builder hashType = EcdsaParameters.builder().setHashType(EcdsaParameters.HashType.SHA512);
        EcdsaParameters.CurveType curveType = EcdsaParameters.CurveType.NIST_P384;
        EcdsaParameters.Builder curveType2 = hashType.setCurveType(curveType);
        EcdsaParameters.SignatureEncoding signatureEncoding = EcdsaParameters.SignatureEncoding.DER;
        EcdsaParameters.Builder signatureEncoding2 = curveType2.setSignatureEncoding(signatureEncoding);
        EcdsaParameters.Variant variant = EcdsaParameters.Variant.TINK;
        map.put("ECDSA_P384_SHA512", signatureEncoding2.setVariant(variant).build());
        map.put("ECDSA_P384_SHA384", EcdsaParameters.builder().setHashType(EcdsaParameters.HashType.SHA384).setCurveType(curveType).setSignatureEncoding(signatureEncoding).setVariant(variant).build());
        map.put("ECDSA_P521", PredefinedSignatureParameters.ECDSA_P521);
        map.put("ECDSA_P521_IEEE_P1363", PredefinedSignatureParameters.ECDSA_P521_IEEE_P1363);
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutableKeyCreationRegistry.globalInstance().add(e, EcdsaParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(c, algorithmFipsCompatibility, z);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(d, algorithmFipsCompatibility, false);
    }
}
