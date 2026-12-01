package com.google.crypto.tink.mac;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class AesCmacKey extends MacKey {
    public final AesCmacParameters a;
    public final SecretBytes b;
    public final Bytes c;
    public final Integer d;

    public AesCmacKey(AesCmacParameters aesCmacParameters, SecretBytes secretBytes, Bytes bytes, Integer num) {
        this.a = aesCmacParameters;
        this.b = secretBytes;
        this.c = bytes;
        this.d = num;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof AesCmacKey)) {
            return false;
        }
        AesCmacKey aesCmacKey = (AesCmacKey) key;
        return aesCmacKey.a.equals(this.a) && aesCmacKey.b.equalsSecretBytes(this.b) && Objects.equals(aesCmacKey.d, this.d);
    }

    public SecretBytes getAesKey() {
        return this.b;
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.d;
    }

    @Override // com.google.crypto.tink.mac.MacKey
    public Bytes getOutputPrefix() {
        return this.c;
    }

    @Override // com.google.crypto.tink.mac.MacKey, com.google.crypto.tink.Key
    public AesCmacParameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public AesCmacParameters a;
        public SecretBytes b;
        public Integer c;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
        }

        public AesCmacKey build() throws GeneralSecurityException {
            Bytes legacyOutputPrefix;
            AesCmacParameters aesCmacParameters = this.a;
            if (aesCmacParameters == null || this.b == null) {
                p5.j("Cannot build without parameters and/or key material");
                return null;
            }
            if (aesCmacParameters.getKeySizeBytes() != this.b.size()) {
                p5.j("Key size mismatch");
                return null;
            }
            if (this.a.hasIdRequirement() && this.c == null) {
                p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                return null;
            }
            if (!this.a.hasIdRequirement() && this.c != null) {
                p5.j("Cannot create key with ID requirement with parameters without ID requirement");
                return null;
            }
            if (this.a.getVariant() == AesCmacParameters.Variant.NO_PREFIX) {
                legacyOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
            } else if (this.a.getVariant() == AesCmacParameters.Variant.LEGACY || this.a.getVariant() == AesCmacParameters.Variant.CRUNCHY) {
                legacyOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(this.c.intValue());
            } else {
                if (this.a.getVariant() != AesCmacParameters.Variant.TINK) {
                    jj1.c(this.a.getVariant(), "Unknown AesCmacParametersParameters.Variant: ");
                    return null;
                }
                legacyOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(this.c.intValue());
            }
            return new AesCmacKey(this.a, this.b, legacyOutputPrefix, this.c);
        }

        public Builder setAesKeyBytes(SecretBytes secretBytes) {
            this.b = secretBytes;
            return this;
        }

        public Builder setIdRequirement(@Nullable Integer num) {
            this.c = num;
            return this;
        }

        public Builder setParameters(AesCmacParameters aesCmacParameters) {
            this.a = aesCmacParameters;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
