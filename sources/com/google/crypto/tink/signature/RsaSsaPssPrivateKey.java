package com.google.crypto.tink.signature;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.util.SecretBigInteger;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPssPrivateKey extends SignaturePrivateKey {
    public final RsaSsaPssPublicKey a;
    public final SecretBigInteger b;
    public final SecretBigInteger c;
    public final SecretBigInteger d;
    public final SecretBigInteger e;
    public final SecretBigInteger f;
    public final SecretBigInteger g;

    public RsaSsaPssPrivateKey(RsaSsaPssPublicKey rsaSsaPssPublicKey, SecretBigInteger secretBigInteger, SecretBigInteger secretBigInteger2, SecretBigInteger secretBigInteger3, SecretBigInteger secretBigInteger4, SecretBigInteger secretBigInteger5, SecretBigInteger secretBigInteger6) {
        this.a = rsaSsaPssPublicKey;
        this.c = secretBigInteger;
        this.d = secretBigInteger2;
        this.b = secretBigInteger3;
        this.e = secretBigInteger4;
        this.f = secretBigInteger5;
        this.g = secretBigInteger6;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof RsaSsaPssPrivateKey)) {
            return false;
        }
        RsaSsaPssPrivateKey rsaSsaPssPrivateKey = (RsaSsaPssPrivateKey) key;
        return rsaSsaPssPrivateKey.a.equalsKey(this.a) && this.c.equalsSecretBigInteger(rsaSsaPssPrivateKey.c) && this.d.equalsSecretBigInteger(rsaSsaPssPrivateKey.d) && this.b.equalsSecretBigInteger(rsaSsaPssPrivateKey.b) && this.e.equalsSecretBigInteger(rsaSsaPssPrivateKey.e) && this.f.equalsSecretBigInteger(rsaSsaPssPrivateKey.f) && this.g.equalsSecretBigInteger(rsaSsaPssPrivateKey.g);
    }

    public SecretBigInteger getCrtCoefficient() {
        return this.g;
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.Key
    public final Parameters getParameters() {
        return this.a.getParameters();
    }

    public SecretBigInteger getPrimeExponentP() {
        return this.e;
    }

    public SecretBigInteger getPrimeExponentQ() {
        return this.f;
    }

    public SecretBigInteger getPrimeP() {
        return this.c;
    }

    public SecretBigInteger getPrimeQ() {
        return this.d;
    }

    public SecretBigInteger getPrivateExponent() {
        return this.b;
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.PrivateKey
    public RsaSsaPssPublicKey getPublicKey() {
        return this.a;
    }

    @Override // com.google.crypto.tink.signature.SignaturePrivateKey, com.google.crypto.tink.Key
    public final SignatureParameters getParameters() {
        return this.a.getParameters();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public RsaSsaPssPublicKey a;
        public SecretBigInteger b;
        public SecretBigInteger c;
        public SecretBigInteger d;
        public SecretBigInteger e;
        public SecretBigInteger f;
        public SecretBigInteger g;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
            this.d = null;
            this.e = null;
            this.f = null;
            this.g = null;
        }

        public RsaSsaPssPrivateKey build() throws GeneralSecurityException {
            RsaSsaPssPublicKey rsaSsaPssPublicKey = this.a;
            if (rsaSsaPssPublicKey == null) {
                p5.j("Cannot build without a RSA SSA PKCS1 public key");
                return null;
            }
            if (this.c == null || this.d == null) {
                p5.j("Cannot build without prime factors");
                return null;
            }
            if (this.b == null) {
                p5.j("Cannot build without private exponent");
                return null;
            }
            if (this.e == null || this.f == null) {
                p5.j("Cannot build without prime exponents");
                return null;
            }
            if (this.g == null) {
                p5.j("Cannot build without CRT coefficient");
                return null;
            }
            BigInteger publicExponent = rsaSsaPssPublicKey.getParameters().getPublicExponent();
            BigInteger modulus = this.a.getModulus();
            BigInteger bigInteger = this.c.getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger2 = this.d.getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger3 = this.b.getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger4 = this.e.getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger5 = this.f.getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger6 = this.g.getBigInteger(InsecureSecretKeyAccess.get());
            if (!bigInteger.isProbablePrime(10)) {
                p5.j("p is not a prime");
                return null;
            }
            if (!bigInteger2.isProbablePrime(10)) {
                p5.j("q is not a prime");
                return null;
            }
            if (!bigInteger.multiply(bigInteger2).equals(modulus)) {
                p5.j("Prime p times prime q is not equal to the public key's modulus");
                return null;
            }
            BigInteger bigInteger7 = BigInteger.ONE;
            BigInteger bigIntegerSubtract = bigInteger.subtract(bigInteger7);
            BigInteger bigIntegerSubtract2 = bigInteger2.subtract(bigInteger7);
            if (!publicExponent.multiply(bigInteger3).mod(bigIntegerSubtract.divide(bigIntegerSubtract.gcd(bigIntegerSubtract2)).multiply(bigIntegerSubtract2)).equals(bigInteger7)) {
                p5.j("D is invalid.");
                return null;
            }
            if (!publicExponent.multiply(bigInteger4).mod(bigIntegerSubtract).equals(bigInteger7)) {
                p5.j("dP is invalid.");
                return null;
            }
            if (!publicExponent.multiply(bigInteger5).mod(bigIntegerSubtract2).equals(bigInteger7)) {
                p5.j("dQ is invalid.");
                return null;
            }
            if (bigInteger2.multiply(bigInteger6).mod(bigInteger).equals(bigInteger7)) {
                return new RsaSsaPssPrivateKey(this.a, this.c, this.d, this.b, this.e, this.f, this.g);
            }
            p5.j("qInv is invalid.");
            return null;
        }

        public Builder setCrtCoefficient(SecretBigInteger secretBigInteger) {
            this.g = secretBigInteger;
            return this;
        }

        public Builder setPrimeExponents(SecretBigInteger secretBigInteger, SecretBigInteger secretBigInteger2) {
            this.e = secretBigInteger;
            this.f = secretBigInteger2;
            return this;
        }

        public Builder setPrimes(SecretBigInteger secretBigInteger, SecretBigInteger secretBigInteger2) {
            this.c = secretBigInteger;
            this.d = secretBigInteger2;
            return this;
        }

        public Builder setPrivateExponent(SecretBigInteger secretBigInteger) {
            this.b = secretBigInteger;
            return this;
        }

        public Builder setPublicKey(RsaSsaPssPublicKey rsaSsaPssPublicKey) {
            this.a = rsaSsaPssPublicKey;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
