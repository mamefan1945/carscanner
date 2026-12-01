package com.google.crypto.tink.prf;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.util.SecretBytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.security.GeneralSecurityException;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class HmacPrfKey extends PrfKey {
    public final HmacPrfParameters a;
    public final SecretBytes b;

    public HmacPrfKey(HmacPrfParameters hmacPrfParameters, SecretBytes secretBytes) {
        this.a = hmacPrfParameters;
        this.b = secretBytes;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof HmacPrfKey)) {
            return false;
        }
        HmacPrfKey hmacPrfKey = (HmacPrfKey) key;
        return hmacPrfKey.a.equals(this.a) && hmacPrfKey.b.equalsSecretBytes(this.b);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return null;
    }

    public SecretBytes getKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.prf.PrfKey, com.google.crypto.tink.Key
    public HmacPrfParameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public HmacPrfParameters a;
        public SecretBytes b;

        private Builder() {
            this.a = null;
            this.b = null;
        }

        public HmacPrfKey build() throws GeneralSecurityException {
            HmacPrfParameters hmacPrfParameters = this.a;
            if (hmacPrfParameters == null || this.b == null) {
                p5.j("Cannot build without parameters and/or key material");
                return null;
            }
            if (hmacPrfParameters.getKeySizeBytes() == this.b.size()) {
                return new HmacPrfKey(this.a, this.b);
            }
            p5.j("Key size mismatch");
            return null;
        }

        public Builder setKeyBytes(SecretBytes secretBytes) {
            this.b = secretBytes;
            return this;
        }

        public Builder setParameters(HmacPrfParameters hmacPrfParameters) {
            this.a = hmacPrfParameters;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
