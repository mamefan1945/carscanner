package com.google.crypto.tink.streamingaead;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AesCtrHmacStreamingParameters extends StreamingAeadParameters {
    public final Integer a;
    public final Integer b;
    public final HashType c;
    public final HashType d;
    public final Integer e;
    public final Integer f;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a = null;
        public Integer b = null;
        public HashType c = null;
        public HashType d = null;
        public Integer e = null;
        public Integer f = null;

        public AesCtrHmacStreamingParameters build() throws GeneralSecurityException {
            if (this.a == null) {
                p5.j("keySizeBytes needs to be set");
                return null;
            }
            Integer num = this.b;
            if (num == null) {
                p5.j("derivedKeySizeBytes needs to be set");
                return null;
            }
            if (this.c == null) {
                p5.j("hkdfHashType needs to be set");
                return null;
            }
            if (this.d == null) {
                p5.j("hmacHashType needs to be set");
                return null;
            }
            if (this.e == null) {
                p5.j("hmacTagSizeBytes needs to be set");
                return null;
            }
            if (this.f == null) {
                p5.j("ciphertextSegmentSizeBytes needs to be set");
                return null;
            }
            if (num.intValue() != 16 && this.b.intValue() != 32) {
                throw new GeneralSecurityException("derivedKeySizeBytes needs to be 16 or 32, not " + this.b);
            }
            if (this.a.intValue() < this.b.intValue()) {
                throw new GeneralSecurityException("keySizeBytes needs to be at least derivedKeySizeBytes, i.e., " + this.b);
            }
            if (this.f.intValue() <= this.e.intValue() + this.b.intValue() + 8) {
                throw new GeneralSecurityException("ciphertextSegmentSizeBytes needs to be at least derivedKeySizeBytes + hmacTagSizeBytes + 9, i.e., " + (this.e.intValue() + this.b.intValue() + 9));
            }
            HashType hashType = this.d;
            int i = hashType != HashType.SHA256 ? hashType == HashType.SHA1 ? 20 : 0 : 32;
            if (hashType == HashType.SHA512) {
                i = 64;
            }
            if (this.e.intValue() >= 10 && this.e.intValue() <= i) {
                return new AesCtrHmacStreamingParameters(this.a, this.b, this.c, this.d, this.e, this.f);
            }
            StringBuilder sbT = b2.t(i, "hmacTagSize must be in range [10, ", "], but is ");
            sbT.append(this.e);
            throw new GeneralSecurityException(sbT.toString());
        }

        public Builder setCiphertextSegmentSizeBytes(int i) {
            this.f = Integer.valueOf(i);
            return this;
        }

        public Builder setDerivedKeySizeBytes(int i) {
            this.b = Integer.valueOf(i);
            return this;
        }

        public Builder setHkdfHashType(HashType hashType) {
            this.c = hashType;
            return this;
        }

        public Builder setHmacHashType(HashType hashType) {
            this.d = hashType;
            return this;
        }

        public Builder setHmacTagSizeBytes(Integer num) {
            this.e = num;
            return this;
        }

        public Builder setKeySizeBytes(int i) {
            this.a = Integer.valueOf(i);
            return this;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class HashType {
        public static final HashType SHA1 = new HashType("SHA1");
        public static final HashType SHA256 = new HashType("SHA256");
        public static final HashType SHA512 = new HashType("SHA512");
        public final String a;

        public HashType(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public AesCtrHmacStreamingParameters(Integer num, Integer num2, HashType hashType, HashType hashType2, Integer num3, Integer num4) {
        this.a = num;
        this.b = num2;
        this.c = hashType;
        this.d = hashType2;
        this.e = num3;
        this.f = num4;
    }

    public static Builder builder() {
        return new Builder();
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof AesCtrHmacStreamingParameters)) {
            return false;
        }
        AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters = (AesCtrHmacStreamingParameters) obj;
        return aesCtrHmacStreamingParameters.getKeySizeBytes() == getKeySizeBytes() && aesCtrHmacStreamingParameters.getDerivedKeySizeBytes() == getDerivedKeySizeBytes() && aesCtrHmacStreamingParameters.getHkdfHashType() == getHkdfHashType() && aesCtrHmacStreamingParameters.getHmacHashType() == getHmacHashType() && aesCtrHmacStreamingParameters.getHmacTagSizeBytes() == getHmacTagSizeBytes() && aesCtrHmacStreamingParameters.getCiphertextSegmentSizeBytes() == getCiphertextSegmentSizeBytes();
    }

    public int getCiphertextSegmentSizeBytes() {
        return this.f.intValue();
    }

    public int getDerivedKeySizeBytes() {
        return this.b.intValue();
    }

    public HashType getHkdfHashType() {
        return this.c;
    }

    public HashType getHmacHashType() {
        return this.d;
    }

    public int getHmacTagSizeBytes() {
        return this.e.intValue();
    }

    public int getKeySizeBytes() {
        return this.a.intValue();
    }

    public final int hashCode() {
        return Objects.hash(AesCtrHmacStreamingParameters.class, this.a, this.b, this.c, this.d, this.e, this.f);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("AesCtrHmacStreaming Parameters (IKM size: ");
        sb.append(this.a);
        sb.append(", ");
        sb.append(this.b);
        sb.append("-byte AES key, ");
        HashType hashType = this.c;
        sb.append(hashType);
        sb.append(" for HKDF, ");
        sb.append(hashType);
        sb.append(" for HMAC, ");
        sb.append(this.e);
        sb.append("-byte tags, ");
        sb.append(this.f);
        sb.append("-byte ciphertexts)");
        return sb.toString();
    }
}
