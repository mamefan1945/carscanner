package com.google.crypto.tink.mac;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HmacParameters extends MacParameters {
    public final int a;
    public final int b;
    public final Variant c;
    public final HashType d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class HashType {
        public static final HashType SHA1 = new HashType("SHA1");
        public static final HashType SHA224 = new HashType("SHA224");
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

    public HmacParameters(int i, int i2, Variant variant, HashType hashType) {
        this.a = i;
        this.b = i2;
        this.c = variant;
        this.d = hashType;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof HmacParameters)) {
            return false;
        }
        HmacParameters hmacParameters = (HmacParameters) obj;
        return hmacParameters.getKeySizeBytes() == getKeySizeBytes() && hmacParameters.getTotalTagSizeBytes() == getTotalTagSizeBytes() && hmacParameters.getVariant() == getVariant() && hmacParameters.getHashType() == getHashType();
    }

    public int getCryptographicTagSizeBytes() {
        return this.b;
    }

    public HashType getHashType() {
        return this.d;
    }

    public int getKeySizeBytes() {
        return this.a;
    }

    public int getTotalTagSizeBytes() {
        Variant variant = Variant.NO_PREFIX;
        Variant variant2 = this.c;
        if (variant2 == variant) {
            return getCryptographicTagSizeBytes();
        }
        if (variant2 == Variant.TINK) {
            return getCryptographicTagSizeBytes() + 5;
        }
        if (variant2 == Variant.CRUNCHY) {
            return getCryptographicTagSizeBytes() + 5;
        }
        if (variant2 == Variant.LEGACY) {
            return getCryptographicTagSizeBytes() + 5;
        }
        my1.k("Unknown variant");
        return 0;
    }

    public Variant getVariant() {
        return this.c;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.c != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(HmacParameters.class, Integer.valueOf(this.a), Integer.valueOf(this.b), this.c, this.d);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("HMAC Parameters (variant: ");
        sb.append(this.c);
        sb.append(", hashType: ");
        sb.append(this.d);
        sb.append(", ");
        sb.append(this.b);
        sb.append("-byte tags, and ");
        return b2.r(sb, "-byte key)", this.a);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a;
        public Integer b;
        public HashType c;
        public Variant d;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
            this.d = Variant.NO_PREFIX;
        }

        public HmacParameters build() {
            Integer num = this.a;
            if (num == null) {
                p5.j("key size is not set");
                return null;
            }
            if (this.b == null) {
                p5.j("tag size is not set");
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
            if (num.intValue() < 16) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size in bytes %d; must be at least 16 bytes", this.a));
            }
            Integer num2 = this.b;
            int iIntValue = num2.intValue();
            HashType hashType = this.c;
            if (iIntValue < 10) {
                throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; must be at least 10 bytes", num2));
            }
            if (hashType == HashType.SHA1) {
                if (iIntValue > 20) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 20 bytes for SHA1", num2));
                }
            } else if (hashType == HashType.SHA224) {
                if (iIntValue > 28) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 28 bytes for SHA224", num2));
                }
            } else if (hashType == HashType.SHA256) {
                if (iIntValue > 32) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 32 bytes for SHA256", num2));
                }
            } else if (hashType == HashType.SHA384) {
                if (iIntValue > 48) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 48 bytes for SHA384", num2));
                }
            } else {
                if (hashType != HashType.SHA512) {
                    p5.j("unknown hash type; must be SHA256, SHA384 or SHA512");
                    return null;
                }
                if (iIntValue > 64) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 64 bytes for SHA512", num2));
                }
            }
            return new HmacParameters(this.a.intValue(), this.b.intValue(), this.d, this.c);
        }

        public Builder setHashType(HashType hashType) {
            this.c = hashType;
            return this;
        }

        public Builder setKeySizeBytes(int i) {
            this.a = Integer.valueOf(i);
            return this;
        }

        public Builder setTagSizeBytes(int i) {
            this.b = Integer.valueOf(i);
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
