package com.google.crypto.tink.jwt;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class JwtHmacParameters extends JwtMacParameters {
    public final int a;
    public final KidStrategy b;
    public final Algorithm c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Algorithm {
        public static final Algorithm HS256 = new Algorithm("HS256");
        public static final Algorithm HS384 = new Algorithm("HS384");
        public static final Algorithm HS512 = new Algorithm("HS512");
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

    public JwtHmacParameters(int i, KidStrategy kidStrategy, Algorithm algorithm) {
        this.a = i;
        this.b = kidStrategy;
        this.c = algorithm;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.jwt.JwtMacParameters
    public boolean allowKidAbsent() {
        KidStrategy kidStrategy = KidStrategy.CUSTOM;
        KidStrategy kidStrategy2 = this.b;
        return kidStrategy2.equals(kidStrategy) || kidStrategy2.equals(KidStrategy.IGNORED);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof JwtHmacParameters)) {
            return false;
        }
        JwtHmacParameters jwtHmacParameters = (JwtHmacParameters) obj;
        return jwtHmacParameters.a == this.a && jwtHmacParameters.b.equals(this.b) && jwtHmacParameters.c.equals(this.c);
    }

    public Algorithm getAlgorithm() {
        return this.c;
    }

    public int getKeySizeBytes() {
        return this.a;
    }

    public KidStrategy getKidStrategy() {
        return this.b;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.b.equals(KidStrategy.BASE64_ENCODED_KEY_ID);
    }

    public final int hashCode() {
        return Objects.hash(JwtHmacParameters.class, Integer.valueOf(this.a), this.b, this.c);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("JWT HMAC Parameters (kidStrategy: ");
        sb.append(this.b);
        sb.append(", Algorithm ");
        sb.append(this.c);
        sb.append(", and ");
        return b2.r(sb, "-byte key)", this.a);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Optional a;
        public Optional b;
        public Optional c;

        private Builder() {
            this.a = Optional.empty();
            this.b = Optional.empty();
            this.c = Optional.empty();
        }

        public JwtHmacParameters build() throws GeneralSecurityException {
            if (!this.a.isPresent()) {
                p5.j("Key Size must be set");
                return null;
            }
            if (!this.c.isPresent()) {
                p5.j("Algorithm must be set");
                return null;
            }
            if (!this.b.isPresent()) {
                p5.j("KidStrategy must be set");
                return null;
            }
            if (((Integer) this.a.get()).intValue() >= 16) {
                return new JwtHmacParameters(((Integer) this.a.get()).intValue(), (KidStrategy) this.b.get(), (Algorithm) this.c.get());
            }
            p5.j("Key size must be at least 16 bytes");
            return null;
        }

        public Builder setAlgorithm(Algorithm algorithm) {
            this.c = Optional.of(algorithm);
            return this;
        }

        public Builder setKeySizeBytes(int i) {
            this.a = Optional.of(Integer.valueOf(i));
            return this;
        }

        public Builder setKidStrategy(KidStrategy kidStrategy) {
            this.b = Optional.of(kidStrategy);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
