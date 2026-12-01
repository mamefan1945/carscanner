package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p11;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import java.security.KeyFactory;
import java.security.KeyPair;
import java.security.KeyPairGenerator;
import java.security.NoSuchAlgorithmException;
import java.security.PrivateKey;
import java.security.Provider;
import java.security.PublicKey;
import java.security.spec.InvalidKeySpecException;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.util.Arrays;
import javax.crypto.KeyAgreement;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class X25519Conscrypt implements X25519 {
    public static final byte[] b = {48, 46, 2, 1, 0, 48, 5, 6, 3, 43, 101, 110, 4, 34, 4, 32};
    public static final byte[] c = {48, 42, 48, 5, 6, 3, 43, 101, 110, 3, 33, 0};
    public final Provider a;

    public X25519Conscrypt(Provider provider) {
        this.a = provider;
    }

    public static X25519 create() throws GeneralSecurityException {
        Provider providerProviderOrNull = ConscryptUtil.providerOrNull();
        if (providerProviderOrNull == null) {
            p5.j("Conscrypt is not available.");
            return null;
        }
        KeyFactory.getInstance("XDH", providerProviderOrNull);
        KeyAgreement.getInstance("XDH", providerProviderOrNull);
        X25519Conscrypt x25519Conscrypt = new X25519Conscrypt(providerProviderOrNull);
        x25519Conscrypt.generateKeyPair();
        return x25519Conscrypt;
    }

    @Override // com.google.crypto.tink.hybrid.internal.X25519
    public byte[] computeSharedSecret(byte[] bArr, byte[] bArr2) throws InvalidKeySpecException, NoSuchAlgorithmException, InvalidKeyException {
        Provider provider = this.a;
        KeyFactory keyFactory = KeyFactory.getInstance("XDH", provider);
        if (bArr.length != 32) {
            throw new InvalidKeyException("Invalid X25519 private key");
        }
        PrivateKey privateKeyGeneratePrivate = keyFactory.generatePrivate(new PKCS8EncodedKeySpec(Bytes.concat(b, bArr)));
        if (bArr2.length != 32) {
            throw new InvalidKeyException("Invalid X25519 public key");
        }
        PublicKey publicKeyGeneratePublic = keyFactory.generatePublic(new X509EncodedKeySpec(Bytes.concat(c, bArr2)));
        KeyAgreement keyAgreement = KeyAgreement.getInstance("XDH", provider);
        keyAgreement.init(privateKeyGeneratePrivate);
        keyAgreement.doPhase(publicKeyGeneratePublic, true);
        return keyAgreement.generateSecret();
    }

    @Override // com.google.crypto.tink.hybrid.internal.X25519
    public X25519.KeyPair generateKeyPair() throws GeneralSecurityException {
        KeyPairGenerator keyPairGenerator = KeyPairGenerator.getInstance("XDH", this.a);
        keyPairGenerator.initialize(p11.ACTION_MASK);
        KeyPair keyPairGenerateKeyPair = keyPairGenerator.generateKeyPair();
        byte[] encoded = keyPairGenerateKeyPair.getPrivate().getEncoded();
        if (encoded.length != 48) {
            p5.j("Invalid encoded private key length");
            return null;
        }
        if (!Util.isPrefix(b, encoded)) {
            p5.j("Invalid encoded private key prefix");
            return null;
        }
        byte[] bArrCopyOfRange = Arrays.copyOfRange(encoded, 16, encoded.length);
        byte[] encoded2 = keyPairGenerateKeyPair.getPublic().getEncoded();
        if (encoded2.length != 44) {
            p5.j("Invalid encoded public key length");
            return null;
        }
        if (Util.isPrefix(c, encoded2)) {
            return new X25519.KeyPair(bArrCopyOfRange, Arrays.copyOfRange(encoded2, 12, encoded2.length));
        }
        p5.j("Invalid encoded public key prefix");
        return null;
    }
}
