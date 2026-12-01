package com.google.crypto.tink.jwt;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.util.SecretBigInteger;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtRsaSsaPkcs1PrivateKey extends JwtSignaturePrivateKey {
    public final JwtRsaSsaPkcs1PublicKey a;
    public final SecretBigInteger b;
    public final SecretBigInteger c;
    public final SecretBigInteger d;
    public final SecretBigInteger e;
    public final SecretBigInteger f;
    public final SecretBigInteger g;

    public JwtRsaSsaPkcs1PrivateKey(JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey, SecretBigInteger secretBigInteger, SecretBigInteger secretBigInteger2, SecretBigInteger secretBigInteger3, SecretBigInteger secretBigInteger4, SecretBigInteger secretBigInteger5, SecretBigInteger secretBigInteger6) {
        this.a = jwtRsaSsaPkcs1PublicKey;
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
        if (!(key instanceof JwtRsaSsaPkcs1PrivateKey)) {
            return false;
        }
        JwtRsaSsaPkcs1PrivateKey jwtRsaSsaPkcs1PrivateKey = (JwtRsaSsaPkcs1PrivateKey) key;
        return jwtRsaSsaPkcs1PrivateKey.a.equalsKey(this.a) && this.c.equalsSecretBigInteger(jwtRsaSsaPkcs1PrivateKey.c) && this.d.equalsSecretBigInteger(jwtRsaSsaPkcs1PrivateKey.d) && this.b.equalsSecretBigInteger(jwtRsaSsaPkcs1PrivateKey.b) && this.e.equalsSecretBigInteger(jwtRsaSsaPkcs1PrivateKey.e) && this.f.equalsSecretBigInteger(jwtRsaSsaPkcs1PrivateKey.f) && this.g.equalsSecretBigInteger(jwtRsaSsaPkcs1PrivateKey.g);
    }

    public SecretBigInteger getCrtCoefficient() {
        return this.g;
    }

    @Override // com.google.crypto.tink.jwt.JwtSignaturePrivateKey, com.google.crypto.tink.Key
    public JwtRsaSsaPkcs1Parameters getParameters() {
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

    @Override // com.google.crypto.tink.jwt.JwtSignaturePrivateKey, com.google.crypto.tink.PrivateKey
    public JwtRsaSsaPkcs1PublicKey getPublicKey() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public Optional a;
        public Optional b;
        public Optional c;
        public Optional d;
        public Optional e;
        public Optional f;
        public Optional g;

        private Builder() {
            this.a = Optional.empty();
            this.b = Optional.empty();
            this.c = Optional.empty();
            this.d = Optional.empty();
            this.e = Optional.empty();
            this.f = Optional.empty();
            this.g = Optional.empty();
        }

        public JwtRsaSsaPkcs1PrivateKey build() throws GeneralSecurityException {
            if (!this.a.isPresent()) {
                p5.j("Cannot build without a RSA SSA PKCS1 public key");
                return null;
            }
            if (!this.c.isPresent() || !this.d.isPresent()) {
                p5.j("Cannot build without prime factors");
                return null;
            }
            if (!this.b.isPresent()) {
                p5.j("Cannot build without private exponent");
                return null;
            }
            if (!this.e.isPresent() || !this.f.isPresent()) {
                p5.j("Cannot build without prime exponents");
                return null;
            }
            if (!this.g.isPresent()) {
                p5.j("Cannot build without CRT coefficient");
                return null;
            }
            BigInteger publicExponent = ((JwtRsaSsaPkcs1PublicKey) this.a.get()).getParameters().getPublicExponent();
            BigInteger modulus = ((JwtRsaSsaPkcs1PublicKey) this.a.get()).getModulus();
            BigInteger bigInteger = ((SecretBigInteger) this.c.get()).getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger2 = ((SecretBigInteger) this.d.get()).getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger3 = ((SecretBigInteger) this.b.get()).getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger4 = ((SecretBigInteger) this.e.get()).getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger5 = ((SecretBigInteger) this.f.get()).getBigInteger(InsecureSecretKeyAccess.get());
            BigInteger bigInteger6 = ((SecretBigInteger) this.g.get()).getBigInteger(InsecureSecretKeyAccess.get());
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
                return new JwtRsaSsaPkcs1PrivateKey((JwtRsaSsaPkcs1PublicKey) this.a.get(), (SecretBigInteger) this.c.get(), (SecretBigInteger) this.d.get(), (SecretBigInteger) this.b.get(), (SecretBigInteger) this.e.get(), (SecretBigInteger) this.f.get(), (SecretBigInteger) this.g.get());
            }
            p5.j("qInv is invalid.");
            return null;
        }

        public Builder setCrtCoefficient(SecretBigInteger secretBigInteger) {
            this.g = Optional.of(secretBigInteger);
            return this;
        }

        public Builder setPrimeExponents(SecretBigInteger secretBigInteger, SecretBigInteger secretBigInteger2) {
            this.e = Optional.of(secretBigInteger);
            this.f = Optional.of(secretBigInteger2);
            return this;
        }

        public Builder setPrimes(SecretBigInteger secretBigInteger, SecretBigInteger secretBigInteger2) {
            this.c = Optional.of(secretBigInteger);
            this.d = Optional.of(secretBigInteger2);
            return this;
        }

        public Builder setPrivateExponent(SecretBigInteger secretBigInteger) {
            this.b = Optional.of(secretBigInteger);
            return this;
        }

        public Builder setPublicKey(JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey) {
            this.a = Optional.of(jwtRsaSsaPkcs1PublicKey);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
