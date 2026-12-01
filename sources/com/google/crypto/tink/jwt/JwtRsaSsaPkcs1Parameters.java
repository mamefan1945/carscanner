package com.google.crypto.tink.jwt;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtRsaSsaPkcs1Parameters extends JwtSignatureParameters {
    public static final BigInteger F4 = BigInteger.valueOf(65537);
    public final int a;
    public final BigInteger b;
    public final KidStrategy c;
    public final Algorithm d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Algorithm {
        public static final Algorithm RS256 = new Algorithm("RS256");
        public static final Algorithm RS384 = new Algorithm("RS384");
        public static final Algorithm RS512 = new Algorithm("RS512");
        public final String a;

        public Algorithm(String str) {
            this.a = str;
        }

        public String getStandardName() {
            return this.a;
        }

        public final String toString() {
            return this.a;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class KidStrategy {
        public final String a;
        public static final KidStrategy BASE64_ENCODED_KEY_ID = new KidStrategy("BASE64_ENCODED_KEY_ID");
        public static final KidStrategy IGNORED = new KidStrategy("IGNORED");
        public static final KidStrategy CUSTOM = new KidStrategy("CUSTOM");

        public KidStrategy(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public JwtRsaSsaPkcs1Parameters(int i, BigInteger bigInteger, KidStrategy kidStrategy, Algorithm algorithm) {
        this.a = i;
        this.b = bigInteger;
        this.c = kidStrategy;
        this.d = algorithm;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.jwt.JwtSignatureParameters
    public boolean allowKidAbsent() {
        KidStrategy kidStrategy = KidStrategy.CUSTOM;
        KidStrategy kidStrategy2 = this.c;
        return kidStrategy2.equals(kidStrategy) || kidStrategy2.equals(KidStrategy.IGNORED);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof JwtRsaSsaPkcs1Parameters)) {
            return false;
        }
        JwtRsaSsaPkcs1Parameters jwtRsaSsaPkcs1Parameters = (JwtRsaSsaPkcs1Parameters) obj;
        return jwtRsaSsaPkcs1Parameters.getModulusSizeBits() == getModulusSizeBits() && Objects.equals(jwtRsaSsaPkcs1Parameters.getPublicExponent(), getPublicExponent()) && jwtRsaSsaPkcs1Parameters.c.equals(this.c) && jwtRsaSsaPkcs1Parameters.d.equals(this.d);
    }

    public Algorithm getAlgorithm() {
        return this.d;
    }

    public KidStrategy getKidStrategy() {
        return this.c;
    }

    public int getModulusSizeBits() {
        return this.a;
    }

    public BigInteger getPublicExponent() {
        return this.b;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.c.equals(KidStrategy.BASE64_ENCODED_KEY_ID);
    }

    public final int hashCode() {
        return Objects.hash(JwtRsaSsaPkcs1Parameters.class, Integer.valueOf(this.a), this.b, this.c, this.d);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("JWT RSA SSA PKCS1 Parameters (kidStrategy: ");
        sb.append(this.c);
        sb.append(", algorithm ");
        sb.append(this.d);
        sb.append(", publicExponent: ");
        sb.append(this.b);
        sb.append(", and ");
        return b2.r(sb, "-bit modulus)", this.a);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public static final BigInteger e;
        public static final BigInteger f;
        public Optional a;
        public Optional b;
        public Optional c;
        public Optional d;

        static {
            BigInteger bigIntegerValueOf = BigInteger.valueOf(2L);
            e = bigIntegerValueOf;
            f = bigIntegerValueOf.pow(256);
        }

        private Builder() {
            this.a = Optional.empty();
            this.b = Optional.of(JwtRsaSsaPkcs1Parameters.F4);
            this.c = Optional.empty();
            this.d = Optional.empty();
        }

        public JwtRsaSsaPkcs1Parameters build() throws GeneralSecurityException {
            if (!this.a.isPresent()) {
                p5.j("key size is not set");
                return null;
            }
            if (!this.b.isPresent()) {
                p5.j("publicExponent is not set");
                return null;
            }
            if (!this.d.isPresent()) {
                p5.j("Algorithm must be set");
                return null;
            }
            if (!this.c.isPresent()) {
                p5.j("KidStrategy must be set");
                return null;
            }
            if (((Integer) this.a.get()).intValue() < 2048) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid modulus size in bits %d; must be at least 2048 bits", this.a.get()));
            }
            BigInteger bigInteger = (BigInteger) this.b.get();
            int iCompareTo = bigInteger.compareTo(JwtRsaSsaPkcs1Parameters.F4);
            if (iCompareTo != 0) {
                if (iCompareTo < 0) {
                    throw new InvalidAlgorithmParameterException("Public exponent must be at least 65537.");
                }
                if (bigInteger.mod(e).equals(BigInteger.ZERO)) {
                    throw new InvalidAlgorithmParameterException("Invalid public exponent");
                }
                if (bigInteger.compareTo(f) > 0) {
                    throw new InvalidAlgorithmParameterException("Public exponent cannot be larger than 2^256.");
                }
            }
            return new JwtRsaSsaPkcs1Parameters(((Integer) this.a.get()).intValue(), (BigInteger) this.b.get(), (KidStrategy) this.c.get(), (Algorithm) this.d.get());
        }

        public Builder setAlgorithm(Algorithm algorithm) {
            this.d = Optional.of(algorithm);
            return this;
        }

        public Builder setKidStrategy(KidStrategy kidStrategy) {
            this.c = Optional.of(kidStrategy);
            return this;
        }

        public Builder setModulusSizeBits(int i) {
            this.a = Optional.of(Integer.valueOf(i));
            return this;
        }

        public Builder setPublicExponent(BigInteger bigInteger) {
            this.b = Optional.of(bigInteger);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
