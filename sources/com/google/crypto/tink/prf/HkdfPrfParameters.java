package com.google.crypto.tink.prf;

import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HkdfPrfParameters extends PrfParameters {
    public final int a;
    public final HashType b;
    public final Bytes c;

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

    public HkdfPrfParameters(int i, HashType hashType, Bytes bytes) {
        this.a = i;
        this.b = hashType;
        this.c = bytes;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof HkdfPrfParameters)) {
            return false;
        }
        HkdfPrfParameters hkdfPrfParameters = (HkdfPrfParameters) obj;
        return hkdfPrfParameters.getKeySizeBytes() == getKeySizeBytes() && hkdfPrfParameters.getHashType() == getHashType() && Objects.equals(hkdfPrfParameters.getSalt(), getSalt());
    }

    public HashType getHashType() {
        return this.b;
    }

    public int getKeySizeBytes() {
        return this.a;
    }

    @Nullable
    public Bytes getSalt() {
        return this.c;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return false;
    }

    public final int hashCode() {
        return Objects.hash(HkdfPrfParameters.class, Integer.valueOf(this.a), this.b, this.c);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("HKDF PRF Parameters (hashType: ");
        sb.append(this.b);
        sb.append(", salt: ");
        sb.append(this.c);
        sb.append(", and ");
        return b2.r(sb, "-byte key)", this.a);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a;
        public HashType b;
        public Bytes c;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
        }

        public HkdfPrfParameters build() throws GeneralSecurityException {
            Integer num = this.a;
            if (num == null) {
                p5.j("key size is not set");
                return null;
            }
            if (this.b != null) {
                return new HkdfPrfParameters(num.intValue(), this.b, this.c);
            }
            p5.j("hash type is not set");
            return null;
        }

        public Builder setHashType(HashType hashType) {
            this.b = hashType;
            return this;
        }

        public Builder setKeySizeBytes(int i) throws InvalidAlgorithmParameterException {
            if (i < 16) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size %d; only 128-bit or larger are supported", Integer.valueOf(i * 8)));
            }
            this.a = Integer.valueOf(i);
            return this;
        }

        public Builder setSalt(Bytes bytes) {
            if (bytes.size() == 0) {
                this.c = null;
                return this;
            }
            this.c = bytes;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
