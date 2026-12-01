package com.google.crypto.tink.aead;

import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LegacyKmsEnvelopeAeadParameters extends AeadParameters {
    public final Variant a;
    public final String b;
    public final DekParsingStrategy c;
    public final AeadParameters d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class DekParsingStrategy {
        public final String a;
        public static final DekParsingStrategy ASSUME_AES_GCM = new DekParsingStrategy("ASSUME_AES_GCM");
        public static final DekParsingStrategy ASSUME_XCHACHA20POLY1305 = new DekParsingStrategy("ASSUME_XCHACHA20POLY1305");
        public static final DekParsingStrategy ASSUME_CHACHA20POLY1305 = new DekParsingStrategy("ASSUME_CHACHA20POLY1305");
        public static final DekParsingStrategy ASSUME_AES_CTR_HMAC = new DekParsingStrategy("ASSUME_AES_CTR_HMAC");
        public static final DekParsingStrategy ASSUME_AES_EAX = new DekParsingStrategy("ASSUME_AES_EAX");
        public static final DekParsingStrategy ASSUME_AES_GCM_SIV = new DekParsingStrategy("ASSUME_AES_GCM_SIV");

        public DekParsingStrategy(String str) {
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
        public static final Variant NO_PREFIX = new Variant("NO_PREFIX");

        public Variant(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public LegacyKmsEnvelopeAeadParameters(Variant variant, String str, DekParsingStrategy dekParsingStrategy, AeadParameters aeadParameters) {
        this.a = variant;
        this.b = str;
        this.c = dekParsingStrategy;
        this.d = aeadParameters;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof LegacyKmsEnvelopeAeadParameters)) {
            return false;
        }
        LegacyKmsEnvelopeAeadParameters legacyKmsEnvelopeAeadParameters = (LegacyKmsEnvelopeAeadParameters) obj;
        return legacyKmsEnvelopeAeadParameters.c.equals(this.c) && legacyKmsEnvelopeAeadParameters.d.equals(this.d) && legacyKmsEnvelopeAeadParameters.b.equals(this.b) && legacyKmsEnvelopeAeadParameters.a.equals(this.a);
    }

    public AeadParameters getDekParametersForNewKeys() {
        return this.d;
    }

    public DekParsingStrategy getDekParsingStrategy() {
        return this.c;
    }

    public String getKekUri() {
        return this.b;
    }

    public Variant getVariant() {
        return this.a;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.a != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(LegacyKmsEnvelopeAeadParameters.class, this.b, this.c, this.d, this.a);
    }

    public final String toString() {
        return "LegacyKmsEnvelopeAead Parameters (kekUri: " + this.b + ", dekParsingStrategy: " + this.c + ", dekParametersForNewKeys: " + this.d + ", variant: " + this.a + ")";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public Variant a;
        public String b;
        public DekParsingStrategy c;
        public AeadParameters d;

        public /* synthetic */ Builder(int i) {
            this();
        }

        public LegacyKmsEnvelopeAeadParameters build() throws GeneralSecurityException {
            if (this.a == null) {
                this.a = Variant.NO_PREFIX;
            }
            if (this.b == null) {
                p5.j("kekUri must be set");
                return null;
            }
            if (this.c == null) {
                p5.j("dekParsingStrategy must be set");
                return null;
            }
            AeadParameters aeadParameters = this.d;
            if (aeadParameters == null) {
                p5.j("dekParametersForNewKeys must be set");
                return null;
            }
            if (aeadParameters.hasIdRequirement()) {
                p5.j("dekParametersForNewKeys must not have ID Requirements");
                return null;
            }
            DekParsingStrategy dekParsingStrategy = this.c;
            AeadParameters aeadParameters2 = this.d;
            if ((dekParsingStrategy.equals(DekParsingStrategy.ASSUME_AES_GCM) && (aeadParameters2 instanceof AesGcmParameters)) || ((dekParsingStrategy == DekParsingStrategy.ASSUME_CHACHA20POLY1305 && (aeadParameters2 instanceof ChaCha20Poly1305Parameters)) || ((dekParsingStrategy == DekParsingStrategy.ASSUME_XCHACHA20POLY1305 && (aeadParameters2 instanceof XChaCha20Poly1305Parameters)) || ((dekParsingStrategy == DekParsingStrategy.ASSUME_AES_CTR_HMAC && (aeadParameters2 instanceof AesCtrHmacAeadParameters)) || ((dekParsingStrategy == DekParsingStrategy.ASSUME_AES_EAX && (aeadParameters2 instanceof AesEaxParameters)) || (dekParsingStrategy == DekParsingStrategy.ASSUME_AES_GCM_SIV && (aeadParameters2 instanceof AesGcmSivParameters))))))) {
                return new LegacyKmsEnvelopeAeadParameters(this.a, this.b, this.c, this.d);
            }
            throw new GeneralSecurityException("Cannot use parsing strategy " + this.c.a + " when new keys are picked according to " + this.d + ".");
        }

        public Builder setDekParametersForNewKeys(AeadParameters aeadParameters) {
            this.d = aeadParameters;
            return this;
        }

        public Builder setDekParsingStrategy(DekParsingStrategy dekParsingStrategy) {
            this.c = dekParsingStrategy;
            return this;
        }

        public Builder setKekUri(String str) {
            this.b = str;
            return this;
        }

        public Builder setVariant(Variant variant) {
            this.a = variant;
            return this;
        }

        private Builder() {
        }
    }
}
