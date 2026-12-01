package com.google.crypto.tink.keyderivation;

import com.google.crypto.tink.Parameters;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class KeyDerivationParameters extends Parameters {
    public abstract Parameters getDerivedKeyParameters();

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return getDerivedKeyParameters().hasIdRequirement();
    }
}
