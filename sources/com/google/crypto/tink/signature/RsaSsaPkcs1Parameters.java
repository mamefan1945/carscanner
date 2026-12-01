package com.google.crypto.tink.signature;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.math.BigInteger;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPkcs1Parameters extends SignatureParameters {
    public static final BigInteger F4 = BigInteger.valueOf(65537);
    public final int a;
    public final BigInteger b;
    public final Variant c;
    public final HashType d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class HashType {
        public static final HashType SHA256 = new HashType("SHA256");
        public static final HashType SHA384 = new HashType("SHA384");
        public static final HashType SHA512 = new HashType("SHA512");
        public final String a;

        public HashType(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Variant {
        public final String a;
        public static final Variant TINK = new Variant("TINK");
        public static final Variant CRUNCHY = new Variant("CRUNCHY");
        public static final Variant LEGACY = new Variant("LEGACY");
        public static final Variant NO_PREFIX = new Variant("NO_PREFIX");

        public Variant(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public RsaSsaPkcs1Parameters(int i, BigInteger bigInteger, Variant variant, HashType hashType) {
        this.a = i;
        this.b = bigInteger;
        this.c = variant;
        this.d = hashType;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof RsaSsaPkcs1Parameters)) {
            return false;
        }
        RsaSsaPkcs1Parameters rsaSsaPkcs1Parameters = (RsaSsaPkcs1Parameters) obj;
        return rsaSsaPkcs1Parameters.getModulusSizeBits() == getModulusSizeBits() && Objects.equals(rsaSsaPkcs1Parameters.getPublicExponent(), getPublicExponent()) && rsaSsaPkcs1Parameters.getVariant() == getVariant() && rsaSsaPkcs1Parameters.getHashType() == getHashType();
    }

    public HashType getHashType() {
        return this.d;
    }

    public int getModulusSizeBits() {
        return this.a;
    }

    public BigInteger getPublicExponent() {
        return this.b;
    }

    public Variant getVariant() {
        return this.c;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.c != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(RsaSsaPkcs1Parameters.class, Integer.valueOf(this.a), this.b, this.c, this.d);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("RSA SSA PKCS1 Parameters (variant: ");
        sb.append(this.c);
        sb.append(", hashType: ");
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
        public Integer a;
        public BigInteger b;
        public HashType c;
        public Variant d;

        static {
            BigInteger bigIntegerValueOf = BigInteger.valueOf(2L);
            e = bigIntegerValueOf;
            f = bigIntegerValueOf.pow(256);
        }

        private Builder() {
            this.a = null;
            this.b = RsaSsaPkcs1Parameters.F4;
            this.c = null;
            this.d = Variant.NO_PREFIX;
        }

        public RsaSsaPkcs1Parameters build() {
            Integer num = this.a;
            if (num == null) {
                p5.j("key size is not set");
                return null;
            }
            if (this.b == null) {
                p5.j("publicExponent is not set");
                return null;
            }
            if (this.c == null) {
                p5.j("hash type is not set");
                return null;
            }
            if (this.d == null) {
                p5.j("variant is not set");
                return null;
            }
            if (num.intValue() < 2048) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size in bytes %d; must be at least 2048 bits", this.a));
            }
            BigInteger bigInteger = this.b;
            int iCompareTo = bigInteger.compareTo(RsaSsaPkcs1Parameters.F4);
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
            return new RsaSsaPkcs1Parameters(this.a.intValue(), this.b, this.d, this.c);
        }

        public Builder setHashType(HashType hashType) {
            this.c = hashType;
            return this;
        }

        public Builder setModulusSizeBits(int i) {
            this.a = Integer.valueOf(i);
            return this;
        }

        public Builder setPublicExponent(BigInteger bigInteger) {
            this.b = bigInteger;
            return this;
        }

        public Builder setVariant(Variant variant) {
            this.d = variant;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
