package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.signature.RsaSsaPssParameters;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import com.google.crypto.tink.subtle.Validators;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.security.KeyFactory;
import java.security.NoSuchProviderException;
import java.security.Provider;
import java.security.Signature;
import java.security.interfaces.RSAPublicKey;
import java.security.spec.MGF1ParameterSpec;
import java.security.spec.PSSParameterSpec;
import java.security.spec.RSAPublicKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class RsaSsaPssVerifyConscrypt implements PublicKeyVerify {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public static final byte[] g = new byte[0];
    public static final byte[] h = {0};
    public final RSAPublicKey a;
    public final String b;
    public final PSSParameterSpec c;
    public final byte[] d;
    public final byte[] e;
    public final Provider f;

    public RsaSsaPssVerifyConscrypt(RSAPublicKey rSAPublicKey, RsaSsaPssParameters.HashType hashType, RsaSsaPssParameters.HashType hashType2, int i, byte[] bArr, byte[] bArr2, Provider provider) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Cannot use RSA SSA PSS in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
        if (!hashType.equals(hashType2)) {
            p5.j("sigHash and mgf1Hash must be the same");
            throw null;
        }
        Validators.validateRsaModulusSize(rSAPublicKey.getModulus().bitLength());
        Validators.validateRsaPublicExponent(rSAPublicKey.getPublicExponent());
        this.a = rSAPublicKey;
        this.b = a(hashType);
        this.c = b(hashType, hashType2, i);
        this.d = bArr;
        this.e = bArr2;
        this.f = provider;
    }

    public static String a(RsaSsaPssParameters.HashType hashType) {
        if (hashType == RsaSsaPssParameters.HashType.SHA256) {
            return "SHA256withRSA/PSS";
        }
        if (hashType == RsaSsaPssParameters.HashType.SHA384) {
            return "SHA384withRSA/PSS";
        }
        if (hashType == RsaSsaPssParameters.HashType.SHA512) {
            return "SHA512withRSA/PSS";
        }
        v20.k(hashType, "Unsupported hash: ");
        return null;
    }

    public static PSSParameterSpec b(RsaSsaPssParameters.HashType hashType, RsaSsaPssParameters.HashType hashType2, int i) {
        String str;
        MGF1ParameterSpec mGF1ParameterSpec;
        RsaSsaPssParameters.HashType hashType3 = RsaSsaPssParameters.HashType.SHA256;
        if (hashType == hashType3) {
            str = "SHA-256";
        } else if (hashType == RsaSsaPssParameters.HashType.SHA384) {
            str = "SHA-384";
        } else {
            if (hashType != RsaSsaPssParameters.HashType.SHA512) {
                v20.k(hashType, "Unsupported MD hash: ");
                return null;
            }
            str = "SHA-512";
        }
        if (hashType2 == hashType3) {
            mGF1ParameterSpec = MGF1ParameterSpec.SHA256;
        } else if (hashType2 == RsaSsaPssParameters.HashType.SHA384) {
            mGF1ParameterSpec = MGF1ParameterSpec.SHA384;
        } else {
            if (hashType2 != RsaSsaPssParameters.HashType.SHA512) {
                v20.k(hashType2, "Unsupported MGF1 hash: ");
                return null;
            }
            mGF1ParameterSpec = MGF1ParameterSpec.SHA512;
        }
        return new PSSParameterSpec(str, "MGF1", mGF1ParameterSpec, i, 1);
    }

    public static PublicKeyVerify create(RsaSsaPssPublicKey rsaSsaPssPublicKey) {
        return createWithProvider(rsaSsaPssPublicKey, (!Util.isAndroid() || Util.getAndroidApiLevel().intValue() > 23) ? ConscryptUtil.providerOrNull() : null);
    }

    public static PublicKeyVerify createWithProvider(RsaSsaPssPublicKey rsaSsaPssPublicKey, Provider provider) throws NoSuchProviderException {
        if (provider == null) {
            throw new NoSuchProviderException("RSA SSA PSS using Conscrypt is not supported.");
        }
        RSAPublicKey rSAPublicKey = (RSAPublicKey) KeyFactory.getInstance("RSA", provider).generatePublic(new RSAPublicKeySpec(rsaSsaPssPublicKey.getModulus(), rsaSsaPssPublicKey.getParameters().getPublicExponent()));
        RsaSsaPssParameters parameters = rsaSsaPssPublicKey.getParameters();
        return new RsaSsaPssVerifyConscrypt(rSAPublicKey, parameters.getSigHashType(), parameters.getMgf1HashType(), parameters.getSaltLengthBytes(), rsaSsaPssPublicKey.getOutputPrefix().toByteArray(), rsaSsaPssPublicKey.getParameters().getVariant().equals(RsaSsaPssParameters.Variant.LEGACY) ? h : g, provider);
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.d;
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Invalid signature (output prefix mismatch)");
            return;
        }
        Signature signature = Signature.getInstance(this.b, this.f);
        signature.initVerify(this.a);
        signature.setParameter(this.c);
        signature.update(bArr2);
        byte[] bArr4 = this.e;
        if (bArr4.length > 0) {
            signature.update(bArr4);
        }
        if (signature.verify(bArr, bArr3.length, bArr.length - bArr3.length)) {
            return;
        }
        p5.j("signature verification failed");
    }
}
