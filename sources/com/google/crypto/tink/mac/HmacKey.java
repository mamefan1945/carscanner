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
public final class HmacKey extends MacKey {
    public final HmacParameters a;
    public final SecretBytes b;
    public final Bytes c;
    public final Integer d;

    public HmacKey(HmacParameters hmacParameters, SecretBytes secretBytes, Bytes bytes, Integer num) {
        this.a = hmacParameters;
        this.b = secretBytes;
        this.c = bytes;
        this.d = num;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof HmacKey)) {
            return false;
        }
        HmacKey hmacKey = (HmacKey) key;
        return hmacKey.a.equals(this.a) && hmacKey.b.equalsSecretBytes(this.b) && Objects.equals(hmacKey.d, this.d);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.d;
    }

    public SecretBytes getKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.mac.MacKey
    public Bytes getOutputPrefix() {
        return this.c;
    }

    @Override // com.google.crypto.tink.mac.MacKey, com.google.crypto.tink.Key
    public HmacParameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public HmacParameters a;
        public SecretBytes b;
        public Integer c;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
        }

        public HmacKey build() throws GeneralSecurityException {
            Bytes legacyOutputPrefix;
            HmacParameters hmacParameters = this.a;
            if (hmacParameters == null || this.b == null) {
                p5.j("Cannot build without parameters and/or key material");
                return null;
            }
            if (hmacParameters.getKeySizeBytes() != this.b.size()) {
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
            if (this.a.getVariant() == HmacParameters.Variant.NO_PREFIX) {
                legacyOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
            } else if (this.a.getVariant() == HmacParameters.Variant.LEGACY || this.a.getVariant() == HmacParameters.Variant.CRUNCHY) {
                legacyOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(this.c.intValue());
            } else {
                if (this.a.getVariant() != HmacParameters.Variant.TINK) {
                    jj1.c(this.a.getVariant(), "Unknown HmacParameters.Variant: ");
                    return null;
                }
                legacyOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(this.c.intValue());
            }
            return new HmacKey(this.a, this.b, legacyOutputPrefix, this.c);
        }

        public Builder setIdRequirement(@Nullable Integer num) {
            this.c = num;
            return this;
        }

        public Builder setKeyBytes(SecretBytes secretBytes) {
            this.b = secretBytes;
            return this;
        }

        public Builder setParameters(HmacParameters hmacParameters) {
            this.a = hmacParameters;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
