package com.google.crypto.tink.aead;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCtrHmacAeadParameters extends AeadParameters {
    public final int a;
    public final int b;
    public final int c;
    public final int d;
    public final Variant e;
    public final HashType f;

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
        public static final Variant NO_PREFIX = new Variant("NO_PREFIX");

        public Variant(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public AesCtrHmacAeadParameters(int i, int i2, int i3, int i4, Variant variant, HashType hashType) {
        this.a = i;
        this.b = i2;
        this.c = i3;
        this.d = i4;
        this.e = variant;
        this.f = hashType;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof AesCtrHmacAeadParameters)) {
            return false;
        }
        AesCtrHmacAeadParameters aesCtrHmacAeadParameters = (AesCtrHmacAeadParameters) obj;
        return aesCtrHmacAeadParameters.getAesKeySizeBytes() == getAesKeySizeBytes() && aesCtrHmacAeadParameters.getHmacKeySizeBytes() == getHmacKeySizeBytes() && aesCtrHmacAeadParameters.getIvSizeBytes() == getIvSizeBytes() && aesCtrHmacAeadParameters.getTagSizeBytes() == getTagSizeBytes() && aesCtrHmacAeadParameters.getVariant() == getVariant() && aesCtrHmacAeadParameters.getHashType() == getHashType();
    }

    public int getAesKeySizeBytes() {
        return this.a;
    }

    public int getCiphertextOverheadSizeBytes() {
        Variant variant = Variant.NO_PREFIX;
        Variant variant2 = this.e;
        if (variant2 == variant) {
            return getIvSizeBytes() + getTagSizeBytes();
        }
        if (variant2 == Variant.TINK || variant2 == Variant.CRUNCHY) {
            return getIvSizeBytes() + getTagSizeBytes() + 5;
        }
        my1.k("Unknown variant");
        return 0;
    }

    public HashType getHashType() {
        return this.f;
    }

    public int getHmacKeySizeBytes() {
        return this.b;
    }

    public int getIvSizeBytes() {
        return this.c;
    }

    public int getTagSizeBytes() {
        return this.d;
    }

    public Variant getVariant() {
        return this.e;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.e != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(AesCtrHmacAeadParameters.class, Integer.valueOf(this.a), Integer.valueOf(this.b), Integer.valueOf(this.c), Integer.valueOf(this.d), this.e, this.f);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("AesCtrHmacAead Parameters (variant: ");
        sb.append(this.e);
        sb.append(", hashType: ");
        sb.append(this.f);
        sb.append(", ");
        sb.append(this.c);
        sb.append("-byte IV, and ");
        sb.append(this.d);
        sb.append("-byte tags, and ");
        sb.append(this.a);
        sb.append("-byte AES key, and ");
        return b2.r(sb, "-byte HMAC key)", this.b);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a;
        public Integer b;
        public Integer c;
        public Integer d;
        public HashType e;
        public Variant f;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
            this.d = null;
            this.e = null;
            this.f = Variant.NO_PREFIX;
        }

        public AesCtrHmacAeadParameters build() throws GeneralSecurityException {
            if (this.a == null) {
                p5.j("AES key size is not set");
                return null;
            }
            if (this.b == null) {
                p5.j("HMAC key size is not set");
                return null;
            }
            if (this.c == null) {
                p5.j("iv size is not set");
                return null;
            }
            Integer num = this.d;
            if (num == null) {
                p5.j("tag size is not set");
                return null;
            }
            if (this.e == null) {
                p5.j("hash type is not set");
                return null;
            }
            if (this.f == null) {
                p5.j("variant is not set");
                return null;
            }
            int iIntValue = num.intValue();
            HashType hashType = this.e;
            if (hashType == HashType.SHA1) {
                if (iIntValue > 20) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 20 bytes for SHA1", num));
                }
            } else if (hashType == HashType.SHA224) {
                if (iIntValue > 28) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 28 bytes for SHA224", num));
                }
            } else if (hashType == HashType.SHA256) {
                if (iIntValue > 32) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 32 bytes for SHA256", num));
                }
            } else if (hashType == HashType.SHA384) {
                if (iIntValue > 48) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 48 bytes for SHA384", num));
                }
            } else {
                if (hashType != HashType.SHA512) {
                    p5.j("unknown hash type; must be SHA1, SHA224, SHA256, SHA384 or SHA512");
                    return null;
                }
                if (iIntValue > 64) {
                    throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; can be at most 64 bytes for SHA512", num));
                }
            }
            return new AesCtrHmacAeadParameters(this.a.intValue(), this.b.intValue(), this.c.intValue(), this.d.intValue(), this.f, this.e);
        }

        public Builder setAesKeySizeBytes(int i) throws InvalidAlgorithmParameterException {
            if (i != 16 && i != 24 && i != 32) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size %d; only 16-byte, 24-byte and 32-byte AES keys are supported", Integer.valueOf(i)));
            }
            this.a = Integer.valueOf(i);
            return this;
        }

        public Builder setHashType(HashType hashType) {
            this.e = hashType;
            return this;
        }

        public Builder setHmacKeySizeBytes(int i) throws InvalidAlgorithmParameterException {
            if (i < 16) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size in bytes %d; HMAC key must be at least 16 bytes", Integer.valueOf(i)));
            }
            this.b = Integer.valueOf(i);
            return this;
        }

        public Builder setIvSizeBytes(int i) {
            if (i < 12 || i > 16) {
                throw new GeneralSecurityException(String.format("Invalid IV size in bytes %d; IV size must be between 12 and 16 bytes", Integer.valueOf(i)));
            }
            this.c = Integer.valueOf(i);
            return this;
        }

        public Builder setTagSizeBytes(int i) throws GeneralSecurityException {
            if (i < 10) {
                throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d; must be at least 10 bytes", Integer.valueOf(i)));
            }
            this.d = Integer.valueOf(i);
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
