package com.google.crypto.tink.keyderivation;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.prf.PrfKey;
import com.google.crypto.tink.prf.PrfParameters;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PrfBasedKeyDerivationKey extends KeyDerivationKey {
    public final PrfBasedKeyDerivationParameters a;
    public final PrfKey b;
    public final Integer c;

    public PrfBasedKeyDerivationKey(PrfBasedKeyDerivationParameters prfBasedKeyDerivationParameters, PrfKey prfKey, Integer num) {
        this.a = prfBasedKeyDerivationParameters;
        this.b = prfKey;
        this.c = num;
    }

    public static PrfBasedKeyDerivationKey create(PrfBasedKeyDerivationParameters prfBasedKeyDerivationParameters, PrfKey prfKey, @Nullable Integer num) throws GeneralSecurityException {
        if (!prfBasedKeyDerivationParameters.getPrfParameters().equals(prfKey.getParameters())) {
            StringBuilder sb = new StringBuilder("PrfParameters of passed in PrfBasedKeyDerivationParameters and passed in prfKey parameters object must match. DerivationParameters gave: ");
            sb.append(prfBasedKeyDerivationParameters.getPrfParameters());
            PrfParameters parameters = prfKey.getParameters();
            sb.append(", key gives: ");
            sb.append(parameters);
            throw new GeneralSecurityException(sb.toString());
        }
        if (prfBasedKeyDerivationParameters.getDerivedKeyParameters().hasIdRequirement() && num == null) {
            p5.j("Derived key has an ID requirement, but no idRequirement was passed in on creation of this key");
            return null;
        }
        if (prfBasedKeyDerivationParameters.getDerivedKeyParameters().hasIdRequirement() || num == null) {
            return new PrfBasedKeyDerivationKey(prfBasedKeyDerivationParameters, prfKey, num);
        }
        p5.j("Derived key has no ID requirement, but idRequirement was passed in on creation of this key");
        return null;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof PrfBasedKeyDerivationKey)) {
            return false;
        }
        PrfBasedKeyDerivationKey prfBasedKeyDerivationKey = (PrfBasedKeyDerivationKey) key;
        return prfBasedKeyDerivationKey.getParameters().equals(getParameters()) && prfBasedKeyDerivationKey.b.equalsKey(this.b) && Objects.equals(prfBasedKeyDerivationKey.c, this.c);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.c;
    }

    public PrfKey getPrfKey() {
        return this.b;
    }

    @Override // com.google.crypto.tink.keyderivation.KeyDerivationKey, com.google.crypto.tink.Key
    public PrfBasedKeyDerivationParameters getParameters() {
        return this.a;
    }
}
