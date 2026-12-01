package com.google.crypto.tink.aead;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCtrHmacAeadKey extends AeadKey {
    public final AesCtrHmacAeadParameters a;
    public final SecretBytes b;
    public final SecretBytes c;
    public final Bytes d;
    public final Integer e;

    public AesCtrHmacAeadKey(AesCtrHmacAeadParameters aesCtrHmacAeadParameters, SecretBytes secretBytes, SecretBytes secretBytes2, Bytes bytes, Integer num) {
        this.a = aesCtrHmacAeadParameters;
        this.b = secretBytes;
        this.c = secretBytes2;
        this.d = bytes;
        this.e = num;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof AesCtrHmacAeadKey)) {
            return false;
        }
        AesCtrHmacAeadKey aesCtrHmacAeadKey = (AesCtrHmacAeadKey) key;
        return aesCtrHmacAeadKey.a.equals(this.a) && aesCtrHmacAeadKey.b.equalsSecretBytes(this.b) && aesCtrHmacAeadKey.c.equalsSecretBytes(this.c) && Objects.equals(aesCtrHmacAeadKey.e, this.e);
    }

    public SecretBytes getAesKeyBytes() {
        return this.b;
    }

    public SecretBytes getHmacKeyBytes() {
        return this.c;
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.e;
    }

    @Override // com.google.crypto.tink.aead.AeadKey
    public Bytes getOutputPrefix() {
        return this.d;
    }

    @Override // com.google.crypto.tink.aead.AeadKey, com.google.crypto.tink.Key
    public AesCtrHmacAeadParameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public AesCtrHmacAeadParameters a;
        public SecretBytes b;
        public SecretBytes c;
        public Integer d;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
            this.d = null;
        }

        public AesCtrHmacAeadKey build() throws GeneralSecurityException {
            Bytes tinkOutputPrefix;
            AesCtrHmacAeadParameters aesCtrHmacAeadParameters = this.a;
            if (aesCtrHmacAeadParameters == null) {
                p5.j("Cannot build without parameters");
                return null;
            }
            if (this.b == null || this.c == null) {
                p5.j("Cannot build without key material");
                return null;
            }
            if (aesCtrHmacAeadParameters.getAesKeySizeBytes() != this.b.size()) {
                p5.j("AES key size mismatch");
                return null;
            }
            if (this.a.getHmacKeySizeBytes() != this.c.size()) {
                p5.j("HMAC key size mismatch");
                return null;
            }
            if (this.a.hasIdRequirement() && this.d == null) {
                p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                return null;
            }
            if (!this.a.hasIdRequirement() && this.d != null) {
                p5.j("Cannot create key with ID requirement with parameters without ID requirement");
                return null;
            }
            if (this.a.getVariant() == AesCtrHmacAeadParameters.Variant.NO_PREFIX) {
                tinkOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
            } else if (this.a.getVariant() == AesCtrHmacAeadParameters.Variant.CRUNCHY) {
                tinkOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(this.d.intValue());
            } else {
                if (this.a.getVariant() != AesCtrHmacAeadParameters.Variant.TINK) {
                    jj1.c(this.a.getVariant(), "Unknown AesCtrHmacAeadParameters.Variant: ");
                    return null;
                }
                tinkOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(this.d.intValue());
            }
            return new AesCtrHmacAeadKey(this.a, this.b, this.c, tinkOutputPrefix, this.d);
        }

        public Builder setAesKeyBytes(SecretBytes secretBytes) {
            this.b = secretBytes;
            return this;
        }

        public Builder setHmacKeyBytes(SecretBytes secretBytes) {
            this.c = secretBytes;
            return this;
        }

        public Builder setIdRequirement(@Nullable Integer num) {
            this.d = num;
            return this;
        }

        public Builder setParameters(AesCtrHmacAeadParameters aesCtrHmacAeadParameters) {
            this.a = aesCtrHmacAeadParameters;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
