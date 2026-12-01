package com.google.crypto.tink.jwt;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.util.SecretBigInteger;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class JwtEcdsaPrivateKey extends JwtSignaturePrivateKey {
    public final SecretBigInteger privateKeyValue;
    public final JwtEcdsaPublicKey publicKey;

    public JwtEcdsaPrivateKey(JwtEcdsaPublicKey jwtEcdsaPublicKey, SecretBigInteger secretBigInteger) {
        this.publicKey = jwtEcdsaPublicKey;
        this.privateKeyValue = secretBigInteger;
    }

    public static JwtEcdsaPrivateKey create(JwtEcdsaPublicKey jwtEcdsaPublicKey, SecretBigInteger secretBigInteger) throws GeneralSecurityException {
        BigInteger bigInteger = secretBigInteger.getBigInteger(InsecureSecretKeyAccess.get());
        ECPoint publicPoint = jwtEcdsaPublicKey.getPublicPoint();
        JwtEcdsaParameters.Algorithm algorithm = jwtEcdsaPublicKey.getParameters().getAlgorithm();
        BigInteger order = algorithm.b.getOrder();
        if (bigInteger.signum() <= 0 || bigInteger.compareTo(order) >= 0) {
            p5.j("Invalid private value");
            return null;
        }
        if (EllipticCurvesUtil.multiplyByGenerator(bigInteger, algorithm.b).equals(publicPoint)) {
            return new JwtEcdsaPrivateKey(jwtEcdsaPublicKey, secretBigInteger);
        }
        p5.j("Invalid private value");
        return null;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof JwtEcdsaPrivateKey)) {
            return false;
        }
        JwtEcdsaPrivateKey jwtEcdsaPrivateKey = (JwtEcdsaPrivateKey) key;
        return jwtEcdsaPrivateKey.publicKey.equalsKey(this.publicKey) && this.privateKeyValue.equalsSecretBigInteger(jwtEcdsaPrivateKey.privateKeyValue);
    }

    @Override // com.google.crypto.tink.jwt.JwtSignaturePrivateKey, com.google.crypto.tink.Key
    public JwtEcdsaParameters getParameters() {
        return this.publicKey.getParameters();
    }

    public SecretBigInteger getPrivateValue() {
        return this.privateKeyValue;
    }

    @Override // com.google.crypto.tink.jwt.JwtSignaturePrivateKey, com.google.crypto.tink.PrivateKey
    public JwtEcdsaPublicKey getPublicKey() {
        return this.publicKey;
    }
}
