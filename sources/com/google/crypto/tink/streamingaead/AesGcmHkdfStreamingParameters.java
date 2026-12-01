package com.google.crypto.tink.streamingaead;

import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AesGcmHkdfStreamingParameters extends StreamingAeadParameters {
    public final Integer a;
    public final Integer b;
    public final HashType c;
    public final Integer d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a = null;
        public Integer b = null;
        public HashType c = null;
        public Integer d = null;

        public AesGcmHkdfStreamingParameters build() throws GeneralSecurityException {
            if (this.a == null) {
                p5.j("keySizeBytes needs to be set");
                return null;
            }
            Integer num = this.b;
            if (num == null) {
                p5.j("derivedAesGcmKeySizeBytes needs to be set");
                return null;
            }
            if (this.c == null) {
                p5.j("hkdfHashType needs to be set");
                return null;
            }
            if (this.d == null) {
                p5.j("ciphertextSegmentSizeBytes needs to be set");
                return null;
            }
            if (num.intValue() != 16 && this.b.intValue() != 32) {
                throw new GeneralSecurityException("derivedAesGcmKeySizeBytes needs to be 16 or 32, not " + this.b);
            }
            if (this.a.intValue() < this.b.intValue()) {
                throw new GeneralSecurityException("keySizeBytes needs to be at least derivedAesGcmKeySizeBytes, i.e., " + this.b);
            }
            if (this.d.intValue() > this.b.intValue() + 24) {
                return new AesGcmHkdfStreamingParameters(this.a, this.b, this.c, this.d);
            }
            throw new GeneralSecurityException("ciphertextSegmentSizeBytes needs to be at least derivedAesGcmKeySizeBytes + 25, i.e., " + (this.b.intValue() + 25));
        }

        public Builder setCiphertextSegmentSizeBytes(int i) {
            this.d = Integer.valueOf(i);
            return this;
        }

        public Builder setDerivedAesGcmKeySizeBytes(int i) {
            this.b = Integer.valueOf(i);
            return this;
        }

        public Builder setHkdfHashType(HashType hashType) {
            this.c = hashType;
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

    public AesGcmHkdfStreamingParameters(Integer num, Integer num2, HashType hashType, Integer num3) {
        this.a = num;
        this.b = num2;
        this.c = hashType;
        this.d = num3;
    }

    public static Builder builder() {
        return new Builder();
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof AesGcmHkdfStreamingParameters)) {
            return false;
        }
        AesGcmHkdfStreamingParameters aesGcmHkdfStreamingParameters = (AesGcmHkdfStreamingParameters) obj;
        return aesGcmHkdfStreamingParameters.getKeySizeBytes() == getKeySizeBytes() && aesGcmHkdfStreamingParameters.getDerivedAesGcmKeySizeBytes() == getDerivedAesGcmKeySizeBytes() && aesGcmHkdfStreamingParameters.getHkdfHashType() == getHkdfHashType() && aesGcmHkdfStreamingParameters.getCiphertextSegmentSizeBytes() == getCiphertextSegmentSizeBytes();
    }

    public int getCiphertextSegmentSizeBytes() {
        return this.d.intValue();
    }

    public int getDerivedAesGcmKeySizeBytes() {
        return this.b.intValue();
    }

    public HashType getHkdfHashType() {
        return this.c;
    }

    public int getKeySizeBytes() {
        return this.a.intValue();
    }

    public final int hashCode() {
        return Objects.hash(AesGcmHkdfStreamingParameters.class, this.a, this.b, this.c, this.d);
    }

    public final String toString() {
        return "AesGcmHkdfStreaming Parameters (IKM size: " + this.a + ", " + this.b + "-byte AES GCM key, " + this.c + " for HKDF " + this.d + "-byte ciphertexts)";
    }
}
