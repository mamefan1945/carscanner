package com.google.crypto.tink.jwt;

import com.google.crypto.tink.Mac;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements JwtMac {
    public final Mac a;

    public d(Mac mac, JwtHmacKey jwtHmacKey) {
        jwtHmacKey.getParameters().getAlgorithm().getStandardName();
        this.a = mac;
    }
}
