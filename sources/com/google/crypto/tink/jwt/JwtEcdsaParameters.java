package com.google.crypto.tink.jwt;

import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.spec.ECParameterSpec;
import java.util.Objects;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtEcdsaParameters extends JwtSignatureParameters {
    public final KidStrategy a;
    public final Algorithm b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Algorithm {
        public static final Algorithm ES256 = new Algorithm("ES256", EllipticCurvesUtil.NIST_P256_PARAMS);
        public static final Algorithm ES384 = new Algorithm("ES384", EllipticCurvesUtil.NIST_P384_PARAMS);
        public static final Algorithm ES512 = new Algorithm("ES512", EllipticCurvesUtil.NIST_P521_PARAMS);
        public final String a;
        public final ECParameterSpec b;

        public Algorithm(String str, ECParameterSpec eCParameterSpec) {
            this.a = str;
            this.b = eCParameterSpec;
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

    public JwtEcdsaParameters(KidStrategy kidStrategy, Algorithm algorithm) {
        this.a = kidStrategy;
        this.b = algorithm;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.jwt.JwtSignatureParameters
    public boolean allowKidAbsent() {
        KidStrategy kidStrategy = KidStrategy.CUSTOM;
        KidStrategy kidStrategy2 = this.a;
        return kidStrategy2.equals(kidStrategy) || kidStrategy2.equals(KidStrategy.IGNORED);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof JwtEcdsaParameters)) {
            return false;
        }
        JwtEcdsaParameters jwtEcdsaParameters = (JwtEcdsaParameters) obj;
        return jwtEcdsaParameters.a.equals(this.a) && jwtEcdsaParameters.b.equals(this.b);
    }

    public Algorithm getAlgorithm() {
        return this.b;
    }

    public KidStrategy getKidStrategy() {
        return this.a;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.a.equals(KidStrategy.BASE64_ENCODED_KEY_ID);
    }

    public final int hashCode() {
        return Objects.hash(JwtEcdsaParameters.class, this.a, this.b);
    }

    public final String toString() {
        return "JWT ECDSA Parameters (kidStrategy: " + this.a + ", Algorithm " + this.b + ")";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Optional a;
        public Optional b;

        private Builder() {
            this.a = Optional.empty();
            this.b = Optional.empty();
        }

        public JwtEcdsaParameters build() throws GeneralSecurityException {
            if (!this.b.isPresent()) {
                p5.j("Algorithm must be set");
                return null;
            }
            if (this.a.isPresent()) {
                return new JwtEcdsaParameters((KidStrategy) this.a.get(), (Algorithm) this.b.get());
            }
            p5.j("KidStrategy must be set");
            return null;
        }

        public Builder setAlgorithm(Algorithm algorithm) {
            this.b = Optional.of(algorithm);
            return this;
        }

        public Builder setKidStrategy(KidStrategy kidStrategy) {
            this.a = Optional.of(kidStrategy);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
