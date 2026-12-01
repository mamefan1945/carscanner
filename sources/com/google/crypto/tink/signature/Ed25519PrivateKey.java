package com.google.crypto.tink.signature;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.Ed25519;
import com.google.crypto.tink.util.SecretBytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class Ed25519PrivateKey extends SignaturePrivateKey {
    public final Ed25519PublicKey a;
    public final SecretBytes b;

    public Ed25519PrivateKey(Ed25519PublicKey ed25519PublicKey, SecretBytes secretBytes) {
        this.a = ed25519PublicKey;
        this.b = secretBytes;
    }

    public static Ed25519PrivateKey create(Ed25519PublicKey ed25519PublicKey, SecretBytes secretBytes) throws GeneralSecurityException {
        if (ed25519PublicKey == null) {
            p5.j("Ed25519 key cannot be constructed without an Ed25519 public key");
            return null;
        }
        if (secretBytes.size() == 32) {
            if (Arrays.equals(ed25519PublicKey.getPublicKeyBytes().toByteArray(), Ed25519.scalarMultWithBaseToBytes(Ed25519.getHashedScalar(secretBytes.toByteArray(InsecureSecretKeyAccess.get()))))) {
                return new Ed25519PrivateKey(ed25519PublicKey, secretBytes);
            }
            p5.j("Ed25519 keys mismatch");
            return null;
        }
        throw new GeneralSecurityException("Ed25519 key must be constructed with key of length 32 bytes, not " + secretBytes.size());
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof Ed25519PrivateKey)) {
            return false;
        }
        Ed25519PrivateKey ed25519PrivateKey = (Ed25519PrivateKey) key;
        return ed25519PrivateKey.a.equalsKey(this.a) && this.b.equalsSecretBytes(ed25519PrivateKey.b);
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.Key
    public Ed25519Parameters getParameters() {
        return this.a.getParameters();
    }

    public SecretBytes getPrivateKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.PrivateKey
    public Ed25519PublicKey getPublicKey() {
        return this.a;
    }
}
