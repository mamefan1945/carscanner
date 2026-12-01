package com.google.crypto.tink.signature;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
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
public final class EcdsaPrivateKey extends SignaturePrivateKey {
    public final EcdsaPublicKey a;
    public final SecretBigInteger b;

    public EcdsaPrivateKey(EcdsaPublicKey ecdsaPublicKey, SecretBigInteger secretBigInteger) {
        this.a = ecdsaPublicKey;
        this.b = secretBigInteger;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof EcdsaPrivateKey)) {
            return false;
        }
        EcdsaPrivateKey ecdsaPrivateKey = (EcdsaPrivateKey) key;
        return ecdsaPrivateKey.a.equalsKey(this.a) && this.b.equalsSecretBigInteger(ecdsaPrivateKey.b);
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.Key
    public final Parameters getParameters() {
        return this.a.getParameters();
    }

    public SecretBigInteger getPrivateValue() {
        return this.b;
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.PrivateKey
    public EcdsaPublicKey getPublicKey() {
        return this.a;
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.Key
    public final SignatureParameters getParameters() {
        return this.a.getParameters();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public EcdsaPublicKey a;
        public SecretBigInteger b;

        private Builder() {
            this.a = null;
            this.b = null;
        }

        public EcdsaPrivateKey build() throws GeneralSecurityException {
            if (this.a == null) {
                p5.j("Cannot build without a ecdsa public key");
                return null;
            }
            SecretBigInteger secretBigInteger = this.b;
            if (secretBigInteger == null) {
                p5.j("Cannot build without a private value");
                return null;
            }
            BigInteger bigInteger = secretBigInteger.getBigInteger(InsecureSecretKeyAccess.get());
            ECPoint publicPoint = this.a.getPublicPoint();
            EcdsaParameters.CurveType curveType = this.a.getParameters().getCurveType();
            BigInteger order = curveType.toParameterSpec().getOrder();
            if (bigInteger.signum() <= 0 || bigInteger.compareTo(order) >= 0) {
                p5.j("Invalid private value");
                return null;
            }
            if (EllipticCurvesUtil.multiplyByGenerator(bigInteger, curveType.toParameterSpec()).equals(publicPoint)) {
                return new EcdsaPrivateKey(this.a, this.b);
            }
            p5.j("Invalid private value");
            return null;
        }

        public Builder setPrivateValue(SecretBigInteger secretBigInteger) {
            this.b = secretBigInteger;
            return this;
        }

        public Builder setPublicKey(EcdsaPublicKey ecdsaPublicKey) {
            this.a = ecdsaPublicKey;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
