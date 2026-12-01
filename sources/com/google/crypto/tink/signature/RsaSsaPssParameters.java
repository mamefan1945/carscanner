package com.google.crypto.tink.signature;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPssParameters extends SignatureParameters {
    public static final BigInteger F4 = BigInteger.valueOf(65537);
    public final int a;
    public final BigInteger b;
    public final Variant c;
    public final HashType d;
    public final HashType e;
    public final int f;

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

    public RsaSsaPssParameters(int i, BigInteger bigInteger, Variant variant, HashType hashType, HashType hashType2, int i2) {
        this.a = i;
        this.b = bigInteger;
        this.c = variant;
        this.d = hashType;
        this.e = hashType2;
        this.f = i2;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof RsaSsaPssParameters)) {
            return false;
        }
        RsaSsaPssParameters rsaSsaPssParameters = (RsaSsaPssParameters) obj;
        return rsaSsaPssParameters.getModulusSizeBits() == getModulusSizeBits() && Objects.equals(rsaSsaPssParameters.getPublicExponent(), getPublicExponent()) && rsaSsaPssParameters.getVariant() == getVariant() && rsaSsaPssParameters.getSigHashType() == getSigHashType() && rsaSsaPssParameters.getMgf1HashType() == getMgf1HashType() && rsaSsaPssParameters.getSaltLengthBytes() == getSaltLengthBytes();
    }

    public HashType getMgf1HashType() {
        return this.e;
    }

    public int getModulusSizeBits() {
        return this.a;
    }

    public BigInteger getPublicExponent() {
        return this.b;
    }

    public int getSaltLengthBytes() {
        return this.f;
    }

    public HashType getSigHashType() {
        return this.d;
    }

    public Variant getVariant() {
        return this.c;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.c != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(RsaSsaPssParameters.class, Integer.valueOf(this.a), this.b, this.c, this.d, this.e, Integer.valueOf(this.f));
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("RSA SSA PSS Parameters (variant: ");
        sb.append(this.c);
        sb.append(", signature hashType: ");
        sb.append(this.d);
        sb.append(", mgf1 hashType: ");
        sb.append(this.e);
        sb.append(", saltLengthBytes: ");
        sb.append(this.f);
        sb.append(", publicExponent: ");
        sb.append(this.b);
        sb.append(", and ");
        return b2.r(sb, "-bit modulus)", this.a);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public static final BigInteger g;
        public static final BigInteger h;
        public Integer a;
        public BigInteger b;
        public HashType c;
        public HashType d;
        public Integer e;
        public Variant f;

        static {
            BigInteger bigIntegerValueOf = BigInteger.valueOf(2L);
            g = bigIntegerValueOf;
            h = bigIntegerValueOf.pow(256);
        }

        private Builder() {
            this.a = null;
            this.b = RsaSsaPssParameters.F4;
            this.c = null;
            this.d = null;
            this.e = null;
            this.f = Variant.NO_PREFIX;
        }

        public RsaSsaPssParameters build() {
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
                p5.j("signature hash type is not set");
                return null;
            }
            if (this.d == null) {
                p5.j("mgf1 hash type is not set");
                return null;
            }
            if (this.f == null) {
                p5.j("variant is not set");
                return null;
            }
            if (this.e == null) {
                p5.j("salt length is not set");
                return null;
            }
            if (num.intValue() < 2048) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size in bytes %d; must be at least %d bits", this.a, 2048));
            }
            if (this.c != this.d) {
                p5.j("MGF1 hash is different from signature hash");
                return null;
            }
            BigInteger bigInteger = this.b;
            int iCompareTo = bigInteger.compareTo(RsaSsaPssParameters.F4);
            if (iCompareTo != 0) {
                if (iCompareTo < 0) {
                    throw new InvalidAlgorithmParameterException("Public exponent must be at least 65537.");
                }
                if (bigInteger.mod(g).equals(BigInteger.ZERO)) {
                    throw new InvalidAlgorithmParameterException("Invalid public exponent");
                }
                if (bigInteger.compareTo(h) > 0) {
                    throw new InvalidAlgorithmParameterException("Public exponent cannot be larger than 2^256.");
                }
            }
            return new RsaSsaPssParameters(this.a.intValue(), this.b, this.f, this.c, this.d, this.e.intValue());
        }

        public Builder setMgf1HashType(HashType hashType) {
            this.d = hashType;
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

        public Builder setSaltLengthBytes(int i) throws GeneralSecurityException {
            if (i < 0) {
                throw new GeneralSecurityException(String.format("Invalid salt length in bytes %d; salt length must be positive", Integer.valueOf(i)));
            }
            this.e = Integer.valueOf(i);
            return this;
        }

        public Builder setSigHashType(HashType hashType) {
            this.c = hashType;
            return this;
        }

        public Builder setVariant(Variant variant) {
            this.f = variant;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
