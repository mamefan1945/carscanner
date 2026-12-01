package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.signature.RsaSsaPkcs1Parameters;
import com.google.crypto.tink.signature.RsaSsaPkcs1PrivateKey;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.RsaSsaPkcs1VerifyJce;
import com.google.crypto.tink.subtle.Validators;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.my1;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.security.KeyFactory;
import java.security.Provider;
import java.security.Signature;
import java.security.interfaces.RSAPrivateCrtKey;
import java.security.spec.RSAPrivateCrtKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class RsaSsaPkcs1SignJce implements PublicKeySign {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public static final byte[] g = new byte[0];
    public static final byte[] h = {0};
    public static final byte[] i = {1, 2, 3};
    public final RSAPrivateCrtKey a;
    public final String b;
    public final byte[] c;
    public final byte[] d;
    public final PublicKeyVerify e;
    public final Provider f;

    public RsaSsaPkcs1SignJce(RSAPrivateCrtKey rSAPrivateCrtKey, RsaSsaPkcs1Parameters.HashType hashType, byte[] bArr, byte[] bArr2, PublicKeyVerify publicKeyVerify, Provider provider) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use RSA PKCS1.5 in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
        if (hashType != RsaSsaPkcs1Parameters.HashType.SHA256 && hashType != RsaSsaPkcs1Parameters.HashType.SHA384 && hashType != RsaSsaPkcs1Parameters.HashType.SHA512) {
            my1.i(hashType, "Unsupported hash: ");
            throw null;
        }
        Validators.validateRsaModulusSize(rSAPrivateCrtKey.getModulus().bitLength());
        Validators.validateRsaPublicExponent(rSAPrivateCrtKey.getPublicExponent());
        this.a = rSAPrivateCrtKey;
        this.b = RsaSsaPkcs1VerifyConscrypt.toRsaSsaPkcs1Algo(hashType);
        this.c = bArr;
        this.d = bArr2;
        this.e = publicKeyVerify;
        this.f = provider;
    }

    public static RsaSsaPkcs1SignJce a(RsaSsaPkcs1PrivateKey rsaSsaPkcs1PrivateKey, Provider provider) {
        RsaSsaPkcs1SignJce rsaSsaPkcs1SignJce = new RsaSsaPkcs1SignJce((RSAPrivateCrtKey) (provider != null ? KeyFactory.getInstance("RSA", provider) : EngineFactory.KEY_FACTORY.getInstance("RSA")).generatePrivate(new RSAPrivateCrtKeySpec(rsaSsaPkcs1PrivateKey.getPublicKey().getModulus(), rsaSsaPkcs1PrivateKey.getParameters().getPublicExponent(), rsaSsaPkcs1PrivateKey.getPrivateExponent().getBigInteger(InsecureSecretKeyAccess.get()), rsaSsaPkcs1PrivateKey.getPrimeP().getBigInteger(InsecureSecretKeyAccess.get()), rsaSsaPkcs1PrivateKey.getPrimeQ().getBigInteger(InsecureSecretKeyAccess.get()), rsaSsaPkcs1PrivateKey.getPrimeExponentP().getBigInteger(InsecureSecretKeyAccess.get()), rsaSsaPkcs1PrivateKey.getPrimeExponentQ().getBigInteger(InsecureSecretKeyAccess.get()), rsaSsaPkcs1PrivateKey.getCrtCoefficient().getBigInteger(InsecureSecretKeyAccess.get()))), rsaSsaPkcs1PrivateKey.getParameters().getHashType(), rsaSsaPkcs1PrivateKey.getOutputPrefix().toByteArray(), rsaSsaPkcs1PrivateKey.getParameters().getVariant().equals(RsaSsaPkcs1Parameters.Variant.LEGACY) ? h : g, provider != null ? RsaSsaPkcs1VerifyConscrypt.createWithProvider(rsaSsaPkcs1PrivateKey.getPublicKey(), provider) : RsaSsaPkcs1VerifyJce.create(rsaSsaPkcs1PrivateKey.getPublicKey()), provider);
        rsaSsaPkcs1SignJce.sign(i);
        return rsaSsaPkcs1SignJce;
    }

    public static PublicKeySign create(RsaSsaPkcs1PrivateKey rsaSsaPkcs1PrivateKey) {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = RsaSsaPkcs1VerifyConscrypt.FIPS;
        return a(rsaSsaPkcs1PrivateKey, (!Util.isAndroid() || Util.getAndroidApiLevel().intValue() > 21) ? ConscryptUtil.providerOrNull() : null);
    }

    public static PublicKeySign createWithProvider(RsaSsaPkcs1PrivateKey rsaSsaPkcs1PrivateKey, Provider provider) {
        if (provider != null) {
            return a(rsaSsaPkcs1PrivateKey, provider);
        }
        cs.h("provider must not be null");
        return null;
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public byte[] sign(byte[] bArr) throws GeneralSecurityException {
        String str = this.b;
        Provider provider = this.f;
        Signature signature = provider != null ? Signature.getInstance(str, provider) : EngineFactory.SIGNATURE.getInstance(str);
        signature.initSign(this.a);
        signature.update(bArr);
        byte[] bArr2 = this.d;
        if (bArr2.length > 0) {
            signature.update(bArr2);
        }
        byte[] bArrSign = signature.sign();
        byte[] bArr3 = this.c;
        if (bArr3.length > 0) {
            bArrSign = Bytes.concat(bArr3, bArrSign);
        }
        try {
            this.e.verify(bArrSign, bArr);
            return bArrSign;
        } catch (GeneralSecurityException e) {
            v20.j("RSA signature computation error", e);
            return null;
        }
    }
}
