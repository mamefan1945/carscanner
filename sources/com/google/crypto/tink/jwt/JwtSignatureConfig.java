package com.google.crypto.tink.jwt;

import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.proto.RegistryConfig;
import defpackage.bp0;
import defpackage.dp0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtSignatureConfig {
    public static final String JWT_ECDSA_PRIVATE_KEY_TYPE_URL;
    public static final String JWT_ECDSA_PUBLIC_KEY_TYPE_URL;
    public static final String JWT_RSA_PKCS1_PRIVATE_KEY_TYPE_URL;
    public static final String JWT_RSA_PKCS1_PUBLIC_KEY_TYPE_URL;
    public static final String JWT_RSA_PSS_PRIVATE_KEY_TYPE_URL;
    public static final String JWT_RSA_PSS_PUBLIC_KEY_TYPE_URL;
    public static final RegistryConfig LATEST;

    static {
        PrimitiveConstructor primitiveConstructor = c.a;
        JWT_ECDSA_PUBLIC_KEY_TYPE_URL = "type.googleapis.com/google.crypto.tink.JwtEcdsaPublicKey";
        PrivateKeyManager privateKeyManager = JwtEcdsaSignKeyManager.a;
        JWT_ECDSA_PRIVATE_KEY_TYPE_URL = "type.googleapis.com/google.crypto.tink.JwtEcdsaPrivateKey";
        PrivateKeyManager privateKeyManager2 = JwtRsaSsaPkcs1SignKeyManager.a;
        JWT_RSA_PKCS1_PRIVATE_KEY_TYPE_URL = "type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PrivateKey";
        PrimitiveConstructor primitiveConstructor2 = h.a;
        JWT_RSA_PKCS1_PUBLIC_KEY_TYPE_URL = "type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PublicKey";
        PrivateKeyManager privateKeyManager3 = JwtRsaSsaPssSignKeyManager.a;
        JWT_RSA_PSS_PRIVATE_KEY_TYPE_URL = "type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPrivateKey";
        PrimitiveConstructor primitiveConstructor3 = k.a;
        JWT_RSA_PSS_PUBLIC_KEY_TYPE_URL = "type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPublicKey";
        LATEST = RegistryConfig.getDefaultInstance();
    }

    private JwtSignatureConfig() {
    }

    public static void register() throws GeneralSecurityException {
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(bp0.a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(dp0.a);
        JwtEcdsaSignKeyManager.registerPair(true);
        JwtRsaSsaPkcs1SignKeyManager.registerPair(true);
        JwtRsaSsaPssSignKeyManager.registerPair(true);
    }
}
