package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.gi0;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;
import java.util.Set;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesParameters extends HybridParameters {
    public static final Set g = (Set) TinkBugException.exceptionIsBug(new cs(29));
    public final CurveType a;
    public final HashType b;
    public final PointFormat c;
    public final Variant d;
    public final Parameters e;
    public final Bytes f;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class CurveType {
        public static final CurveType NIST_P256 = new CurveType("NIST_P256");
        public static final CurveType NIST_P384 = new CurveType("NIST_P384");
        public static final CurveType NIST_P521 = new CurveType("NIST_P521");
        public static final CurveType X25519 = new CurveType("X25519");
        public final String a;

        public CurveType(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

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
    public static final class PointFormat {
        public final String a;
        public static final PointFormat COMPRESSED = new PointFormat("COMPRESSED");
        public static final PointFormat UNCOMPRESSED = new PointFormat("UNCOMPRESSED");
        public static final PointFormat LEGACY_UNCOMPRESSED = new PointFormat("LEGACY_UNCOMPRESSED");

        public PointFormat(String str) {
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

    public EciesParameters(CurveType curveType, HashType hashType, PointFormat pointFormat, Parameters parameters, Variant variant, Bytes bytes) {
        this.a = curveType;
        this.b = hashType;
        this.c = pointFormat;
        this.e = parameters;
        this.d = variant;
        this.f = bytes;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof EciesParameters)) {
            return false;
        }
        EciesParameters eciesParameters = (EciesParameters) obj;
        return eciesParameters.getCurveType() == getCurveType() && eciesParameters.getHashType() == getHashType() && eciesParameters.getNistCurvePointFormat() == getNistCurvePointFormat() && Objects.equals(eciesParameters.getDemParameters(), getDemParameters()) && eciesParameters.getVariant() == getVariant() && Objects.equals(eciesParameters.getSalt(), getSalt());
    }

    public CurveType getCurveType() {
        return this.a;
    }

    public Parameters getDemParameters() {
        return this.e;
    }

    public HashType getHashType() {
        return this.b;
    }

    @Nullable
    public PointFormat getNistCurvePointFormat() {
        return this.c;
    }

    @Nullable
    public Bytes getSalt() {
        return this.f;
    }

    public Variant getVariant() {
        return this.d;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.d != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(EciesParameters.class, this.a, this.b, this.c, this.e, this.d, this.f);
    }

    public final String toString() {
        return String.format("EciesParameters(curveType=%s, hashType=%s, pointFormat=%s, demParameters=%s, variant=%s, salt=%s)", this.a, this.b, this.c, this.e, this.d, this.f);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public CurveType a;
        public HashType b;
        public PointFormat c;
        public Parameters d;
        public Variant e;
        public Bytes f;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
            this.d = null;
            this.e = Variant.NO_PREFIX;
            this.f = null;
        }

        public EciesParameters build() throws GeneralSecurityException {
            CurveType curveType = this.a;
            if (curveType == null) {
                p5.j("Elliptic curve type is not set");
                return null;
            }
            if (this.b == null) {
                p5.j("Hash type is not set");
                return null;
            }
            if (this.d == null) {
                p5.j("DEM parameters are not set");
                return null;
            }
            if (this.e == null) {
                p5.j("Variant is not set");
                return null;
            }
            CurveType curveType2 = CurveType.X25519;
            if (curveType != curveType2 && this.c == null) {
                p5.j("Point format is not set");
                return null;
            }
            if (curveType != curveType2 || this.c == null) {
                return new EciesParameters(this.a, this.b, this.c, this.d, this.e, this.f);
            }
            p5.j("For Curve25519 point format must not be set");
            return null;
        }

        public Builder setCurveType(CurveType curveType) {
            this.a = curveType;
            return this;
        }

        public Builder setDemParameters(Parameters parameters) throws GeneralSecurityException {
            if (EciesParameters.g.contains(parameters)) {
                this.d = parameters;
                return this;
            }
            gi0.h(parameters, "Invalid DEM parameters ", "; only AES128_GCM_RAW, AES256_GCM_RAW, AES128_CTR_HMAC_SHA256_RAW, AES256_CTR_HMAC_SHA256_RAW XCHACHA20_POLY1305_RAW and AES256_SIV_RAW are currently supported.");
            return null;
        }

        public Builder setHashType(HashType hashType) {
            this.b = hashType;
            return this;
        }

        public Builder setNistCurvePointFormat(PointFormat pointFormat) {
            this.c = pointFormat;
            return this;
        }

        public Builder setSalt(Bytes bytes) {
            if (bytes.size() == 0) {
                this.f = null;
                return this;
            }
            this.f = bytes;
            return this;
        }

        public Builder setVariant(Variant variant) {
            this.e = variant;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
