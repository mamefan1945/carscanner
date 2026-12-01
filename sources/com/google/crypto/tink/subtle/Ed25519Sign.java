package com.google.crypto.tink.subtle;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.Ed25519;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PrivateKey;
import com.google.crypto.tink.signature.internal.Ed25519SignJce;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Ed25519Sign implements PublicKeySign {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public static final int SECRET_KEY_LEN = 32;
    public final byte[] a;
    public final byte[] b;
    public final byte[] c;
    public final byte[] d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class KeyPair {
        public final byte[] a;
        public final byte[] b;

        public KeyPair(byte[] bArr, byte[] bArr2) {
            this.a = bArr;
            this.b = bArr2;
        }

        public static KeyPair newKeyPair() {
            return newKeyPairFromSeed(Random.randBytes(32));
        }

        public static KeyPair newKeyPairFromSeed(byte[] bArr) {
            if (bArr.length == 32) {
                return new KeyPair(Ed25519.scalarMultWithBaseToBytes(Ed25519.getHashedScalar(bArr)), bArr);
            }
            jj1.h("Given secret seed length is not 32");
            return null;
        }

        public byte[] getPrivateKey() {
            byte[] bArr = this.b;
            return Arrays.copyOf(bArr, bArr.length);
        }

        public byte[] getPublicKey() {
            byte[] bArr = this.a;
            return Arrays.copyOf(bArr, bArr.length);
        }
    }

    private Ed25519Sign(byte[] bArr, byte[] bArr2, byte[] bArr3) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use Ed25519 in FIPS-mode.");
            throw null;
        }
        if (bArr.length != 32) {
            jj1.h("Given private key's length is not 32");
            throw null;
        }
        byte[] hashedScalar = Ed25519.getHashedScalar(bArr);
        this.a = hashedScalar;
        this.b = Ed25519.scalarMultWithBaseToBytes(hashedScalar);
        this.c = bArr2;
        this.d = bArr3;
    }

    public static PublicKeySign create(Ed25519PrivateKey ed25519PrivateKey) throws GeneralSecurityException {
        if (FIPS.isCompatible()) {
            try {
                return Ed25519SignJce.create(ed25519PrivateKey);
            } catch (GeneralSecurityException unused) {
                return new Ed25519Sign(ed25519PrivateKey.getPrivateKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), ed25519PrivateKey.getOutputPrefix().toByteArray(), ed25519PrivateKey.getParameters().getVariant().equals(Ed25519Parameters.Variant.LEGACY) ? new byte[]{0} : new byte[0]);
            }
        }
        p5.j("Can not use Ed25519 in FIPS-mode.");
        return null;
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public byte[] sign(byte[] bArr) {
        byte[] bArr2 = this.d;
        int length = bArr2.length;
        byte[] bArr3 = this.a;
        byte[] bArr4 = this.b;
        byte[] bArrSign = length == 0 ? Ed25519.sign(bArr, bArr4, bArr3) : Ed25519.sign(Bytes.concat(bArr, bArr2), bArr4, bArr3);
        byte[] bArr5 = this.c;
        return bArr5.length == 0 ? bArrSign : Bytes.concat(bArr5, bArrSign);
    }

    public Ed25519Sign(byte[] bArr) {
        this(bArr, new byte[0], new byte[0]);
    }
}
