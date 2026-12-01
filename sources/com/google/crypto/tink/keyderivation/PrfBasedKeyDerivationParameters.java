package com.google.crypto.tink.keyderivation;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.prf.PrfParameters;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class PrfBasedKeyDerivationParameters extends KeyDerivationParameters {
    public final PrfParameters a;
    public final Parameters b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public PrfParameters a = null;
        public Parameters b = null;

        public PrfBasedKeyDerivationParameters build() {
            PrfParameters prfParameters = this.a;
            if (prfParameters == null) {
                p5.j("PrfParameters must be set.");
                return null;
            }
            Parameters parameters = this.b;
            if (parameters != null) {
                return new PrfBasedKeyDerivationParameters(prfParameters, parameters);
            }
            p5.j("DerivedKeyParameters must be set.");
            return null;
        }

        public Builder setDerivedKeyParameters(Parameters parameters) {
            this.b = parameters;
            return this;
        }

        public Builder setPrfParameters(PrfParameters prfParameters) {
            this.a = prfParameters;
            return this;
        }
    }

    public PrfBasedKeyDerivationParameters(PrfParameters prfParameters, Parameters parameters) {
        this.a = prfParameters;
        this.b = parameters;
    }

    public static Builder builder() {
        return new Builder();
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof PrfBasedKeyDerivationParameters)) {
            return false;
        }
        PrfBasedKeyDerivationParameters prfBasedKeyDerivationParameters = (PrfBasedKeyDerivationParameters) obj;
        return prfBasedKeyDerivationParameters.getPrfParameters().equals(getPrfParameters()) && prfBasedKeyDerivationParameters.getDerivedKeyParameters().equals(getDerivedKeyParameters());
    }

    @Override // com.google.crypto.tink.keyderivation.KeyDerivationParameters
    public Parameters getDerivedKeyParameters() {
        return this.b;
    }

    public PrfParameters getPrfParameters() {
        return this.a;
    }

    public final int hashCode() {
        return Objects.hash(PrfBasedKeyDerivationParameters.class, this.a, this.b);
    }

    public final String toString() {
        return String.format("PrfBasedKeyDerivationParameters(%s, %s)", this.a, this.b);
    }
}
