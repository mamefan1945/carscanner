package com.google.crypto.tink.jwt;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.p5;
import defpackage.qo0;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtRsaSsaPssSignKeyManager {
    public static final PrivateKeyManager a = LegacyKeyManagerImpl.createPrivateKeyManager("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPrivateKey", Void.class, com.google.crypto.tink.proto.JwtRsaSsaPssPrivateKey.parser());
    public static final KeyManager b;
    public static final e4 c;
    public static final PrimitiveConstructor d;
    public static final TinkFipsUtil.AlgorithmFipsCompatibility e;

    static {
        PrimitiveConstructor primitiveConstructor = k.a;
        b = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPublicKey", Void.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, com.google.crypto.tink.proto.JwtRsaSsaPssPublicKey.parser());
        c = new e4((byte) 20);
        d = PrimitiveConstructor.create(new qo0((byte) 28), JwtRsaSsaPssPrivateKey.class, JwtPublicKeySign.class);
        e = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    }

    private JwtRsaSsaPssSignKeyManager() {
    }

    public static void registerPair(boolean z) throws GeneralSecurityException {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = e;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use RSA SSA PSS in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        ParametersSerializer parametersSerializer = i.a;
        MutableSerializationRegistry mutableSerializationRegistryGlobalInstance = MutableSerializationRegistry.globalInstance();
        mutableSerializationRegistryGlobalInstance.registerParametersSerializer(i.a);
        mutableSerializationRegistryGlobalInstance.registerParametersParser(i.b);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(i.c);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(i.d);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(i.e);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(i.f);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(k.a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(d);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        JwtRsaSsaPssParameters.Builder modulusSizeBits = JwtRsaSsaPssParameters.builder().setModulusSizeBits(2048);
        BigInteger bigInteger = JwtRsaSsaPssParameters.F4;
        JwtRsaSsaPssParameters.Builder publicExponent = modulusSizeBits.setPublicExponent(bigInteger);
        JwtRsaSsaPssParameters.Algorithm algorithm = JwtRsaSsaPssParameters.Algorithm.PS256;
        JwtRsaSsaPssParameters.Builder algorithm2 = publicExponent.setAlgorithm(algorithm);
        JwtRsaSsaPssParameters.KidStrategy kidStrategy = JwtRsaSsaPssParameters.KidStrategy.IGNORED;
        map.put("JWT_PS256_2048_F4_RAW", algorithm2.setKidStrategy(kidStrategy).build());
        JwtRsaSsaPssParameters.Builder algorithm3 = JwtRsaSsaPssParameters.builder().setModulusSizeBits(2048).setPublicExponent(bigInteger).setAlgorithm(algorithm);
        JwtRsaSsaPssParameters.KidStrategy kidStrategy2 = JwtRsaSsaPssParameters.KidStrategy.BASE64_ENCODED_KEY_ID;
        map.put("JWT_PS256_2048_F4", algorithm3.setKidStrategy(kidStrategy2).build());
        map.put("JWT_PS256_3072_F4_RAW", JwtRsaSsaPssParameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger).setAlgorithm(algorithm).setKidStrategy(kidStrategy).build());
        map.put("JWT_PS256_3072_F4", JwtRsaSsaPssParameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger).setAlgorithm(algorithm).setKidStrategy(kidStrategy2).build());
        JwtRsaSsaPssParameters.Builder publicExponent2 = JwtRsaSsaPssParameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger);
        JwtRsaSsaPssParameters.Algorithm algorithm4 = JwtRsaSsaPssParameters.Algorithm.PS384;
        map.put("JWT_PS384_3072_F4_RAW", publicExponent2.setAlgorithm(algorithm4).setKidStrategy(kidStrategy).build());
        map.put("JWT_PS384_3072_F4", JwtRsaSsaPssParameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger).setAlgorithm(algorithm4).setKidStrategy(kidStrategy2).build());
        JwtRsaSsaPssParameters.Builder publicExponent3 = JwtRsaSsaPssParameters.builder().setModulusSizeBits(4096).setPublicExponent(bigInteger);
        JwtRsaSsaPssParameters.Algorithm algorithm5 = JwtRsaSsaPssParameters.Algorithm.PS512;
        map.put("JWT_PS512_4096_F4_RAW", publicExponent3.setAlgorithm(algorithm5).setKidStrategy(kidStrategy).build());
        map.put("JWT_PS512_4096_F4", JwtRsaSsaPssParameters.builder().setModulusSizeBits(4096).setPublicExponent(bigInteger).setAlgorithm(algorithm5).setKidStrategy(kidStrategy2).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyCreationRegistry.globalInstance().add(c, JwtRsaSsaPssParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(a, algorithmFipsCompatibility, z);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(b, algorithmFipsCompatibility, false);
    }
}
