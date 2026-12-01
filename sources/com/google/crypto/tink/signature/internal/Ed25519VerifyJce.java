package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PublicKey;
import com.google.crypto.tink.subtle.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.KeyFactory;
import java.security.NoSuchProviderException;
import java.security.Provider;
import java.security.PublicKey;
import java.security.Signature;
import java.security.spec.X509EncodedKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class Ed25519VerifyJce implements PublicKeyVerify {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public static final byte[] e = {48, 42, 48, 5, 6, 3, 43, 101, 112, 3, 33, 0};
    public final PublicKey a;
    public final byte[] b;
    public final byte[] c;
    public final Provider d;

    public Ed25519VerifyJce(byte[] bArr, byte[] bArr2, byte[] bArr3, Provider provider) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use Ed25519 in FIPS-mode.");
            throw null;
        }
        if (bArr.length != 32) {
            jj1.h("Given public key's length is not 32.");
            throw null;
        }
        this.a = KeyFactory.getInstance("Ed25519", provider).generatePublic(new X509EncodedKeySpec(Bytes.concat(e, bArr)));
        this.b = bArr2;
        this.c = bArr3;
        this.d = provider;
    }

    public static PublicKeyVerify create(Ed25519PublicKey ed25519PublicKey) throws NoSuchProviderException {
        Provider providerProviderOrNull = ConscryptUtil.providerOrNull();
        if (providerProviderOrNull != null) {
            return createWithProvider(ed25519PublicKey, providerProviderOrNull);
        }
        throw new NoSuchProviderException("Ed25519VerifyJce requires the Conscrypt provider.");
    }

    public static PublicKeyVerify createWithProvider(Ed25519PublicKey ed25519PublicKey, Provider provider) throws GeneralSecurityException {
        if (FIPS.isCompatible()) {
            return new Ed25519VerifyJce(ed25519PublicKey.getPublicKeyBytes().toByteArray(), ed25519PublicKey.getOutputPrefix().toByteArray(), ed25519PublicKey.getParameters().getVariant().equals(Ed25519Parameters.Variant.LEGACY) ? new byte[]{0} : new byte[0], provider);
        }
        p5.j("Can not use Ed25519 in FIPS-mode.");
        return null;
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

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        boolean zVerify;
        int length = bArr.length;
        byte[] bArr3 = this.b;
        if (length != bArr3.length + 64) {
            p5.j("Invalid signature length: 64");
            return;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Invalid signature (output prefix mismatch)");
            return;
        }
        Signature signature = Signature.getInstance("Ed25519", this.d);
        signature.initVerify(this.a);
        signature.update(bArr2);
        signature.update(this.c);
        try {
            zVerify = signature.verify(bArr, bArr3.length, 64);
        } catch (RuntimeException unused) {
            zVerify = false;
        }
        if (zVerify) {
            return;
        }
        p5.j("Signature check failed.");
    }
}
