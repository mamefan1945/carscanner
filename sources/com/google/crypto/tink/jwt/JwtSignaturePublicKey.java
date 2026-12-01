package com.google.crypto.tink.jwt;

import com.google.crypto.tink.Key;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class JwtSignaturePublicKey extends Key {
    public abstract Optional<String> getKid();

    @Override // com.google.crypto.tink.Key
    public abstract JwtSignatureParameters getParameters();
}
