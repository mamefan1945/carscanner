package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PrivateKey;
import com.google.crypto.tink.subtle.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import java.security.KeyFactory;
import java.security.NoSuchAlgorithmException;
import java.security.NoSuchProviderException;
import java.security.PrivateKey;
import java.security.Provider;
import java.security.Signature;
import java.security.SignatureException;
import java.security.spec.PKCS8EncodedKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class Ed25519SignJce implements PublicKeySign {
    public static final int SECRET_KEY_LEN = 32;
    public static final int SIGNATURE_LEN = 64;
    public final byte[] a;
    public final byte[] b;
    public final PrivateKey c;
    public final Provider d;
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public static final byte[] e = {48, 46, 2, 1, 0, 48, 5, 6, 3, 43, 101, 112, 4, 34, 4, 32};

    private Ed25519SignJce(byte[] bArr, byte[] bArr2, byte[] bArr3, Provider provider) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use Ed25519 in FIPS-mode.");
            throw null;
        }
        this.a = bArr2;
        this.b = bArr3;
        this.d = provider;
        if (bArr.length == 32) {
            this.c = KeyFactory.getInstance("Ed25519", provider).generatePrivate(new PKCS8EncodedKeySpec(Bytes.concat(e, bArr)));
        } else {
            jj1.h("Given private key's length is not 32");
            throw null;
        }
    }

    public static PublicKeySign create(Ed25519PrivateKey ed25519PrivateKey) throws NoSuchProviderException {
        Provider providerProviderOrNull = ConscryptUtil.providerOrNull();
        if (providerProviderOrNull != null) {
            return createWithProvider(ed25519PrivateKey, providerProviderOrNull);
        }
        throw new NoSuchProviderException("Ed25519SignJce requires the Conscrypt provider.");
    }

    public static PublicKeySign createWithProvider(Ed25519PrivateKey ed25519PrivateKey, Provider provider) {
        return new Ed25519SignJce(ed25519PrivateKey.getPrivateKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), ed25519PrivateKey.getOutputPrefix().toByteArray(), ed25519PrivateKey.getParameters().getVariant().equals(Ed25519Parameters.Variant.LEGACY) ? new byte[]{0} : new byte[0], provider);
    }

    public static boolean isSupported() {
        Provider providerProviderOrNull = ConscryptUtil.providerOrNull();
        if (providerProviderOrNull == null) {
            return false;
        }
        try {
            KeyFactory.getInstance("Ed25519", providerProviderOrNull);
            Signature.getInstance("Ed25519", providerProviderOrNull);
            return true;
        } catch (GeneralSecurityException unused) {
            return false;
        }
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public byte[] sign(byte[] bArr) throws NoSuchAlgorithmException, SignatureException, InvalidKeyException {
        Signature signature = Signature.getInstance("Ed25519", this.d);
        signature.initSign(this.c);
        signature.update(bArr);
        signature.update(this.b);
        byte[] bArrSign = signature.sign();
        byte[] bArr2 = this.a;
        return bArr2.length == 0 ? bArrSign : Bytes.concat(bArr2, bArrSign);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public Ed25519SignJce(byte[] bArr) throws NoSuchProviderException {
        byte[] bArr2 = new byte[0];
        byte[] bArr3 = new byte[0];
        Provider providerProviderOrNull = ConscryptUtil.providerOrNull();
        if (providerProviderOrNull != null) {
            this(bArr, bArr2, bArr3, providerProviderOrNull);
            return;
        }
        throw new NoSuchProviderException("Ed25519SignJce requires the Conscrypt provider.");
    }
}
