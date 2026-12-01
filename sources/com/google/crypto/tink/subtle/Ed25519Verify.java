package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.Ed25519;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PublicKey;
import com.google.crypto.tink.signature.internal.Ed25519VerifyJce;
import com.google.errorprone.annotations.Immutable;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class Ed25519Verify implements PublicKeyVerify {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public static final int PUBLIC_KEY_LEN = 32;
    public static final int SIGNATURE_LEN = 64;
    public final com.google.crypto.tink.util.Bytes a;
    public final byte[] b;
    public final byte[] c;

    private Ed25519Verify(byte[] bArr, byte[] bArr2, byte[] bArr3) {
        if (!FIPS.isCompatible()) {
            throw new IllegalStateException(new GeneralSecurityException("Can not use Ed25519 in FIPS-mode."));
        }
        if (bArr.length != 32) {
            jj1.h("Given public key's length is not 32.");
            throw null;
        }
        this.a = com.google.crypto.tink.util.Bytes.copyFrom(bArr);
        this.b = bArr2;
        this.c = bArr3;
        Ed25519.init();
    }

    public static PublicKeyVerify create(Ed25519PublicKey ed25519PublicKey) throws GeneralSecurityException {
        if (FIPS.isCompatible()) {
            try {
                return Ed25519VerifyJce.create(ed25519PublicKey);
            } catch (GeneralSecurityException unused) {
                return new Ed25519Verify(ed25519PublicKey.getPublicKeyBytes().toByteArray(), ed25519PublicKey.getOutputPrefix().toByteArray(), ed25519PublicKey.getParameters().getVariant().equals(Ed25519Parameters.Variant.LEGACY) ? new byte[]{0} : new byte[0]);
            }
        }
        p5.j("Can not use Ed25519 in FIPS-mode.");
        return null;
    }

    public final void a(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr.length != 64) {
            p5.j("The length of the signature is not 64.");
        } else {
            if (Ed25519.verify(bArr2, bArr, this.a.toByteArray())) {
                return;
            }
            p5.j("Signature check failed.");
        }
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.b;
        int length = bArr3.length;
        byte[] bArr4 = this.c;
        if (length == 0 && bArr4.length == 0) {
            a(bArr, bArr2);
        } else {
            if (!Util.isPrefix(bArr3, bArr)) {
                p5.j("Invalid signature (output prefix mismatch)");
                return;
            }
            if (bArr4.length != 0) {
                bArr2 = Bytes.concat(bArr2, bArr4);
            }
            a(Arrays.copyOfRange(bArr, bArr3.length, bArr.length), bArr2);
        }
    }

    public Ed25519Verify(byte[] bArr) {
        this(bArr, new byte[0], new byte[0]);
    }
}
